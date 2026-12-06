namespace NetEvolve.Arguments.Tests.Unit;

using System;

public sealed class ArgumentException_ThrowIfNullOrEmptyGuidTests
{
    private const string GuidMessage = "The GUID cannot be empty.";

    [Test]
    public void ThrowIfNullOrEmpty_NullableGuid_WhenNull_ThrowsArgumentNullException()
    {
        // Arrange
        Guid? argument = null;

        // Act
        void Act() => ArgumentException.ThrowIfNullOrEmpty(argument);

        // Assert
        _ = Assert.Throws<ArgumentNullException>("argument", Act);
    }

    [Test]
    public async Task ThrowIfNullOrEmpty_NullableGuid_WhenEmpty_ThrowsArgumentException()
    {
        // Arrange
        Guid? argument = Guid.Empty;

        // Act
        void Act() => ArgumentException.ThrowIfNullOrEmpty(argument);

        // Assert
        var exception = Assert.Throws<ArgumentException>("argument", Act);
        _ = await Assert.That(exception.Message).StartsWith(GuidMessage);
    }

    [Test]
    public async Task ThrowIfNullOrEmpty_NullableGuid_WhenValid_DoesNotThrow()
    {
        // Arrange
        Guid? argument = Guid.NewGuid();

        // Act & Assert
        ArgumentException.ThrowIfNullOrEmpty(argument);
        _ = await Assert.That(argument).IsNotNull();
    }

    [Test]
    public async Task ThrowIfNullOrEmpty_NullableGuid_WhenParamNameIsGiven_UsesIt()
    {
        // Arrange
        Guid? argument = Guid.Empty;

        // Act
        void Act() => ArgumentException.ThrowIfNullOrEmpty(argument, "custom");

        // Assert
        var exception = Assert.Throws<ArgumentException>(Act);
        _ = await Assert.That(exception.ParamName).IsEqualTo("custom");
    }

    // Overload resolution: these tests only compile if no call is ambiguous; the exception message
    // identifies the overload that was bound.

    [Test]
    public async Task ThrowIfNullOrEmpty_GuidArgument_BindsToGuidOverload()
    {
        // Arrange
        var argument = Guid.Empty;

        // Act
        void Act() => ArgumentException.ThrowIfNullOrEmpty(argument);

        // Assert
        var exception = Assert.Throws<ArgumentException>("argument", Act);
        _ = await Assert.That(exception.Message).StartsWith(GuidMessage);
    }

    [Test]
    public async Task ThrowIfNullOrEmpty_StringArgument_BindsToStringOverload()
    {
        // Arrange
        var argument = string.Empty;

        // Act
        void Act() => ArgumentException.ThrowIfNullOrEmpty(argument);

        // Assert
        var exception = Assert.Throws<ArgumentException>("argument", Act);
        _ = await Assert.That(exception.Message).StartsWith("The value cannot be an empty string");
    }

    [Test]
    public void ThrowIfNullOrEmpty_NullableStringArgument_BindsToStringOverload()
    {
        // Arrange
        string? argument = null;

        // Act
        void Act() => ArgumentException.ThrowIfNullOrEmpty(argument);

        // Assert
        _ = Assert.Throws<ArgumentNullException>("argument", Act);
    }

    [Test]
    public void ThrowIfNullOrEmpty_NullLiteral_IsNotAmbiguousAndThrowsArgumentNullException()
    {
        // Act
        static void Act() => ArgumentException.ThrowIfNullOrEmpty(null);

        // Assert
        _ = Assert.Throws<ArgumentNullException>(Act);
    }
}
