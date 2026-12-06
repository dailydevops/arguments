namespace NetEvolve.Arguments.Analyser.Tests.Unit;

using System.Threading;

public sealed class ThrowIfInPastOrFutureAnalyzerTests
{
    [Test]
    [Arguments("DateTime", "value < DateTime.UtcNow")]
    [Arguments("DateTime", "DateTime.UtcNow > value")]
    [Arguments("DateTime", "value > DateTime.UtcNow")]
    [Arguments("DateTime", "DateTime.UtcNow < value")]
    [Arguments("DateTime", "value < timeProvider.GetUtcNow().UtcDateTime")]
    [Arguments("DateTimeOffset", "value < DateTimeOffset.UtcNow")]
    [Arguments("DateTimeOffset", "DateTimeOffset.UtcNow < value")]
    [Arguments("DateTimeOffset", "value > timeProvider.GetUtcNow()")]
    [Arguments("DateTimeOffset", "(value < DateTimeOffset.UtcNow)")]
    public async Task Analyze_WhenUtcNowComparisonThrows_ReportsDiagnostic(
        string type,
        string condition,
        CancellationToken cancellationToken = default
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        var source = $$"""
            using System;

            class C
            {
                void M({{type}} value, TimeProvider timeProvider)
                {
                    if ({{condition}}) throw new ArgumentOutOfRangeException(nameof(value));
                }
            }
            """;

        var diagnostics = await AnalyzerVerifier.GetDiagnosticsAsync(
            new ThrowIfInPastOrFutureAnalyzer(),
            source,
            useLegacyReferences: false,
            cancellationToken: cancellationToken
        );

        _ = await Assert.That(diagnostics).Count().IsEqualTo(1);
        _ = await Assert.That(diagnostics[0].Id).IsEqualTo("NEA0012");
    }

    [Test]
    [Arguments("DateTime", "value < DateTime.Now")]
    [Arguments("DateTime", "DateTime.Now > value")]
    [Arguments("DateTimeOffset", "value < DateTimeOffset.Now")]
    [Arguments("DateTime", "value <= DateTime.UtcNow")]
    [Arguments("DateTime", "value >= DateTime.UtcNow")]
    [Arguments("DateTime", "value == DateTime.UtcNow")]
    [Arguments("DateTime", "value < DateTime.Today")]
    [Arguments("DateTime", "value < timeProvider.GetUtcNow()")]
    [Arguments("DateTime", "value < timeProvider.GetLocalNow().DateTime")]
    [Arguments("DateTimeOffset", "value < DateTime.UtcNow")]
    [Arguments("DateTimeOffset", "value < timeProvider.GetLocalNow()")]
    [Arguments("DateTime", "DateTime.UtcNow < DateTime.UtcNow")]
    public async Task Analyze_WhenComparisonIsNotEquivalent_DoesNotReportDiagnostic(
        string type,
        string condition,
        CancellationToken cancellationToken = default
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        var source = $$"""
            using System;

            class C
            {
                void M({{type}} value, TimeProvider timeProvider)
                {
                    if ({{condition}}) throw new ArgumentOutOfRangeException(nameof(value));
                }
            }
            """;

        var diagnostics = await AnalyzerVerifier.GetDiagnosticsAsync(
            new ThrowIfInPastOrFutureAnalyzer(),
            source,
            useLegacyReferences: false,
            cancellationToken: cancellationToken
        );

        _ = await Assert.That(diagnostics).IsEmpty();
    }

    [Test]
    [Arguments("if (value < DateTime.UtcNow) throw new ArgumentException(nameof(value));")]
    [Arguments("if (value < DateTime.UtcNow) throw new ArgumentOutOfRangeException(nameof(value), \"custom\");")]
    [Arguments("if (value < DateTime.UtcNow) throw new ArgumentOutOfRangeException(nameof(other));")]
    [Arguments(
        "if (value < DateTime.UtcNow) { Console.WriteLine(); throw new ArgumentOutOfRangeException(nameof(value)); }"
    )]
    [Arguments(
        "if (value < DateTime.UtcNow) throw new ArgumentOutOfRangeException(nameof(value)); else Console.WriteLine();"
    )]
    public async Task Analyze_WhenThrowIsNotRecognized_DoesNotReportDiagnostic(
        string statement,
        CancellationToken cancellationToken = default
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        var source = $$"""
            using System;

            class C
            {
                void M(DateTime value, DateTime other)
                {
                    {{statement}}
                }
            }
            """;

        var diagnostics = await AnalyzerVerifier.GetDiagnosticsAsync(
            new ThrowIfInPastOrFutureAnalyzer(),
            source,
            useLegacyReferences: false,
            cancellationToken: cancellationToken
        );

        _ = await Assert.That(diagnostics).IsEmpty();
    }

    [Test]
    public async Task Analyze_WhenTimeProviderIsUnavailable_DoesNotReportDiagnostic(
        CancellationToken cancellationToken = default
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        const string source = """
            using System;

            class C
            {
                void M(DateTime value)
                {
                    if (value < DateTime.UtcNow) throw new ArgumentOutOfRangeException(nameof(value));
                }
            }
            """;

        var diagnostics = await AnalyzerVerifier.GetDiagnosticsAsync(
            new ThrowIfInPastOrFutureAnalyzer(),
            source,
            useLegacyReferences: true,
            cancellationToken: cancellationToken
        );

        _ = await Assert.That(diagnostics).IsEmpty();
    }

