namespace NetEvolve.Arguments.Analyser.Tests.Unit;

using System.Threading;

public sealed class ThrowIfContainsDuplicatesAnalyzerTests
{
    [Test]
    [Arguments("argument.Distinct().Count() != argument.Count()")]
    [Arguments("argument.Count() != argument.Distinct().Count()")]
    [Arguments("argument.Count() > argument.Distinct().Count()")]
    [Arguments("argument.Distinct().Count() < argument.Count()")]
    [Arguments("argument.Distinct(StringComparer.Ordinal).Count() != argument.Count()")]
    [Arguments("argument.GroupBy(x => x).Any(g => g.Count() > 1)")]
    [Arguments("argument.GroupBy(item => item).Any(group => group.Count() > 1)")]
    [Arguments("argument.GroupBy(x => x, StringComparer.Ordinal).Any(g => g.Count() > 1)")]
    public async Task Analyze_WhenDuplicateCheckThrowsArgumentException_ReportsDiagnostic(
        string condition,
        CancellationToken cancellationToken = default
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        var source = $$"""
            using System;
            using System.Collections.Generic;
            using System.Linq;

            class C
            {
                void M(IEnumerable<string> argument)
                {
                    if ({{condition}}) throw new ArgumentException(nameof(argument));
                }
            }
            """;

        var diagnostics = await AnalyzerVerifier.GetDiagnosticsAsync(
            new ThrowIfContainsDuplicatesAnalyzer(),
            source,
            cancellationToken: cancellationToken
        );

        _ = await Assert.That(diagnostics).Count().IsEqualTo(1);
        _ = await Assert.That(diagnostics[0].Id).IsEqualTo("NEA0011");
    }

    [Test]
    [Arguments(
        "if (argument.Distinct().Count() != argument.Count()) throw new ArgumentNullException(nameof(argument));"
    )]
    [Arguments(
        "if (argument.Distinct().Count() != argument.Count()) throw new ArgumentException(\"custom\", nameof(argument));"
    )]
    [Arguments("if (argument.Distinct().Count() != other.Count()) throw new ArgumentException(nameof(argument));")]
    [Arguments("if (argument.Distinct().Count() == argument.Count()) throw new ArgumentException(nameof(argument));")]
    [Arguments("if (argument.Distinct().Count() > argument.Count()) throw new ArgumentException(nameof(argument));")]
    [Arguments(
        "if (argument.Distinct().Count(x => x.Length > 1) != argument.Count()) throw new ArgumentException(nameof(argument));"
    )]
    [Arguments(
        "if (argument.Select(x => x.Trim()).Distinct().Count() != argument.Count()) throw new ArgumentException(nameof(argument));"
    )]
    [Arguments(
        "if (argument.GroupBy(x => x.Length).Any(g => g.Count() > 1)) throw new ArgumentException(nameof(argument));"
    )]
    [Arguments("if (argument.GroupBy(x => x).Any(g => g.Count() > 2)) throw new ArgumentException(nameof(argument));")]
    [Arguments("if (argument.GroupBy(x => x).Any()) throw new ArgumentException(nameof(argument));")]
    [Arguments(
        "if (argument.GroupBy(x => x, x => x).Any(g => g.Count() > 1)) throw new ArgumentException(nameof(argument));"
    )]
    [Arguments(
        """
        if (argument.Distinct().Count() != argument.Count())
        {
            throw new ArgumentException(nameof(argument));
        }
        else
        {
        }
        """
    )]
    public async Task Analyze_WhenConditionOrExceptionIsNotRecognized_DoesNotReportDiagnostic(
        string statement,
        CancellationToken cancellationToken = default
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        var source = $$"""
            using System;
            using System.Collections.Generic;
            using System.Linq;

            class C
            {
                void M(IEnumerable<string> argument, IEnumerable<string> other)
                {
                    {{statement}}
                }
            }
            """;

        var diagnostics = await AnalyzerVerifier.GetDiagnosticsAsync(
            new ThrowIfContainsDuplicatesAnalyzer(),
            source,
            cancellationToken: cancellationToken
        );

        _ = await Assert.That(diagnostics).IsEmpty();
    }

    [Test]
    public async Task Analyze_WhenDistinctIsUserDefinedExtension_DoesNotReportDiagnostic(
        CancellationToken cancellationToken = default
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        const string source = """
            using System;
            using System.Collections.Generic;
            using System.Linq;

            static class Ext
            {
                public static IEnumerable<T> Distinct<T>(this List<T> list) => list;
            }

            class C
            {
                void M(List<int> argument)
                {
                    if (argument.Distinct().Count() != argument.Count()) throw new ArgumentException(nameof(argument));
                }
            }
            """;

        var diagnostics = await AnalyzerVerifier.GetDiagnosticsAsync(
            new ThrowIfContainsDuplicatesAnalyzer(),
            source,
            cancellationToken: cancellationToken
        );

        _ = await Assert.That(diagnostics).IsEmpty();
    }

    [Test]
    [Arguments(
        "argument.Distinct().Count() != argument.Count()",
        "ArgumentException.ThrowIfContainsDuplicates(argument);"
    )]
    [Arguments(
        "argument.Count() > argument.Distinct().Count()",
        "ArgumentException.ThrowIfContainsDuplicates(argument);"
    )]
    [Arguments(
        "argument.GroupBy(x => x).Any(g => g.Count() > 1)",
        "ArgumentException.ThrowIfContainsDuplicates(argument);"
    )]
    [Arguments(
        "argument.Distinct(StringComparer.Ordinal).Count() != argument.Count()",
        "ArgumentException.ThrowIfContainsDuplicates(argument, StringComparer.Ordinal);"
    )]
    [Arguments(
        "argument.GroupBy(x => x, StringComparer.Ordinal).Any(g => g.Count() > 1)",
        "ArgumentException.ThrowIfContainsDuplicates(argument, StringComparer.Ordinal);"
    )]
    public async Task CodeFix_WhenApplied_ReplacesWithThrowIfContainsDuplicatesCall(
        string condition,
        string expectedStatement,
        CancellationToken cancellationToken = default
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        var source = $$"""
            using System;
            using System.Collections.Generic;
            using System.Linq;

            class C
            {
                void M(IEnumerable<string> argument)
                {
                    if ({{condition}}) throw new ArgumentException(nameof(argument));
                }
            }
            """;

        var fixedSource = await AnalyzerVerifier.ApplyFixAsync(
            new ThrowIfContainsDuplicatesAnalyzer(),
            new ThrowIfContainsDuplicatesCodeFixProvider(),
            source,
            cancellationToken: cancellationToken
        );

        var expected = $$"""
            using System;
            using System.Collections.Generic;
            using System.Linq;

            class C
            {
                void M(IEnumerable<string> argument)
                {
                    {{expectedStatement}}
                }
            }
            """;

        _ = await Assert.That(fixedSource).IsEqualTo(expected);
    }
}
