namespace NetEvolve.Arguments.Tests.Unit;

using System;

public sealed class ArgumentOutOfRangeException_ThrowIfNotDefinedTests
{
    private enum ByteKind : byte
    {
        A = 1,
        B = 200,
    }

    private enum IntKind
    {
        Negative = -5,
        Zero = 0,
        Two = 2,
    }

    private enum LongKind : long
    {
        Small = 1,
        Big = long.MaxValue,
    }

    private enum UnsignedLongKind : ulong
    {
        Small = 1,
        Big = ulong.MaxValue,
    }

    [Flags]
    private enum Permissions
    {
        None = 0,
        Read = 1,
        Write = 2,
    }

    [Test]
    public void ThrowIfNotDefined_WhenByteKindDefined_DoesNotThrow()
    {
        ArgumentOutOfRangeException.ThrowIfNotDefined(ByteKind.A);
        ArgumentOutOfRangeException.ThrowIfNotDefined(ByteKind.B);
    }

    [Test]
    public void ThrowIfNotDefined_WhenIntKindDefined_DoesNotThrow()
    {
        ArgumentOutOfRangeException.ThrowIfNotDefined(IntKind.Negative);
        ArgumentOutOfRangeException.ThrowIfNotDefined(IntKind.Zero);
        ArgumentOutOfRangeException.ThrowIfNotDefined(IntKind.Two);
    }

    [Test]
    public void ThrowIfNotDefined_WhenLongKindDefined_DoesNotThrow()
    {
        ArgumentOutOfRangeException.ThrowIfNotDefined(LongKind.Small);
        ArgumentOutOfRangeException.ThrowIfNotDefined(LongKind.Big);
    }

    [Test]
    public void ThrowIfNotDefined_WhenUnsignedLongKindDefined_DoesNotThrow()
    {
        ArgumentOutOfRangeException.ThrowIfNotDefined(UnsignedLongKind.Small);
        ArgumentOutOfRangeException.ThrowIfNotDefined(UnsignedLongKind.Big);
    }

    [Test]
    public void ThrowIfNotDefined_WhenByteKindUndefined_Throws()
    {
        var argument = (ByteKind)2;

        void Act() => ArgumentOutOfRangeException.ThrowIfNotDefined(argument);

        _ = Assert.Throws<ArgumentOutOfRangeException>("argument", Act);
    }

    [Test]
    public void ThrowIfNotDefined_WhenIntKindUndefined_Throws()
    {
        var argument = (IntKind)1;

        void Act() => ArgumentOutOfRangeException.ThrowIfNotDefined(argument);

        _ = Assert.Throws<ArgumentOutOfRangeException>("argument", Act);
    }

    [Test]
    public void ThrowIfNotDefined_WhenLongKindUndefined_Throws()
    {
        var argument = (LongKind)(long.MinValue);

        void Act() => ArgumentOutOfRangeException.ThrowIfNotDefined(argument);

        _ = Assert.Throws<ArgumentOutOfRangeException>("argument", Act);
    }

    [Test]
    public void ThrowIfNotDefined_WhenUnsignedLongKindUndefined_Throws()
    {
        var argument = (UnsignedLongKind)(ulong.MaxValue - 1);

        void Act() => ArgumentOutOfRangeException.ThrowIfNotDefined(argument);

        _ = Assert.Throws<ArgumentOutOfRangeException>("argument", Act);
    }

    [Test]
    public async Task ThrowIfNotDefined_WhenUndefined_SetsParamNameActualValueAndMessage()
    {
        var color = (IntKind)42;

        void Act() => ArgumentOutOfRangeException.ThrowIfNotDefined(color);

        var exception = Assert.Throws<ArgumentOutOfRangeException>("color", Act);
        _ = await Assert.That(exception.ParamName).IsEqualTo("color");
        _ = await Assert.That(exception.ActualValue).IsEqualTo((IntKind)42);
        _ = await Assert.That(exception.Message).Contains("IntKind").And.Contains("42");
    }

    [Test]
    public async Task ThrowIfNotDefined_WhenExplicitParamName_UsesIt()
    {
        var argument = (IntKind)42;

        void Act() => ArgumentOutOfRangeException.ThrowIfNotDefined(argument, "custom");

        var exception = Assert.Throws<ArgumentOutOfRangeException>("custom", Act);
        _ = await Assert.That(exception.ParamName).IsEqualTo("custom");
    }

    [Test]
    public void ThrowIfNotDefined_WhenPermissionsDeclaredMember_DoesNotThrow()
    {
        ArgumentOutOfRangeException.ThrowIfNotDefined(Permissions.Read);
        ArgumentOutOfRangeException.ThrowIfNotDefined(Permissions.None);
    }

    [Test]
    public void ThrowIfNotDefined_WhenPermissionsCombination_Throws()
    {
        var argument = Permissions.Read | Permissions.Write;

        void Act() => ArgumentOutOfRangeException.ThrowIfNotDefined(argument);

        _ = Assert.Throws<ArgumentOutOfRangeException>("argument", Act);
    }
}
