namespace NetEvolve.Arguments.Analyser;

using Microsoft.CodeAnalysis;

// Stryker disable once String, Boolean : static initialiser mutants cannot be attributed by the MTP runner (Stryker 5.0.0) and stay Pending
/// <summary>Holds the <see cref="DiagnosticDescriptor"/> for every rule (NEA0001-NEA0012) exposed by this analyzer package.</summary>
internal static class DiagnosticDescriptors
{
    /// <summary>The base URL under which every rule's Markdown documentation page is published.</summary>
    private const string HelpLinkBase = "https://github.com/dailydevops/arguments/blob/main/docs/analysers";

    /// <summary>NEA0001: reports a null-check-then-throw pattern that can be replaced by <c>ArgumentNullException.ThrowIfNull</c>.</summary>
    public static readonly DiagnosticDescriptor ThrowIfNull = new(
        id: "NEA0001",
        title: "Use ArgumentNullException.ThrowIfNull",
        messageFormat: "Use 'ArgumentNullException.ThrowIfNull({0})' instead of the explicit null-check and throw",
        category: "Maintainability",
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: "A null-check that throws ArgumentNullException can be replaced by the ArgumentNullException.ThrowIfNull throw-helper, which works on every target framework supported by NetEvolve.Arguments, including those that predate .NET 6.",
        helpLinkUri: $"{HelpLinkBase}/NEA0001.md"
    );

    /// <summary>NEA0002: reports a <c>string.IsNullOrEmpty</c>/<c>IsNullOrWhiteSpace</c>-then-throw pattern that can be replaced by an <c>ArgumentException</c> throw-helper.</summary>
    public static readonly DiagnosticDescriptor ThrowIfNullOrEmpty = new(
        id: "NEA0002",
        title: "Use ArgumentException throw helper",
        messageFormat: "Use 'ArgumentException.{0}({1})' instead of the explicit check and throw",
        category: "Maintainability",
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: "A string.IsNullOrEmpty/IsNullOrWhiteSpace check that throws ArgumentException or ArgumentNullException can be replaced by the ArgumentException.ThrowIfNullOrEmpty/ThrowIfNullOrWhiteSpace throw-helper, which works on every target framework supported by NetEvolve.Arguments, including those that predate .NET 8.",
        helpLinkUri: $"{HelpLinkBase}/NEA0002.md"
    );

    /// <summary>NEA0003: reports a comparison-then-throw pattern that can be replaced by an <c>ArgumentOutOfRangeException</c> throw-helper.</summary>
    public static readonly DiagnosticDescriptor ThrowIfOutOfRange = new(
        id: "NEA0003",
        title: "Use ArgumentOutOfRangeException throw helper",
        messageFormat: "Use 'ArgumentOutOfRangeException.{0}({1})' instead of the explicit comparison and throw",
        category: "Maintainability",
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: "A comparison that throws ArgumentOutOfRangeException can be replaced by an ArgumentOutOfRangeException throw-helper, which works on every target framework supported by NetEvolve.Arguments, including those that predate .NET 8.",
        helpLinkUri: $"{HelpLinkBase}/NEA0003.md"
    );

    /// <summary>NEA0004: reports a default-value-check-then-throw pattern that can be replaced by <c>ArgumentException.ThrowIfDefault</c>.</summary>
    public static readonly DiagnosticDescriptor ThrowIfDefault = new(
        id: "NEA0004",
        title: "Use ArgumentException.ThrowIfDefault",
        messageFormat: "Use 'ArgumentException.ThrowIfDefault({0})' instead of the explicit default-value check and throw",
        category: "Maintainability",
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: "A default-value check that throws ArgumentException can be replaced by the ArgumentException.ThrowIfDefault throw-helper provided by NetEvolve.Arguments.",
        helpLinkUri: $"{HelpLinkBase}/NEA0004.md"
    );

    /// <summary>NEA0005: reports a disposed-check-then-throw pattern that can be replaced by <c>ObjectDisposedException.ThrowIf</c>.</summary>
    public static readonly DiagnosticDescriptor ThrowIfDisposed = new(
        id: "NEA0005",
        title: "Use ObjectDisposedException.ThrowIf",
        messageFormat: "Use 'ObjectDisposedException.ThrowIf({0}, this)' instead of the explicit disposed-check and throw",
        category: "Maintainability",
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: "A disposed-check that throws ObjectDisposedException can be replaced by the ObjectDisposedException.ThrowIf throw-helper, which works on every target framework supported by NetEvolve.Arguments, including those that predate .NET 7.",
        helpLinkUri: $"{HelpLinkBase}/NEA0005.md"
    );

    /// <summary>NEA0006: reports a string-length-comparison-then-throw pattern that can be replaced by an <c>ArgumentException</c> throw-helper.</summary>
    public static readonly DiagnosticDescriptor ThrowIfLength = new(
        id: "NEA0006",
        title: "Use ArgumentException string-length throw helper",
        messageFormat: "Use 'ArgumentException.{0}({1})' instead of the explicit string length comparison and throw",
        category: "Maintainability",
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: "A string length comparison that throws ArgumentException can be replaced by the ArgumentException.ThrowIfLengthGreaterThan/ThrowIfLengthLessThan/ThrowIfLengthOutOfRange throw-helper provided by NetEvolve.Arguments.",
        helpLinkUri: $"{HelpLinkBase}/NEA0006.md"
    );

