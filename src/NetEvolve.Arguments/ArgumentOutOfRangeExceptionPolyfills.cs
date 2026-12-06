#pragma warning disable IDE0130, NE0002 // Namespace does not match folder structure
namespace System;

#pragma warning restore IDE0130, NE0002 // Namespace does not match folder structure

using System.Diagnostics.CodeAnalysis;

/// <summary>Provides polyfill extension methods for <see cref="ArgumentOutOfRangeException"/> to support newer .NET APIs in older framework versions.</summary>
[SuppressMessage("Design", "CA1034:Nested types should not be visible", Justification = "As designed.")]
public static class ArgumentOutOfRangeExceptionPolyfills
{
    extension(ArgumentOutOfRangeException)
    {
#if !NET8_0_OR_GREATER
        /// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
        /// <typeparam name="T">The type of the object to validate.</typeparam>
        /// <param name="value">The argument to validate as non-zero.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is zero.</exception>
        /// <seealso href="https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception.throwifzero?view=net-10.0#system-argumentoutofrangeexception-throwifzero-1(-0-system-string)" />
        public static void ThrowIfZero<T>(
            T value,
            [Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? paramName = null
        )
#if NET7_0_OR_GREATER
            where T : Numerics.INumberBase<T>
        {
            if (T.IsZero(value))
            {
                ThrowZero(paramName);
            }
        }
#else
            where T : struct, IEquatable<T>
        {
            if (value.Equals(default))
            {
                ThrowZero(paramName);
            }
        }
#endif

        /// <summary>Throws an <see cref="ArgumentOutOfRangeException" /> with a message indicating that a value must not be zero.</summary>
        /// <param name="paramName">The name of the parameter with which the value corresponds.</param>
        /// <exception cref="ArgumentOutOfRangeException">Always thrown.</exception>
        /// <remarks>
        ///   <para>
        ///     This is a helper method used internally by <see cref="ThrowIfZero{T}(T, string?)" />
        ///     to throw an exception when a zero value is detected. The method is marked with
        ///     <see cref="DoesNotReturnAttribute" /> to inform the compiler that it unconditionally throws.
        ///   </para>
        /// </remarks>
        [DoesNotReturn]
        private static void ThrowZero(string? paramName) =>
            throw new ArgumentOutOfRangeException(paramName, "Value must not be zero.");
#endif

#if !NET8_0_OR_GREATER
        /// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
        /// <typeparam name="T">The type of the object to validate.</typeparam>
        /// <param name="value">The argument to validate as non-negative.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is negative.</exception>
        /// <seealso href="https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception.throwifnegative?view=net-10.0#system-argumentoutofrangeexception-throwifnegative-1(-0-system-string)" />
        public static void ThrowIfNegative<T>(
            T value,
            [Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? paramName = null
        )
#if NET7_0_OR_GREATER
            where T : Numerics.INumberBase<T>
        {
            if (T.IsNegative(value))
            {
                ThrowNegative(value, paramName);
            }
        }
#else
            where T : struct, IComparable<T>
        {
            if (value.CompareTo(default) < 0)
            {
                ThrowNegative(value, paramName);
            }
        }
#endif

#if !NET7_0_OR_GREATER
        /// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.</summary>
        /// <param name="value">The argument to validate as non-negative.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is negative.</exception>
        /// <seealso href="https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception.throwifnegative?view=net-10.0#system-argumentoutofrangeexception-throwifnegative-1(-0-system-string)" />
        public static void ThrowIfNegative(
            nint value,
            [Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? paramName = null
        )
        {
            if (value < (nint)0)
            {
                ThrowNegative(value, paramName);
            }
        }
#endif

        /// <summary>Throws an <see cref="ArgumentOutOfRangeException" /> with a message indicating that a value must be non-negative.</summary>
        /// <typeparam name="T">The type of the value being validated.</typeparam>
        /// <param name="value">The value that failed validation.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="value" /> corresponds.</param>
        /// <exception cref="ArgumentOutOfRangeException">Always thrown.</exception>
        /// <remarks>
        ///   <para>
        ///     This is a helper method used internally by <see cref="ThrowIfNegative{T}(T, string?)" />
        ///     overloads to throw an exception when a negative value is detected. The method is marked with
        ///     <see cref="DoesNotReturnAttribute" /> to inform the compiler that it unconditionally throws.
        ///   </para>
        /// </remarks>
        [DoesNotReturn]
        private static void ThrowNegative<T>(T value, string? paramName) =>
            throw new ArgumentOutOfRangeException(paramName, value, "Value must be non-negative.");

#endif

#if !NET8_0_OR_GREATER
        /// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
        /// <typeparam name="T">The type of the object to validate.</typeparam>
        /// <param name="value">The argument to validate as non-zero and non-negative.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is negative or zero.</exception>
        /// <seealso href="https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception.throwifnegativeorzero?view=net-10.0#system-argumentoutofrangeexception-throwifnegativeorzero-1(-0-system-string)" />
        public static void ThrowIfNegativeOrZero<T>(
            T value,
            [Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? paramName = null
        )
#if NET7_0_OR_GREATER
            where T : Numerics.INumberBase<T>
        {
            if (T.IsNegative(value) || T.IsZero(value))
            {
                ThrowNegativeOrZero(value, paramName);
            }
        }
#else
            where T : struct, IComparable<T>
        {
            if (value.CompareTo(default) <= 0)
            {
                ThrowNegativeOrZero(value, paramName);
            }
        }
#endif
#endif

#if !NET7_0_OR_GREATER
        /// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.</summary>
        /// <param name="value">The argument to validate as non-zero and non-negative.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is negative or zero.</exception>
        /// <seealso href="https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception.throwifnegativeorzero?view=net-10.0#system-argumentoutofrangeexception-throwifnegativeorzero-1(-0-system-string)" />
        public static void ThrowIfNegativeOrZero(
            nint value,
            [Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? paramName = null
        )
        {
            if (value <= (nint)0)
            {
                ThrowNegativeOrZero(value, paramName);
            }
        }
#endif

        /// <summary>Throws an <see cref="ArgumentOutOfRangeException" /> with a message indicating that a value must be non-negative and non-zero.</summary>
        /// <typeparam name="T">The type of the value being validated.</typeparam>
        /// <param name="value">The value that failed validation.</param>
        /// <param name="name">The name of the parameter with which <paramref name="value" /> corresponds.</param>
        /// <exception cref="ArgumentOutOfRangeException">Always thrown.</exception>
        /// <remarks>
        ///   <para>
        ///     This is a helper method used internally by the <see cref="ThrowNegativeOrZero{T}(T, string?)"/>
        ///     overloads to throw an exception when a negative or zero value is detected. The method is marked with
        ///     <see cref="DoesNotReturnAttribute" /> to inform the compiler that it unconditionally throws.
        ///   </para>
        ///   <para>
        ///     The exception message includes the parameter name and the actual value that failed validation
        ///     to provide detailed diagnostic information.
        ///   </para>
        /// </remarks>
        [DoesNotReturn]
        private static void ThrowNegativeOrZero<T>(T value, string? name) =>
            throw new ArgumentOutOfRangeException(
                name,
                value,
                $"{name} ('{value}') must be a non-negative and non-zero value."
            );

#if !NET8_0_OR_GREATER
        /// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is equal to <paramref name="other"/>.</summary>
        /// <typeparam name="T">The type of the objects to validate.</typeparam>
        /// <param name="value">The argument to validate as not equal to <paramref name="other"/>.</param>
        /// <param name="other">The value to compare with <paramref name="value"/>.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is equal to <paramref name="other"/>.</exception>
        /// <seealso href="https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception.throwifequal?view=net-10.0#system-argumentoutofrangeexception-throwifequal-1(-0-0-system-string)" />
        public static void ThrowIfEqual<T>(
            T value,
            T other,
            [Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? paramName = null
        )
            where T : IEquatable<T>?
        {
            if (EqualityComparer<T>.Default.Equals(value, other))
            {
                throw new ArgumentOutOfRangeException(paramName, value, $"Value must not be equal to {other}.");
            }
        }
#endif

#if !NET8_0_OR_GREATER
        /// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is not equal to <paramref name="other"/>.</summary>
        /// <typeparam name="T">The type of the objects to validate.</typeparam>
        /// <param name="value">The argument to validate as equal to <paramref name="other"/>.</param>
        /// <param name="other">The value to compare with <paramref name="value"/>.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is not equal to <paramref name="other"/>.</exception>
        /// <seealso href="https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception.throwifnotequal?view=net-10.0#system-argumentoutofrangeexception-throwifnotequal-1(-0-0-system-string)" />
        public static void ThrowIfNotEqual<T>(
            T value,
            T other,
            [Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? paramName = null
        )
            where T : IEquatable<T>?
        {
            if (!EqualityComparer<T>.Default.Equals(value, other))
            {
                throw new ArgumentOutOfRangeException(paramName, value, $"Value must be equal to {other}.");
            }
        }
#endif

#if !NET8_0_OR_GREATER
        /// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is greater than <paramref name="other"/>.</summary>
        /// <typeparam name="T">The type of the objects to compare.</typeparam>
        /// <param name="value">The argument to validate as less than or equal to <paramref name="other"/>.</param>
        /// <param name="other">The value to compare with <paramref name="value"/>.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is greater than <paramref name="other"/>.</exception>
        /// <seealso href="https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception.throwifgreaterthan?view=net-10.0#system-argumentoutofrangeexception-throwifgreaterthan-1(-0-0-system-string)" />
        public static void ThrowIfGreaterThan<T>(
            T value,
            T other,
            [Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? paramName = null
        )
            where T : IComparable<T>
        {
            if (value.CompareTo(other) > 0)
            {
                throw new ArgumentOutOfRangeException(
                    paramName,
                    value,
                    $"Value must be less than or equal to {other}."
                );
            }
        }
#endif

#if !NET8_0_OR_GREATER
        /// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is greater than or equal to <paramref name="other"/>.</summary>
        /// <typeparam name="T">The type of the objects to compare.</typeparam>
        /// <param name="value">The argument to validate as less than <paramref name="other"/>.</param>
        /// <param name="other">The value to compare with <paramref name="value"/>.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is greater than or equal to <paramref name="other"/>.</exception>
        /// <seealso href="https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception.throwifgreaterthanorequal?view=net-10.0#system-argumentoutofrangeexception-throwifgreaterthanorequal-1(-0-0-system-string)" />
        public static void ThrowIfGreaterThanOrEqual<T>(
            T value,
            T other,
            [Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? paramName = null
        )
            where T : IComparable<T>
        {
            if (value.CompareTo(other) >= 0)
            {
                throw new ArgumentOutOfRangeException(paramName, value, $"Value must be less than {other}.");
            }
        }
#endif

#if !NET8_0_OR_GREATER
        /// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is less than <paramref name="other"/>.</summary>
        /// <typeparam name="T">The type of the objects to compare.</typeparam>
        /// <param name="value">The argument to validate as greater than or equal to <paramref name="other"/>.</param>
        /// <param name="other">The value to compare with <paramref name="value"/>.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is less than <paramref name="other"/>.</exception>
        /// <seealso href="https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception.throwiflessthan?view=net-10.0#system-argumentoutofrangeexception-throwiflessthan-1(-0-0-system-string)" />
        public static void ThrowIfLessThan<T>(
            T value,
            T other,
            [Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? paramName = null
        )
            where T : IComparable<T>
        {
            if (value.CompareTo(other) < 0)
            {
                throw new ArgumentOutOfRangeException(
                    paramName,
                    value,
                    $"Value must be greater than or equal to {other}."
                );
            }
        }
#endif

#if !NET8_0_OR_GREATER
        /// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is less than or equal to <paramref name="other"/>.</summary>
        /// <typeparam name="T">The type of the objects to compare.</typeparam>
        /// <param name="value">The argument to validate as greater than <paramref name="other"/>.</param>
        /// <param name="other">The value to compare with <paramref name="value"/>.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is less than or equal to <paramref name="other"/>.</exception>
        /// <seealso href="https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception.throwiflessthanorequal?view=net-10.0#system-argumentoutofrangeexception-throwiflessthanorequal-1(-0-0-system-string)" />
        public static void ThrowIfLessThanOrEqual<T>(
            T value,
            T other,
            [Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? paramName = null
        )
            where T : IComparable<T>
        {
            if (value.CompareTo(other) <= 0)
            {
                throw new ArgumentOutOfRangeException(paramName, value, $"Value must be greater than {other}.");
            }
        }
#endif

        /// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is outside the specified range [<paramref name="min"/>, <paramref name="max"/>].</summary>
        /// <typeparam name="T">The type of the objects to compare.</typeparam>
        /// <param name="value">The argument to validate as within the range.</param>
        /// <param name="min">The minimum allowed value (inclusive).</param>
        /// <param name="max">The maximum allowed value (inclusive).</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is outside the range [<paramref name="min"/>, <paramref name="max"/>].</exception>
        public static void ThrowIfOutOfRange<T>(
            T value,
            T min,
            T max,
            [Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? paramName = null
        )
            where T : IComparable<T>
        {
            if (value.CompareTo(min) < 0 || value.CompareTo(max) > 0)
            {
                throw new ArgumentOutOfRangeException(
                    paramName,
                    value,
                    $"Value must be between {min} and {max} (inclusive)."
                );
            }
        }

        /// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is not a defined member of <typeparamref name="TEnum"/>.</summary>
        /// <typeparam name="TEnum">The enum type to validate against.</typeparam>
        /// <param name="value">The enum argument to validate as a defined member.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is not a defined member of <typeparamref name="TEnum"/>.</exception>
        /// <remarks>
        /// <para>
        /// <b>[Flags] enums:</b> this guard is intended for non-flags enums. For a <see cref="FlagsAttribute"/> enum, combinations
        /// of flags that are not declared explicitly as a member are reported as undefined.
        /// </para>
        /// <para>
        /// <b>Versioning:</b> use this guard only for enums owned by the calling code. If the enum comes from another assembly,
        /// a newer version may add members that pass this check although the calling code does not handle them;
        /// prefer explicit checks (for example a <see langword="switch"/> with a default branch) in that case.
        /// </para>
        /// </remarks>
        public static void ThrowIfNotDefined<TEnum>(
            TEnum value,
            [Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? paramName = null
        )
            where TEnum : struct, Enum
        {
#if NET6_0_OR_GREATER
            var isDefined = Enum.IsDefined(value);
#else
            var isDefined = EnumDefinedValues<TEnum>.Values.Contains(value);
#endif
            if (!isDefined)
            {
                throw new ArgumentOutOfRangeException(
                    paramName,
                    value,
                    $"Value '{value}' is not defined in enum {typeof(TEnum).Name}."
                );
            }
        }

#if NET8_0_OR_GREATER
        /// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is in the past relative to the current date.</summary>
        /// <param name="value">The <see cref="DateOnly"/> argument to validate as not in the past.</param>
        /// <param name="timeProvider">The time provider to use for getting the current date. If <see langword="null"/>, <see cref="TimeProvider.System"/> is used.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is in the past.</exception>
        public static void ThrowIfInPast(
            DateOnly value,
            TimeProvider? timeProvider = null,
            [Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? paramName = null
        )
        {
            var today = DateOnly.FromDateTime((timeProvider ?? TimeProvider.System).GetUtcNow().UtcDateTime);
            if (value < today)
            {
                throw new ArgumentOutOfRangeException(
                    paramName,
                    value,
                    $"Value must not be in the past. Current date: {today}."
                );
            }
        }

        /// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is in the past relative to the current time.</summary>
        /// <param name="value">The <see cref="DateTime"/> argument to validate as not in the past.</param>
        /// <param name="timeProvider">The time provider to use for getting the current time. If <see langword="null"/>, <see cref="TimeProvider.System"/> is used.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is in the past.</exception>
        public static void ThrowIfInPast(
            DateTime value,
            TimeProvider? timeProvider = null,
            [Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? paramName = null
        )
        {
            var now = (timeProvider ?? TimeProvider.System).GetUtcNow().UtcDateTime;
            if (value < now)
            {
                throw new ArgumentOutOfRangeException(
                    paramName,
                    value,
                    $"Value must not be in the past. Current time: {now}."
                );
            }
        }

        /// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is in the past relative to the current time.</summary>
        /// <param name="value">The <see cref="DateTimeOffset"/> argument to validate as not in the past.</param>
        /// <param name="timeProvider">The time provider to use for getting the current time. If <see langword="null"/>, <see cref="TimeProvider.System"/> is used.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is in the past.</exception>
        public static void ThrowIfInPast(
            DateTimeOffset value,
            TimeProvider? timeProvider = null,
            [Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? paramName = null
        )
        {
            var now = (timeProvider ?? TimeProvider.System).GetUtcNow();
            if (value < now)
            {
                throw new ArgumentOutOfRangeException(
                    paramName,
                    value,
                    $"Value must not be in the past. Current time: {now}."
                );
            }
        }

        /// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is in the future relative to the current time.</summary>
        /// <param name="value">The <see cref="DateTime"/> argument to validate as not in the future.</param>
        /// <param name="timeProvider">The time provider to use for getting the current time. If <see langword="null"/>, <see cref="TimeProvider.System"/> is used.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is in the future.</exception>
        public static void ThrowIfInFuture(
            DateTime value,
            TimeProvider? timeProvider = null,
            [Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? paramName = null
        )
        {
            var now = (timeProvider ?? TimeProvider.System).GetUtcNow().UtcDateTime;
            if (value > now)
            {
                throw new ArgumentOutOfRangeException(
                    paramName,
                    value,
                    $"Value must not be in the future. Current time: {now}."
                );
            }
        }

        /// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is in the future relative to the current time.</summary>
        /// <param name="value">The <see cref="DateTimeOffset"/> argument to validate as not in the future.</param>
        /// <param name="timeProvider">The time provider to use for getting the current time. If <see langword="null"/>, <see cref="TimeProvider.System"/> is used.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is in the future.</exception>
        public static void ThrowIfInFuture(
            DateTimeOffset value,
            TimeProvider? timeProvider = null,
            [Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? paramName = null
        )
        {
            var now = (timeProvider ?? TimeProvider.System).GetUtcNow();
            if (value > now)
            {
                throw new ArgumentOutOfRangeException(
                    paramName,
                    value,
                    $"Value must not be in the future. Current time: {now}."
                );
            }
        }

        /// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is in the future relative to the current date.</summary>
        /// <param name="value">The <see cref="DateOnly"/> argument to validate as not in the future.</param>
        /// <param name="timeProvider">The time provider to use for getting the current date. If <see langword="null"/>, <see cref="TimeProvider.System"/> is used.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is in the future.</exception>
        public static void ThrowIfInFuture(
            DateOnly value,
            TimeProvider? timeProvider = null,
            [Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? paramName = null
        )
        {
            var today = DateOnly.FromDateTime((timeProvider ?? TimeProvider.System).GetUtcNow().UtcDateTime);
            if (value > today)
            {
                throw new ArgumentOutOfRangeException(
                    paramName,
                    value,
                    $"Value must not be in the future. Current date: {today}."
                );
            }
        }
#endif
    }

#if !NET6_0_OR_GREATER
    private static class EnumDefinedValues<TEnum>
        where TEnum : struct, Enum
    {
        internal static readonly System.Collections.Generic.HashSet<TEnum> Values = new(
            (TEnum[])Enum.GetValues(typeof(TEnum))
        );
    }
#endif
}
