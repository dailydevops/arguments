#if NET6_0_OR_GREATER
namespace NetEvolve.Arguments.Tests.Unit;

using System;

public sealed class ArgumentException_ThrowIfEmptySpanTests
{
    [Test]
    public async Task ThrowIfEmpty_ReadOnlySpan_WhenEmpty_ThrowsArgumentException()
    {
        void Act()
        {
            ReadOnlySpan<int> argument = [];
            ArgumentException.ThrowIfEmpty(argument);
        }

        var exception = Assert.Throws<ArgumentException>("argument", Act);
        _ = await Assert.That(exception.Message).Contains("The span cannot be empty.");
    }

    [Test]
    public void ThrowIfEmpty_ReadOnlySpan_WhenNotEmpty_DoesNotThrow()
    {
        ReadOnlySpan<int> argument = [1];

        ArgumentException.ThrowIfEmpty(argument);
    }

    [Test]
    public async Task ThrowIfEmpty_Span_WhenEmpty_ThrowsArgumentException()
    {
        void Act()
        {
            Span<int> argument = [];
            ArgumentException.ThrowIfEmpty(argument);
        }

        var exception = Assert.Throws<ArgumentException>("argument", Act);
        _ = await Assert.That(exception.Message).Contains("The span cannot be empty.");
    }

    [Test]
    public void ThrowIfEmpty_Span_WhenNotEmpty_DoesNotThrow()
    {
        Span<int> argument = new int[] { 1 };

        ArgumentException.ThrowIfEmpty(argument);
    }

    [Test]
    public void ThrowIfEmpty_WhenParamNameIsGiven_UsesIt()
    {
        void Act() => ArgumentException.ThrowIfEmpty(ReadOnlySpan<int>.Empty, "custom");

        _ = Assert.Throws<ArgumentException>("custom", Act);
    }

    [Test]
    public void ThrowIfEmpty_Array_WhenEmpty_ThrowsArgumentException()
    {
        void Act()
        {
            var argument = Array.Empty<int>();
            ArgumentException.ThrowIfEmpty(argument);
        }

        _ = Assert.Throws<ArgumentException>("argument", Act);
    }

    [Test]
    public void ThrowIfEmpty_Array_WhenNotEmpty_DoesNotThrow()
    {
        var argument = new[] { 1 };

        ArgumentException.ThrowIfEmpty(argument);
    }

    [Test]
    public void ThrowIfEmpty_String_WhenEmpty_ThrowsArgumentException()
    {
        void Act()
        {
            var argument = string.Empty;
            ArgumentException.ThrowIfEmpty(argument);
        }

        _ = Assert.Throws<ArgumentException>("argument", Act);
    }

    [Test]
    public void ThrowIfEmpty_String_WhenNotEmpty_DoesNotThrow()
    {
        var argument = "a";

        ArgumentException.ThrowIfEmpty(argument);
    }

    [Test]
    public void ThrowIfEmpty_StringLiteral_WhenNotEmpty_DoesNotThrow() => ArgumentException.ThrowIfEmpty("a");

    [Test]
    public void ThrowIfEmpty_StringLiteral_WhenEmpty_ThrowsWithLiteralAsParamName() =>
        _ = Assert.Throws<ArgumentException>("\"\"", () => ArgumentException.ThrowIfEmpty(""));

    [Test]
    public void ThrowIfEmpty_String_WhenParamNameIsGiven_UsesIt() =>
        _ = Assert.Throws<ArgumentException>("custom", () => ArgumentException.ThrowIfEmpty(string.Empty, "custom"));

    [Test]
    public void ThrowIfNullOrEmpty_ArrayAndString_KeepBindingToExistingOverloads()
    {
        string[]? nullArray = null;
        string? nullString = null;

        // Null reaches the null-aware overloads, proving they are still chosen over any span overload.
        _ = Assert.Throws<ArgumentNullException>("nullArray", () => ArgumentException.ThrowIfNullOrEmpty(nullArray));
        _ = Assert.Throws<ArgumentNullException>("nullString", () => ArgumentException.ThrowIfNullOrEmpty(nullString));
        _ = Assert.Throws<ArgumentException>("empty", () =>
        {
            var empty = Array.Empty<int>();
            ArgumentException.ThrowIfNullOrEmpty(empty);
        });
    }
}
#endif
