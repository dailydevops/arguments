namespace NetEvolve.Arguments.Analyser;

using System;
using System.Collections.Immutable;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

/// <summary>Reports LINQ duplicate-check-then-throw patterns that can be replaced by <c>ArgumentException.ThrowIfContainsDuplicates</c>.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ThrowIfContainsDuplicatesAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The fully-qualified metadata name of <see cref="ArgumentException"/>.</summary>
    private const string ArgumentExceptionMetadataName = "System.ArgumentException";

    /// <summary>The fully-qualified metadata name of <see cref="System.Linq.Enumerable"/>, the declaring type of the matched LINQ methods.</summary>
    private const string EnumerableTypeMetadataName = "System.Linq.Enumerable";

    /// <inheritdoc />
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(DiagnosticDescriptors.ThrowIfContainsDuplicates);

    /// <inheritdoc />
    public override void Initialize(AnalysisContext context)
    {
        if (context is null)
        {
            throw new ArgumentNullException(nameof(context));
        }

        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(Analyze, SyntaxKind.IfStatement);
    }

    /// <summary>Analyzes an <see langword="if"/> statement and reports NEA0011 when it is a LINQ duplicate-check-then-throw of <see cref="ArgumentException"/>.</summary>
    /// <param name="context">The syntax-node analysis context for the <see langword="if"/> statement being visited.</param>
    private static void Analyze(SyntaxNodeAnalysisContext context)
    {
        var ifStatement = (IfStatementSyntax)context.Node;

        if (
            !TryGetDuplicateCheckedExpression(
                ifStatement.Condition,
                context.SemanticModel,
                context.CancellationToken,
                out var argument,
                out _
            ) || argument is null
        )
        {
            return;
        }

        if (
            !SyntaxHelpers.TryGetThrownException(
                ifStatement,
                context.SemanticModel,
                ArgumentExceptionMetadataName,
                context.CancellationToken,
                out var objectCreation
            ) || objectCreation!.ArgumentList is null
        )
        {
            return;
        }

        if (!SyntaxHelpers.IsSingleParamNameArgument(argument, objectCreation.ArgumentList))
        {
            return;
        }

        context.ReportDiagnostic(
            Diagnostic.Create(
                DiagnosticDescriptors.ThrowIfContainsDuplicates,
                ifStatement.GetLocation(),
                argument.ToString()
            )
        );
    }

    /// <summary>
    /// Recognizes <c>arg.Distinct().Count() != arg.Count()</c> (and the <c>&gt;</c>/<c>&lt;</c> and reversed variants, with an optional
    /// comparer passed to <c>Distinct</c>) as well as <c>arg.GroupBy(x =&gt; x).Any(g =&gt; g.Count() &gt; 1)</c> (with an optional comparer).
    /// </summary>
    /// <param name="condition">The <see langword="if"/> statement's condition expression.</param>
    /// <param name="semanticModel">The semantic model used to verify that the calls are the LINQ methods.</param>
    /// <param name="cancellationToken">The token used to cancel semantic-model lookups.</param>
    /// <param name="argument">When this method returns <see langword="true"/>, the sequence being checked; otherwise, <see langword="null"/>.</param>
    /// <param name="comparer">When this method returns <see langword="true"/>, the equality comparer expression, or <see langword="null"/> if none is used.</param>
    /// <returns><see langword="true"/> if <paramref name="condition"/> is a recognized duplicate-check shape; otherwise, <see langword="false"/>.</returns>
    internal static bool TryGetDuplicateCheckedExpression(
        ExpressionSyntax condition,
        SemanticModel semanticModel,
        CancellationToken cancellationToken,
        out ExpressionSyntax? argument,
        out ExpressionSyntax? comparer
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        condition = SyntaxHelpers.Unwrap(condition);
        argument = null;
        comparer = null;

        return condition switch
        {
            BinaryExpressionSyntax binary when binary.IsKind(SyntaxKind.NotEqualsExpression) => TryMatchCounts(
                binary.Left,
                binary.Right,
                semanticModel,
                cancellationToken,
                out argument,
                out comparer
            )
                || TryMatchCounts(
                    binary.Right,
                    binary.Left,
                    semanticModel,
                    cancellationToken,
                    out argument,
                    out comparer
                ),
            // plain > distinct
            BinaryExpressionSyntax binary when binary.IsKind(SyntaxKind.GreaterThanExpression) => TryMatchCounts(
                binary.Right,
                binary.Left,
                semanticModel,
                cancellationToken,
                out argument,
                out comparer
            ),
            // distinct < plain
            BinaryExpressionSyntax binary when binary.IsKind(SyntaxKind.LessThanExpression) => TryMatchCounts(
                binary.Left,
                binary.Right,
                semanticModel,
                cancellationToken,
                out argument,
                out comparer
            ),
            InvocationExpressionSyntax invocation => TryMatchGroupBy(
                invocation,
                semanticModel,
                cancellationToken,
                out argument,
                out comparer
            ),
            _ => false,
        };
    }

    /// <summary>Matches <c>R.Distinct([cmp]).Count()</c> on <paramref name="distinctSide"/> and <c>R.Count()</c> on <paramref name="plainSide"/> for the same <c>R</c>.</summary>
    private static bool TryMatchCounts(
        ExpressionSyntax distinctSide,
        ExpressionSyntax plainSide,
        SemanticModel semanticModel,
        CancellationToken cancellationToken,
        out ExpressionSyntax? argument,
        out ExpressionSyntax? comparer
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        argument = null;
        comparer = null;

        if (
            !TryGetCountReceiver(distinctSide, semanticModel, cancellationToken, out var distinctReceiver)
            || !TryGetCountReceiver(plainSide, semanticModel, cancellationToken, out var plainReceiver)
            || SyntaxHelpers.Unwrap(distinctReceiver!)
                is not InvocationExpressionSyntax
                {
                    Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "Distinct" } distinctAccess
                } distinctCall
            || !IsEnumerableMethod(distinctCall, semanticModel, cancellationToken)
            || distinctCall.ArgumentList.Arguments.Count > 1
            || !SyntaxHelpers.AreEquivalent(distinctAccess.Expression, plainReceiver!)
        )
        {
            return false;
        }

        argument = plainReceiver;
        comparer =
            distinctCall.ArgumentList.Arguments.Count == 1 ? distinctCall.ArgumentList.Arguments[0].Expression : null;
        return true;
    }

    /// <summary>Matches a parameterless LINQ <c>R.Count()</c> invocation and returns <c>R</c>.</summary>
    private static bool TryGetCountReceiver(
        ExpressionSyntax expression,
        SemanticModel semanticModel,
        CancellationToken cancellationToken,
        out ExpressionSyntax? receiver
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        receiver = null;

        if (
            SyntaxHelpers.Unwrap(expression)
                is not InvocationExpressionSyntax
                {
                    Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "Count" } access,
                    ArgumentList.Arguments.Count: 0,
                } invocation
            || !IsEnumerableMethod(invocation, semanticModel, cancellationToken)
        )
        {
            return false;
        }

        receiver = SyntaxHelpers.Unwrap(access.Expression);
        return true;
    }

    /// <summary>Matches <c>R.GroupBy(x =&gt; x[, cmp]).Any(g =&gt; g.Count() &gt; 1)</c>.</summary>
    private static bool TryMatchGroupBy(
        InvocationExpressionSyntax any,
        SemanticModel semanticModel,
        CancellationToken cancellationToken,
        out ExpressionSyntax? argument,
        out ExpressionSyntax? comparer
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        argument = null;
        comparer = null;

        if (
            any
                is not {
                    Expression: MemberAccessExpressionSyntax
                    {
                        Name.Identifier.Text: "Any",
                        Expression: var groupByExpression,
                    },
                    ArgumentList.Arguments.Count: 1,
                }
            || !IsEnumerableMethod(any, semanticModel, cancellationToken)
            || !IsGroupCountGreaterThanOne(any.ArgumentList.Arguments[0].Expression)
            || SyntaxHelpers.Unwrap(groupByExpression)
                is not InvocationExpressionSyntax
                {
                    Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "GroupBy" } groupByAccess
                } groupBy
            || groupBy.ArgumentList.Arguments.Count is < 1 or > 2
            || !IsIdentityLambda(groupBy.ArgumentList.Arguments[0].Expression)
            || semanticModel.GetSymbolInfo(groupBy, cancellationToken).Symbol is not IMethodSymbol groupByMethod
            || !IsEnumerableMethod(groupByMethod, semanticModel)
        )
        {
            return false;
        }

        if (groupBy.ArgumentList.Arguments.Count == 2)
        {
            // The second argument must be the comparer overload, not the element-selector overload.
            if (groupByMethod.Parameters[1].Type.Name != "IEqualityComparer")
            {
                return false;
            }

            comparer = groupBy.ArgumentList.Arguments[1].Expression;
        }

        argument = SyntaxHelpers.Unwrap(groupByAccess.Expression);
        return true;
    }

    /// <summary>Matches <c>x =&gt; x</c>.</summary>
    private static bool IsIdentityLambda(ExpressionSyntax expression) =>
        TryGetSingleParameterLambda(expression, out var parameter, out var body)
        && SyntaxHelpers.Unwrap(body) is IdentifierNameSyntax identifier
        && identifier.Identifier.Text == parameter;

    /// <summary>Matches <c>g =&gt; g.Count() &gt; 1</c>.</summary>
    private static bool IsGroupCountGreaterThanOne(ExpressionSyntax expression) =>
        TryGetSingleParameterLambda(expression, out var parameter, out var body)
        && SyntaxHelpers.Unwrap(body)
            is BinaryExpressionSyntax
            {
                RawKind: (int)SyntaxKind.GreaterThanExpression,
                Left: InvocationExpressionSyntax
                {
                    Expression: MemberAccessExpressionSyntax
                    {
                        Name.Identifier.Text: "Count",
                        Expression: IdentifierNameSyntax receiver,
                    },
                    ArgumentList.Arguments.Count: 0,
                },
                Right: LiteralExpressionSyntax { Token.Value: 1 },
            }
        && receiver.Identifier.Text == parameter;

    /// <summary>Extracts the parameter name and expression body of a single-parameter expression-bodied lambda.</summary>
    private static bool TryGetSingleParameterLambda(
        ExpressionSyntax expression,
        out string parameter,
        out ExpressionSyntax body
    )
    {
        parameter = string.Empty;
        body = expression;

        switch (SyntaxHelpers.Unwrap(expression))
        {
            case SimpleLambdaExpressionSyntax { ExpressionBody: { } simpleBody } simple:
                parameter = simple.Parameter.Identifier.Text;
                body = simpleBody;
                return true;
            case ParenthesizedLambdaExpressionSyntax
            {
                ExpressionBody: { } parenBody,
                ParameterList.Parameters.Count: 1,
            } parenthesized when parenthesized.ParameterList.Parameters[0].Type is null:
                parameter = parenthesized.ParameterList.Parameters[0].Identifier.Text;
                body = parenBody;
                return true;
            default:
                return false;
        }
    }

    private static bool IsEnumerableMethod(
        InvocationExpressionSyntax invocation,
        SemanticModel semanticModel,
        CancellationToken cancellationToken
    ) =>
        semanticModel.GetSymbolInfo(invocation, cancellationToken).Symbol is IMethodSymbol method
        && IsEnumerableMethod(method, semanticModel);

    private static bool IsEnumerableMethod(IMethodSymbol method, SemanticModel semanticModel)
    {
        var enumerableType = semanticModel.Compilation.GetTypeByMetadataName(EnumerableTypeMetadataName);

        return enumerableType is not null
            && SymbolEqualityComparer.Default.Equals(method.ContainingType, enumerableType);
    }
}