    [Test]
    public async Task Analyze_WhenUtcNowIsUserDefined_DoesNotReportDiagnostic(
        CancellationToken cancellationToken = default
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        const string source = """
            using System;

            static class Clock
            {
                public static DateTime UtcNow => DateTime.MinValue;
            }

            class C
            {
                void M(DateTime value)
                {
                    if (value < Clock.UtcNow) throw new ArgumentOutOfRangeException(nameof(value));
                }
            }
            """;

        var diagnostics = await AnalyzerVerifier.GetDiagnosticsAsync(
            new ThrowIfInPastOrFutureAnalyzer(),
            source,
            useLegacyReferences: false,
            cancellationToken: cancellationToken
        );

        _ = await Assert.That(diagnostics).IsEmpty();
    }

    [Test]
    [Arguments("value < DateTime.UtcNow", "ThrowIfInPast(value)")]
    [Arguments("DateTime.UtcNow > value", "ThrowIfInPast(value)")]
    [Arguments("value > DateTime.UtcNow", "ThrowIfInFuture(value)")]
    [Arguments("DateTime.UtcNow < value", "ThrowIfInFuture(value)")]
    public async Task CodeFix_WhenApplied_ReplacesWithStaticClockHelperCall(
        string condition,
        string expectedCall,
        CancellationToken cancellationToken = default
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        var source = $$"""
            using System;

            class C
            {
                void M(DateTime value)
                {
                    if ({{condition}}) throw new ArgumentOutOfRangeException(nameof(value));
                }
            }
            """;

        var fixedSource = await AnalyzerVerifier.ApplyFixAsync(
            new ThrowIfInPastOrFutureAnalyzer(),
            new ThrowIfInPastOrFutureCodeFixProvider(),
            source,
            useLegacyReferences: false,
            cancellationToken: cancellationToken
        );

        var expected = $$"""
            using System;

            class C
            {
                void M(DateTime value)
                {
                    ArgumentOutOfRangeException.{{expectedCall}};
                }
            }
            """;

        _ = await Assert.That(fixedSource).IsEqualTo(expected);
    }

    [Test]
    [Arguments("DateTimeOffset", "value < timeProvider.GetUtcNow()", "ThrowIfInPast(value, timeProvider)")]
    [Arguments("DateTimeOffset", "timeProvider.GetUtcNow() < value", "ThrowIfInFuture(value, timeProvider)")]
    [Arguments("DateTime", "value > timeProvider.GetUtcNow().UtcDateTime", "ThrowIfInFuture(value, timeProvider)")]
    [Arguments("DateTimeOffset", "value < DateTimeOffset.UtcNow", "ThrowIfInPast(value)")]
    public async Task CodeFix_WhenTimeProviderOrOffsetIsUsed_ReplacesWithMatchingHelperCall(
        string type,
        string condition,
        string expectedCall,
        CancellationToken cancellationToken = default
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        var source = $$"""
            using System;

            class C
            {
                void M({{type}} value, TimeProvider timeProvider)
                {
                    if ({{condition}}) throw new ArgumentOutOfRangeException(nameof(value));
                }
            }
            """;

        var fixedSource = await AnalyzerVerifier.ApplyFixAsync(
            new ThrowIfInPastOrFutureAnalyzer(),
            new ThrowIfInPastOrFutureCodeFixProvider(),
            source,
            useLegacyReferences: false,
            cancellationToken: cancellationToken
        );

        var expected = $$"""
            using System;

            class C
            {
                void M({{type}} value, TimeProvider timeProvider)
                {
                    ArgumentOutOfRangeException.{{expectedCall}};
                }
            }
            """;

        _ = await Assert.That(fixedSource).IsEqualTo(expected);
    }

    [Test]
    public async Task CodeFix_WhenFixAllIsApplied_ReplacesEveryMatch(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        const string source = """
            using System;

            class C
            {
                void M(DateTime a, DateTime b)
                {
                    if (a < DateTime.UtcNow) throw new ArgumentOutOfRangeException(nameof(a));
                    if (b > DateTime.UtcNow) throw new ArgumentOutOfRangeException(nameof(b));
                }
            }
            """;

        var fixedSource = await AnalyzerVerifier.ApplyFixAllAsync(
            new ThrowIfInPastOrFutureAnalyzer(),
            new ThrowIfInPastOrFutureCodeFixProvider(),
            source,
            useLegacyReferences: false,
            cancellationToken: cancellationToken
        );

        const string expected = """
            using System;

            class C
            {
                void M(DateTime a, DateTime b)
                {
                    ArgumentOutOfRangeException.ThrowIfInPast(a);
                    ArgumentOutOfRangeException.ThrowIfInFuture(b);
                }
            }
            """;

        _ = await Assert.That(fixedSource).IsEqualTo(expected);
    }
}
