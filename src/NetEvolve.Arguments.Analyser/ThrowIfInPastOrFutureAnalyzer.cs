namespace NetEvolve.Arguments.Analyser;

using System;
using System.Collections.Immutable;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

/// <summary>Reports UTC-now-comparison-then-throw patterns that can be replaced by <c>ArgumentOutOfRangeException.ThrowIfInPast</c>/<c>ThrowIfInFuture</c>.</summary>
/// <remarks>
/// Only UTC-based clocks are recognized (<c>DateTime.UtcNow</c>, <c>DateTimeOffset.UtcNow</c>,
/// <c>TimeProvider.GetUtcNow()</c> and <c>TimeProvider.GetUtcNow().UtcDateTime</c>). Local-time clocks such as
/// <c>DateTime.Now</c> are deliberately not recognized, because the throw-helpers always compare against UTC and
/// a rewrite would silently change behavior.
/// </remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ThrowIfInPastOrFutureAnalyzer : DiagnosticAnalyzer
{
    private const string ArgumentOutOfRangeExceptionMetadataName = "System.ArgumentOutOfRangeException";
    private const string DateTimeMetadataName = "System.DateTime";
    private const string DateTimeOffsetMetadataName = "System.DateTimeOffset";
    private const string TimeProviderMetadataName = "System.TimeProvider";

    /// <inheritdoc />
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(DiagnosticDescriptors.ThrowIfInPastOrFuture);

    /// <inheritdoc />
    public override void Initialize(AnalysisContext context)
    {
        if (context is null)
        {
            throw new ArgumentNullException(nameof(context));
        }

        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(OnCompilationStart);
    }

    /// <summary>Registers the syntax-node action only where <see cref="TimeProvider"/> exists, i.e. where NetEvolve.Arguments provides the throw-helpers (.NET 8+).</summary>
    /// <param name="context">The compilation-start context supplied by the Roslyn analyzer driver.</param>
    private static void OnCompilationStart(CompilationStartAnalysisContext context)
    {
        if (context.Compilation.GetTypeByMetadataName(TimeProviderMetadataName) is null)
        {
            return;
        }

        context.RegisterSyntaxNodeAction(Analyze, SyntaxKind.IfStatement);
    }

    /// <summary>Analyzes an <see langword="if"/> statement and reports NEA0012 when it is a UTC-now-comparison-then-throw of <see cref="ArgumentOutOfRangeException"/>.</summary>
    /// <param name="context">The syntax-node analysis context for the <see langword="if"/> statement being visited.</param>
    private static void Analyze(SyntaxNodeAnalysisContext context)
    {
        var ifStatement = (IfStatementSyntax)context.Node;

        if (
            !TryGetComparison(
                ifStatement.Condition,
                context.SemanticModel,
                context.CancellationToken,
                out var comparison
            ) || comparison is null
        )
        {
            return;
        }

        if (
            !SyntaxHelpers.TryGetThrownException(
                ifStatement,
                context.SemanticModel,
                ArgumentOutOfRangeExceptionMetadataName,
                context.CancellationToken,
                out var objectCreation
            ) || objectCreation!.ArgumentList is null
        )
        {
            return;
        }

        var value = comparison.Value;

        if (!SyntaxHelpers.IsSingleParamNameArgument(value.ValueExpression, objectCreation.ArgumentList))
        {
            return;
        }

        var args = value.OtherExpression is null
            ? value.ValueExpression.ToString()
            : $"{value.ValueExpression}, {value.OtherExpression}";

        context.ReportDiagnostic(
            Diagnostic.Create(
                DiagnosticDescriptors.ThrowIfInPastOrFuture,
                ifStatement.GetLocation(),
                value.HelperName,
                args
            )
        );
    }

    /// <summary>
    /// Recognizes "checked value &lt; clock" or "clock &gt; checked value" (<c>ThrowIfInPast</c>) and "checked value &gt; clock"
    /// or "clock &lt; checked value" (<c>ThrowIfInFuture</c>), where the clock is a UTC clock whose type matches the checked value.
    /// </summary>
    /// <param name="condition">The <see langword="if"/> statement's condition expression.</param>
    /// <param name="semanticModel">The semantic model used to resolve the clock and the value's type.</param>
    /// <param name="cancellationToken">The token used to cancel semantic-model lookups.</param>
    /// <param name="comparison">When this method returns <see langword="true"/>, the helper name, the checked value and the optional <see cref="TimeProvider"/> expression; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if <paramref name="condition"/> is a recognized shape; otherwise, <see langword="false"/>.</returns>
    internal static bool TryGetComparison(
        ExpressionSyntax condition,
        SemanticModel semanticModel,
        CancellationToken cancellationToken,
        out ComparisonResult? comparison
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        comparison = null;

        if (
            SyntaxHelpers.Unwrap(condition) is not BinaryExpressionSyntax binary
            || !(binary.Kind() is SyntaxKind.LessThanExpression or SyntaxKind.GreaterThanExpression)
        )
        {
            return false;
        }

        var isLessThan = binary.IsKind(SyntaxKind.LessThanExpression);

        if (TryGetClock(binary.Right, semanticModel, cancellationToken, out var rightClock))
        {
            // value < now => in the past; value > now => in the future
            return TryCreate(isLessThan ? "ThrowIfInPast" : "ThrowIfInFuture", binary.Left, rightClock, out comparison);
        }

        if (TryGetClock(binary.Left, semanticModel, cancellationToken, out var leftClock))
        {
            // now > value => in the past; now < value => in the future
            return TryCreate(isLessThan ? "ThrowIfInFuture" : "ThrowIfInPast", binary.Right, leftClock, out comparison);
        }

        return false;

        bool TryCreate(
            string helperName,
            ExpressionSyntax value,
            (ITypeSymbol Type, ExpressionSyntax? TimeProvider) clock,
            out ComparisonResult? result
        )
        {
            value = SyntaxHelpers.Unwrap(value);
            var valueType = semanticModel.GetTypeInfo(value, cancellationToken).Type;

            if (valueType is null || !SymbolEqualityComparer.Default.Equals(valueType, clock.Type))
            {
                result = null;
                return false;
            }

            result = new ComparisonResult(helperName, value, clock.TimeProvider);
            return true;
        }
    }

    /// <summary>
    /// Determines whether an expression is a UTC clock: <c>DateTime.UtcNow</c>, <c>DateTimeOffset.UtcNow</c>,
    /// <c>provider.GetUtcNow()</c> (a <see cref="DateTimeOffset"/>) or <c>provider.GetUtcNow().UtcDateTime</c> (a <see cref="DateTime"/>).
    /// </summary>
    /// <param name="expression">The expression to test.</param>
    /// <param name="semanticModel">The semantic model used to resolve symbols.</param>
    /// <param name="cancellationToken">The token used to cancel semantic-model lookups.</param>
    /// <param name="clock">When this method returns <see langword="true"/>, the clock's value type and the <see cref="TimeProvider"/> expression (<see langword="null"/> for the static clocks).</param>
    /// <returns><see langword="true"/> if <paramref name="expression"/> is a recognized UTC clock; otherwise, <see langword="false"/>.</returns>
    private static bool TryGetClock(
        ExpressionSyntax expression,
        SemanticModel semanticModel,
        CancellationToken cancellationToken,
        out (ITypeSymbol Type, ExpressionSyntax? TimeProvider) clock
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        clock = default;
        expression = SyntaxHelpers.Unwrap(expression);

        if (expression is not MemberAccessExpressionSyntax access)
        {
            return TryGetTimeProviderNow(expression, semanticModel, cancellationToken, out clock);
        }

        var compilation = semanticModel.Compilation;
        var symbol = semanticModel.GetSymbolInfo(access, cancellationToken).Symbol;

        if (access.Name.Identifier.Text == "UtcNow" && symbol is IPropertySymbol { IsStatic: true } property)
        {
            var dateTime = compilation.GetTypeByMetadataName(DateTimeMetadataName);
            var dateTimeOffset = compilation.GetTypeByMetadataName(DateTimeOffsetMetadataName);

            if (
                SymbolEqualityComparer.Default.Equals(property.ContainingType, dateTime)
                || SymbolEqualityComparer.Default.Equals(property.ContainingType, dateTimeOffset)
            )
            {
                clock = (property.ContainingType, null);
                return true;
            }

            return false;
        }

        if (
            access.Name.Identifier.Text == "UtcDateTime"
            && TryGetTimeProviderNow(
                SyntaxHelpers.Unwrap(access.Expression),
                semanticModel,
                cancellationToken,
                out var inner
            )
        )
        {
            var dateTime = compilation.GetTypeByMetadataName(DateTimeMetadataName);

            if (dateTime is not null)
            {
                clock = (dateTime, inner.TimeProvider);
                return true;
            }
        }

        return false;
    }

    /// <summary>Determines whether an expression is a parameterless <c>GetUtcNow()</c> call on a <see cref="TimeProvider"/>.</summary>
    /// <param name="expression">The expression to test.</param>
    /// <param name="semanticModel">The semantic model used to resolve symbols.</param>
    /// <param name="cancellationToken">The token used to cancel semantic-model lookups.</param>
    /// <param name="clock">When this method returns <see langword="true"/>, <see cref="DateTimeOffset"/> and the provider expression.</param>
    /// <returns><see langword="true"/> if <paramref name="expression"/> is such a call; otherwise, <see langword="false"/>.</returns>
    private static bool TryGetTimeProviderNow(
        ExpressionSyntax expression,
        SemanticModel semanticModel,
        CancellationToken cancellationToken,
        out (ITypeSymbol Type, ExpressionSyntax? TimeProvider) clock
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        clock = default;

        if (
            expression
                is not InvocationExpressionSyntax
                {
                    Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "GetUtcNow" } access,
                    ArgumentList.Arguments.Count: 0,
                } invocation
            || semanticModel.GetSymbolInfo(invocation, cancellationToken).Symbol
                is not IMethodSymbol { IsStatic: false } method
        )
        {
            return false;
        }

        var timeProvider = semanticModel.Compilation.GetTypeByMetadataName(TimeProviderMetadataName);
        var dateTimeOffset = semanticModel.Compilation.GetTypeByMetadataName(DateTimeOffsetMetadataName);

        if (
            timeProvider is null
            || dateTimeOffset is null
            || !SymbolEqualityComparer.Default.Equals(method.ContainingType, timeProvider)
        )
        {
            return false;
        }

        clock = (dateTimeOffset, access.Expression);
        return true;
    }
}