    /// <summary>NEA0007: reports a collection-count-comparison-then-throw pattern that can be replaced by an <c>ArgumentException</c> throw-helper.</summary>
    public static readonly DiagnosticDescriptor ThrowIfCount = new(
        id: "NEA0007",
        title: "Use ArgumentException collection-count throw helper",
        messageFormat: "Use 'ArgumentException.{0}({1})' instead of the explicit collection count comparison and throw",
        category: "Maintainability",
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: "A collection count comparison that throws ArgumentException can be replaced by the ArgumentException.ThrowIfCountGreaterThan/ThrowIfCountLessThan/ThrowIfCountOutOfRange throw-helper provided by NetEvolve.Arguments.",
        helpLinkUri: $"{HelpLinkBase}/NEA0007.md"
    );

    /// <summary>NEA0008: reports a white-space-check-then-throw pattern that can be replaced by <c>ArgumentException.ThrowIfContainsWhiteSpace</c>.</summary>
    public static readonly DiagnosticDescriptor ThrowIfContainsWhiteSpace = new(
        id: "NEA0008",
        title: "Use ArgumentException.ThrowIfContainsWhiteSpace",
        messageFormat: "Use 'ArgumentException.ThrowIfContainsWhiteSpace({0})' instead of the explicit white-space check and throw",
        category: "Maintainability",
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: "A check for white-space characters that throws ArgumentException can be replaced by the ArgumentException.ThrowIfContainsWhiteSpace throw-helper provided by NetEvolve.Arguments.",
        helpLinkUri: $"{HelpLinkBase}/NEA0008.md"
    );

    /// <summary>NEA0009: reports a <c>Guid.Empty</c>-check-then-throw pattern that can be replaced by <c>ArgumentException.ThrowIfEmptyGuid</c>.</summary>
    public static readonly DiagnosticDescriptor ThrowIfEmptyGuid = new(
        id: "NEA0009",
        title: "Use ArgumentException.ThrowIfEmptyGuid",
        messageFormat: "Use 'ArgumentException.ThrowIfEmptyGuid({0})' instead of the explicit Guid.Empty check and throw",
        category: "Maintainability",
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: "A Guid.Empty check that throws ArgumentException can be replaced by the ArgumentException.ThrowIfEmptyGuid throw-helper provided by NetEvolve.Arguments.",
        helpLinkUri: $"{HelpLinkBase}/NEA0009.md"
    );

    /// <summary>NEA0010: reports a null-or-empty-collection-check-then-throw pattern that can be replaced by <c>ArgumentException.ThrowIfNullOrEmpty</c>.</summary>
    public static readonly DiagnosticDescriptor ThrowIfNullOrEmptyCollection = new(
        id: "NEA0010",
        title: "Use ArgumentException.ThrowIfNullOrEmpty for collections",
        messageFormat: "Use 'ArgumentException.ThrowIfNullOrEmpty({0})' instead of the explicit null-or-empty collection check and throw",
        category: "Maintainability",
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: "A null-or-empty collection check that throws ArgumentException or ArgumentNullException can be replaced by the ArgumentException.ThrowIfNullOrEmpty collection throw-helper provided by NetEvolve.Arguments.",
        helpLinkUri: $"{HelpLinkBase}/NEA0010.md"
    );

    /// <summary>NEA0011: reports a LINQ duplicate-check-then-throw pattern that can be replaced by <c>ArgumentException.ThrowIfContainsDuplicates</c>.</summary>
    public static readonly DiagnosticDescriptor ThrowIfContainsDuplicates = new(
        id: "NEA0011",
        title: "Use ArgumentException.ThrowIfContainsDuplicates",
        messageFormat: "Use 'ArgumentException.ThrowIfContainsDuplicates({0})' instead of the explicit duplicate check and throw",
        category: "Maintainability",
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: "A LINQ-based duplicate check that throws ArgumentException can be replaced by the ArgumentException.ThrowIfContainsDuplicates throw-helper provided by NetEvolve.Arguments.",
        helpLinkUri: $"{HelpLinkBase}/NEA0011.md"
    );

    /// <summary>NEA0012: reports a UTC-now-comparison-then-throw pattern that can be replaced by <c>ArgumentOutOfRangeException.ThrowIfInPast</c> or <c>ThrowIfInFuture</c>.</summary>
    public static readonly DiagnosticDescriptor ThrowIfInPastOrFuture = new(
        id: "NEA0012",
        title: "Use ArgumentOutOfRangeException.ThrowIfInPast/ThrowIfInFuture",
        messageFormat: "Use 'ArgumentOutOfRangeException.{0}({1})' instead of the explicit UTC time comparison and throw",
        category: "Maintainability",
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: "A comparison against DateTime.UtcNow, DateTimeOffset.UtcNow or TimeProvider.GetUtcNow() that throws ArgumentOutOfRangeException can be replaced by the ArgumentOutOfRangeException.ThrowIfInPast/ThrowIfInFuture throw-helper provided by NetEvolve.Arguments on .NET 8 and later.",
        helpLinkUri: $"{HelpLinkBase}/NEA0012.md"
    );
}
