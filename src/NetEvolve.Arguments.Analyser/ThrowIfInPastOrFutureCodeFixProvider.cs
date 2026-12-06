namespace NetEvolve.Arguments.Analyser;

using System.Collections.Immutable;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Formatting;

/// <summary>Replaces a UTC-now-comparison-then-throw pattern with a call to <c>ArgumentOutOfRangeException.ThrowIfInPast</c> or <c>ThrowIfInFuture</c>.</summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(ThrowIfInPastOrFutureCodeFixProvider))]
[Shared]
public sealed class ThrowIfInPastOrFutureCodeFixProvider : CodeFixProvider
{
    /// <summary>The display title shown for this fix in the lightbulb/quick-actions menu.</summary>
    private const string Title = "Use ArgumentOutOfRangeException.ThrowIfInPast/ThrowIfInFuture";

    /// <inheritdoc />
    public override ImmutableArray<string> FixableDiagnosticIds =>
        ImmutableArray.Create(DiagnosticDescriptors.ThrowIfInPastOrFuture.Id);

    /// <inheritdoc />
    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    /// <inheritdoc />
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root is null)
        {
            return;
        }

        var diagnostic = context.Diagnostics[0];
        var ifStatement = root.FindNode(diagnostic.Location.SourceSpan).FirstAncestorOrSelf<IfStatementSyntax>();

        if (ifStatement is null)
        {
            return;
        }

        context.RegisterCodeFix(
            CodeAction.Create(
                Title,
                cancellationToken => ApplyFixAsync(context.Document, ifStatement, cancellationToken),
                equivalenceKey: Title
            ),
            diagnostic
        );
    }

    /// <summary>Rewrites the matched <see langword="if"/> statement into a single throw-helper call.</summary>
    /// <param name="document">The document containing the diagnostic.</param>
    /// <param name="ifStatement">The <see langword="if"/> statement to replace.</param>
    /// <param name="cancellationToken">The token used to cancel the fix.</param>
    /// <returns>The updated document, or the original document if the pattern can no longer be matched.</returns>
    private static async Task<Document> ApplyFixAsync(
        Document document,
        IfStatementSyntax ifStatement,
        CancellationToken cancellationToken
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        var semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);

        if (
            root is null
            || semanticModel is null
            || !ThrowIfInPastOrFutureAnalyzer.TryGetComparison(
                ifStatement.Condition,
                semanticModel,
                cancellationToken,
                out var comparison
            )
            || comparison is null
        )
        {
            return document;
        }

        var arguments = SyntaxFactory.SingletonSeparatedList(
            SyntaxFactory.Argument(comparison.Value.ValueExpression.WithoutTrivia())
        );

        if (comparison.Value.OtherExpression is { } timeProvider)
        {
            arguments = arguments.Add(SyntaxFactory.Argument(timeProvider.WithoutTrivia()));
        }

        var invocation = SyntaxFactory
            .ExpressionStatement(
                SyntaxFactory.InvocationExpression(
                    SyntaxFactory.MemberAccessExpression(
                        SyntaxKind.SimpleMemberAccessExpression,
                        SyntaxFactory.IdentifierName("ArgumentOutOfRangeException"),
                        SyntaxFactory.IdentifierName(comparison.Value.HelperName)
                    ),
                    SyntaxFactory.ArgumentList(arguments)
                )
            )
            .WithTriviaFromPreservingComments(ifStatement)
            .WithAdditionalAnnotations(Formatter.Annotation);

        var newRoot = root.ReplaceNode(ifStatement, invocation);

        if (newRoot is CompilationUnitSyntax compilationUnit)
        {
            newRoot = UsingDirectiveInserter.EnsureSystemUsingDirective(compilationUnit);
        }

        return document.WithSyntaxRoot(newRoot);
    }
}
