#pragma warning disable IDE0130, NE0002 // Namespace does not match folder structure
namespace System;

#pragma warning restore IDE0130, NE0002 // Namespace does not match folder structure

using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

/// <summary>Provides polyfill extension methods for <see cref="ArgumentException"/> to support newer .NET APIs in older framework versions.</summary>
[SuppressMessage("Design", "CA1034:Nested types should not be visible", Justification = "As designed.")]
public static class ArgumentExceptionPolyfills
{
    extension(ArgumentException)
    {
#if !NET8_0_OR_GREATER
        /// <summary>Throws an exception if <paramref name="argument"/> is <see langword="null"/> or empty.</summary>
        /// <param name="argument">The string argument to validate as non-<see langword="null"/> and non-empty.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="argument"/> is empty.</exception>
        /// <seealso href="https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception.throwifnullorempty?view=net-10.0#system-argumentexception-throwifnullorempty(system-string-system-string)" />
        public static void ThrowIfNullOrEmpty(
            [NotNull] string? argument,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (argument.Length == 0)
            {
                throw new ArgumentException("The value cannot be an empty string.", paramName);
            }
        }
#endif

        /// <summary>Throws an exception if <paramref name="argument"/> is <see langword="null"/> or empty.</summary>
        /// <typeparam name="T">The type of objects to enumerate.</typeparam>
        /// <param name="argument">The enumerable argument to validate as non-<see langword="null"/> and non-empty.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="argument"/> is empty.</exception>
        [OverloadResolutionPriority(0)]
        public static void ThrowIfNullOrEmpty<T>(
            [NotNull] IEnumerable<T>? argument,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (argument.TryGetNonEnumeratedCount(out var count) && count == 0)
            {
                throw new ArgumentException("The collection cannot be empty.", paramName);
            }
        }

        /// <summary>Throws an exception if <paramref name="argument"/> is <see langword="null"/> or empty.</summary>
        /// <typeparam name="T">The type of objects in the collection.</typeparam>
        /// <param name="argument">The collection argument to validate as non-<see langword="null"/> and non-empty.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="argument"/> is empty.</exception>
        [OverloadResolutionPriority(2)]
        public static void ThrowIfNullOrEmpty<T>(
            [NotNull] ICollection<T>? argument,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (argument.Count == 0)
            {
                throw new ArgumentException("The collection cannot be empty.", paramName);
            }
        }

        /// <summary>Throws an exception if <paramref name="argument"/> is <see langword="null"/> or empty.</summary>
        /// <typeparam name="T">The type of objects in the collection.</typeparam>
        /// <param name="argument">The collection argument to validate as non-<see langword="null"/> and non-empty.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="argument"/> is empty.</exception>
        [OverloadResolutionPriority(1)]
        public static void ThrowIfNullOrEmpty<T>(
            [NotNull] IReadOnlyCollection<T>? argument,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (argument.Count == 0)
            {
                throw new ArgumentException("The collection cannot be empty.", paramName);
            }
        }

        /// <summary>Throws an exception if <paramref name="argument"/> is <see langword="null"/> or empty.</summary>
        /// <typeparam name="T">The type of objects in the array.</typeparam>
        /// <param name="argument">The array argument to validate as non-<see langword="null"/> and non-empty.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="argument"/> is empty.</exception>
        [OverloadResolutionPriority(3)]
        public static void ThrowIfNullOrEmpty<T>(
            [NotNull] T[]? argument,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (argument.Length == 0)
            {
                throw new ArgumentException("The array cannot be empty.", paramName);
            }
        }

        /// <summary>Throws an exception if <paramref name="argument"/> is <see langword="null"/> or empty.</summary>
        /// <param name="argument">The enumerable argument to validate as non-<see langword="null"/> and non-empty.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="argument"/> is empty.</exception>
        /// <remarks>Like the <see cref="IEnumerable{T}"/> overload, emptiness is only checked when the count is available without enumeration, i.e. when <paramref name="argument"/> implements <see cref="ICollection"/>.</remarks>
        [OverloadResolutionPriority(-1)]
        public static void ThrowIfNullOrEmpty(
            [NotNull] IEnumerable? argument,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (argument is ICollection { Count: 0 })
            {
                throw new ArgumentException("The collection cannot be empty.", paramName);
            }
        }

#if NET6_0_OR_GREATER
        /// <summary>Throws an exception if <paramref name="argument"/> is empty.</summary>
        /// <typeparam name="T">The type of the items in the span.</typeparam>
        /// <param name="argument">The span argument to validate as non-empty.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentException"><paramref name="argument"/> is empty.</exception>
        /// <remarks>Spans cannot be <see langword="null"/>, hence the name differs from the <c>ThrowIfNullOrEmpty</c> family. Arrays bind to the span overloads with C# 14 or later. A <see cref="string"/> binds to the <see cref="ReadOnlySpan{T}"/> of <see cref="char"/> overload.</remarks>
        public static void ThrowIfEmpty<T>(
            ReadOnlySpan<T> argument,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument.IsEmpty)
            {
                throw new ArgumentException("The span cannot be empty.", paramName);
            }
        }

        /// <summary>Throws an exception if <paramref name="argument"/> is empty.</summary>
        /// <param name="argument">The character span, or <see cref="string"/> (implicitly converted), to validate as non-empty.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentException"><paramref name="argument"/> is empty.</exception>
        /// <remarks>Makes <c>ThrowIfEmpty(string)</c> bind, as <c>T</c> cannot be inferred from a <see cref="string"/>. A <see langword="null"/> string is treated as empty; use <c>ThrowIfNullOrEmpty</c> to throw <see cref="ArgumentNullException"/>.</remarks>
        public static void ThrowIfEmpty(
            ReadOnlySpan<char> argument,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument.IsEmpty)
            {
                throw new ArgumentException("The span cannot be empty.", paramName);
            }
        }

        /// <summary>Throws an exception if <paramref name="argument"/> is empty.</summary>
        /// <typeparam name="T">The type of the items in the span.</typeparam>
        /// <param name="argument">The span argument to validate as non-empty.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentException"><paramref name="argument"/> is empty.</exception>
        public static void ThrowIfEmpty<T>(
            Span<T> argument,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument.IsEmpty)
            {
                throw new ArgumentException("The span cannot be empty.", paramName);
            }
        }
#endif

#if !NET8_0_OR_GREATER
        /// <summary>Throws an exception if <paramref name="argument"/> is <see langword="null"/>, empty, or consists only of white-space characters.</summary>
        /// <param name="argument">The string argument to validate.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="argument"/> is empty or consists only of white-space characters.</exception>
        /// <seealso href="https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception.throwifnullorwhitespace?view=net-10.0#system-argumentexception-throwifnullorwhitespace(system-string-system-string)" />
        public static void ThrowIfNullOrWhiteSpace(
            [NotNull] string? argument,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (string.IsNullOrWhiteSpace(argument))
            {
                throw new ArgumentException(
                    "The value cannot be an empty string or composed entirely of whitespace.",
                    paramName
                );
            }
        }
#endif

        /// <summary>Throws an exception if <paramref name="argument"/> exceeds the specified maximum length.</summary>
        /// <param name="argument">The string argument to validate.</param>
        /// <param name="maxLength">The maximum allowed length.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="argument"/> length exceeds <paramref name="maxLength"/>.</exception>
        public static void ThrowIfLengthGreaterThan(
            [NotNull] string? argument,
            int maxLength,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (argument.Length > maxLength)
            {
                throw new ArgumentException(
                    $"The string length {argument.Length} exceeds the maximum allowed length {maxLength}.",
                    paramName
                );
            }
        }

        /// <summary>Throws an exception if <paramref name="argument"/> is less than the specified minimum length.</summary>
        /// <param name="argument">The string argument to validate.</param>
        /// <param name="minLength">The minimum required length.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="argument"/> length is less than <paramref name="minLength"/>.</exception>
        public static void ThrowIfLengthLessThan(
            [NotNull] string? argument,
            int minLength,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (argument.Length < minLength)
            {
                throw new ArgumentException(
                    $"The string length {argument.Length} is less than the minimum required length {minLength}.",
                    paramName
                );
            }
        }

        /// <summary>Throws an exception if <paramref name="argument"/> length is outside the specified range [<paramref name="minLength"/>, <paramref name="maxLength"/>].</summary>
        /// <param name="argument">The string argument to validate.</param>
        /// <param name="minLength">The minimum required length (inclusive).</param>
        /// <param name="maxLength">The maximum allowed length (inclusive).</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="argument"/> length is outside the specified range.</exception>
        public static void ThrowIfLengthOutOfRange(
            [NotNull] string? argument,
            int minLength,
            int maxLength,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (argument.Length < minLength || argument.Length > maxLength)
            {
                throw new ArgumentException(
                    $"The string length {argument.Length} is outside the allowed range [{minLength}, {maxLength}].",
                    paramName
                );
            }
        }

        /// <summary>Throws an exception if <paramref name="argument"/> contains any white-space characters.</summary>
        /// <param name="argument">The string argument to validate.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="argument"/> contains white-space characters.</exception>
        public static void ThrowIfContainsWhiteSpace(
            [NotNull] string? argument,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (argument.Any(c => char.IsWhiteSpace(c)))
            {
                throw new ArgumentException("The string cannot contain white-space characters.", paramName);
            }
        }

        /// <summary>Throws an exception if the count of <paramref name="argument"/> exceeds the specified maximum.</summary>
        /// <typeparam name="T">The type of objects to enumerate.</typeparam>
        /// <param name="argument">The enumerable argument to validate.</param>
        /// <param name="maxCount">The maximum allowed count.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">The count of <paramref name="argument"/> exceeds <paramref name="maxCount"/>.</exception>
        [OverloadResolutionPriority(0)]
        public static void ThrowIfCountGreaterThan<T>(
            [NotNull] IEnumerable<T>? argument,
            int maxCount,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (argument.TryGetNonEnumeratedCount(out var count))
            {
                if (count > maxCount)
                {
                    throw new ArgumentException(
                        $"The collection count {count} exceeds the maximum allowed count {maxCount}.",
                        paramName
                    );
                }
            }
            else
            {
                var actualCount = 0;
                foreach (var _ in argument)
                {
                    actualCount++;
                    if (actualCount > maxCount)
                    {
                        throw new ArgumentException(
                            $"The collection count {actualCount} exceeds the maximum allowed count {maxCount}.",
                            paramName
                        );
                    }
                }
            }
        }

        /// <summary>Throws an exception if the count of <paramref name="argument"/> exceeds the specified maximum.</summary>
        /// <typeparam name="T">The type of objects in the collection.</typeparam>
        /// <param name="argument">The collection argument to validate.</param>
        /// <param name="maxCount">The maximum allowed count.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">The count of <paramref name="argument"/> exceeds <paramref name="maxCount"/>.</exception>
        [OverloadResolutionPriority(2)]
        public static void ThrowIfCountGreaterThan<T>(
            [NotNull] ICollection<T>? argument,
            int maxCount,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (argument.Count > maxCount)
            {
                throw new ArgumentException(
                    $"The collection count {argument.Count} exceeds the maximum allowed count {maxCount}.",
                    paramName
                );
            }
        }

        /// <summary>Throws an exception if the count of <paramref name="argument"/> exceeds the specified maximum.</summary>
        /// <typeparam name="T">The type of objects in the collection.</typeparam>
        /// <param name="argument">The collection argument to validate.</param>
        /// <param name="maxCount">The maximum allowed count.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">The count of <paramref name="argument"/> exceeds <paramref name="maxCount"/>.</exception>
        [OverloadResolutionPriority(1)]
        public static void ThrowIfCountGreaterThan<T>(
            [NotNull] IReadOnlyCollection<T>? argument,
            int maxCount,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (argument.Count > maxCount)
            {
                throw new ArgumentException(
                    $"The collection count {argument.Count} exceeds the maximum allowed count {maxCount}.",
                    paramName
                );
            }
        }

        /// <summary>Throws an exception if the length of <paramref name="argument"/> exceeds the specified maximum.</summary>
        /// <typeparam name="T">The type of objects in the array.</typeparam>
        /// <param name="argument">The array argument to validate.</param>
        /// <param name="maxCount">The maximum allowed length.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">The length of <paramref name="argument"/> exceeds <paramref name="maxCount"/>.</exception>
        [OverloadResolutionPriority(3)]
        public static void ThrowIfCountGreaterThan<T>(
            [NotNull] T[]? argument,
            int maxCount,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (argument.Length > maxCount)
            {
                throw new ArgumentException(
                    $"The array length {argument.Length} exceeds the maximum allowed count {maxCount}.",
                    paramName
                );
            }
        }

        /// <summary>Throws an exception if the count of <paramref name="argument"/> exceeds the specified maximum.</summary>
        /// <param name="argument">The enumerable argument to validate.</param>
        /// <param name="maxCount">The maximum allowed count.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">The count of <paramref name="argument"/> exceeds <paramref name="maxCount"/>.</exception>
        [OverloadResolutionPriority(-1)]
        public static void ThrowIfCountGreaterThan(
            [NotNull] IEnumerable? argument,
            int maxCount,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            int count;
            if (argument is ICollection collection)
            {
                count = collection.Count;
            }
            else
            {
                count = 0;
                foreach (var _ in argument)
                {
                    count++;
                    if (count > maxCount)
                    {
                        break;
                    }
                }
            }

            if (count > maxCount)
            {
                throw new ArgumentException(
                    $"The collection count {count} exceeds the maximum allowed count {maxCount}.",
                    paramName
                );
            }
        }

        /// <summary>Throws an exception if the count of <paramref name="argument"/> is less than the specified minimum.</summary>
        /// <typeparam name="T">The type of objects to enumerate.</typeparam>
        /// <param name="argument">The enumerable argument to validate.</param>
        /// <param name="minCount">The minimum required count.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">The count of <paramref name="argument"/> is less than <paramref name="minCount"/>.</exception>
        [OverloadResolutionPriority(0)]
        public static void ThrowIfCountLessThan<T>(
            [NotNull] IEnumerable<T>? argument,
            int minCount,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (argument.TryGetNonEnumeratedCount(out var count))
            {
                if (count < minCount)
                {
                    throw new ArgumentException(
                        $"The collection count {count} is less than the minimum required count {minCount}.",
                        paramName
                    );
                }
            }
            else
            {
                var actualCount = 0;
                foreach (var _ in argument)
                {
                    actualCount++;
                }

                if (actualCount < minCount)
                {
                    throw new ArgumentException(
                        $"The collection count {actualCount} is less than the minimum required count {minCount}.",
                        paramName
                    );
                }
            }
        }

        /// <summary>Throws an exception if the count of <paramref name="argument"/> is less than the specified minimum.</summary>
        /// <typeparam name="T">The type of objects in the collection.</typeparam>
        /// <param name="argument">The collection argument to validate.</param>
        /// <param name="minCount">The minimum required count.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">The count of <paramref name="argument"/> is less than <paramref name="minCount"/>.</exception>
        [OverloadResolutionPriority(2)]
        public static void ThrowIfCountLessThan<T>(
            [NotNull] ICollection<T>? argument,
            int minCount,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (argument.Count < minCount)
            {
                throw new ArgumentException(
                    $"The collection count {argument.Count} is less than the minimum required count {minCount}.",
                    paramName
                );
            }
        }

        /// <summary>Throws an exception if the count of <paramref name="argument"/> is less than the specified minimum.</summary>
        /// <typeparam name="T">The type of objects in the collection.</typeparam>
        /// <param name="argument">The collection argument to validate.</param>
        /// <param name="minCount">The minimum required count.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">The count of <paramref name="argument"/> is less than <paramref name="minCount"/>.</exception>
        [OverloadResolutionPriority(1)]
        public static void ThrowIfCountLessThan<T>(
            [NotNull] IReadOnlyCollection<T>? argument,
            int minCount,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (argument.Count < minCount)
            {
                throw new ArgumentException(
                    $"The collection count {argument.Count} is less than the minimum required count {minCount}.",
                    paramName
                );
            }
        }

        /// <summary>Throws an exception if the length of <paramref name="argument"/> is less than the specified minimum.</summary>
        /// <typeparam name="T">The type of objects in the array.</typeparam>
        /// <param name="argument">The array argument to validate.</param>
        /// <param name="minCount">The minimum required length.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">The length of <paramref name="argument"/> is less than <paramref name="minCount"/>.</exception>
        [OverloadResolutionPriority(3)]
        public static void ThrowIfCountLessThan<T>(
            [NotNull] T[]? argument,
            int minCount,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (argument.Length < minCount)
            {
                throw new ArgumentException(
                    $"The array length {argument.Length} is less than the minimum required count {minCount}.",
                    paramName
                );
            }
        }

        /// <summary>Throws an exception if the count of <paramref name="argument"/> is less than the specified minimum.</summary>
        /// <param name="argument">The enumerable argument to validate.</param>
        /// <param name="minCount">The minimum required count.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">The count of <paramref name="argument"/> is less than <paramref name="minCount"/>.</exception>
        [OverloadResolutionPriority(-1)]
        public static void ThrowIfCountLessThan(
            [NotNull] IEnumerable? argument,
            int minCount,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            int count;
            if (argument is ICollection collection)
            {
                count = collection.Count;
            }
            else
            {
                count = 0;
                foreach (var _ in argument)
                {
                    count++;
                }
            }

            if (count < minCount)
            {
                throw new ArgumentException(
                    $"The collection count {count} is less than the minimum required count {minCount}.",
                    paramName
                );
            }
        }

        /// <summary>Throws an exception if the count of <paramref name="argument"/> is outside the specified range [<paramref name="minCount"/>, <paramref name="maxCount"/>].</summary>
        /// <typeparam name="T">The type of objects to enumerate.</typeparam>
        /// <param name="argument">The enumerable argument to validate.</param>
        /// <param name="minCount">The minimum required count (inclusive).</param>
        /// <param name="maxCount">The maximum allowed count (inclusive).</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">The count of <paramref name="argument"/> is outside the specified range.</exception>
        [OverloadResolutionPriority(0)]
        public static void ThrowIfCountOutOfRange<T>(
            [NotNull] IEnumerable<T>? argument,
            int minCount,
            int maxCount,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (argument.TryGetNonEnumeratedCount(out var count))
            {
                if (count < minCount || count > maxCount)
                {
                    throw new ArgumentException(
                        $"The collection count {count} is outside the allowed range [{minCount}, {maxCount}].",
                        paramName
                    );
                }
            }
            else
            {
                var actualCount = 0;
                foreach (var _ in argument)
                {
                    actualCount++;
                }

                if (actualCount < minCount || actualCount > maxCount)
                {
                    throw new ArgumentException(
                        $"The collection count {actualCount} is outside the allowed range [{minCount}, {maxCount}].",
                        paramName
                    );
                }
            }
        }

        /// <summary>Throws an exception if the count of <paramref name="argument"/> is outside the specified range [<paramref name="minCount"/>, <paramref name="maxCount"/>].</summary>
        /// <typeparam name="T">The type of objects in the collection.</typeparam>
        /// <param name="argument">The collection argument to validate.</param>
        /// <param name="minCount">The minimum required count (inclusive).</param>
        /// <param name="maxCount">The maximum allowed count (inclusive).</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">The count of <paramref name="argument"/> is outside the specified range.</exception>
        [OverloadResolutionPriority(2)]
        public static void ThrowIfCountOutOfRange<T>(
            [NotNull] ICollection<T>? argument,
            int minCount,
            int maxCount,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (argument.Count < minCount || argument.Count > maxCount)
            {
                throw new ArgumentException(
                    $"The collection count {argument.Count} is outside the allowed range [{minCount}, {maxCount}].",
                    paramName
                );
            }
        }

        /// <summary>Throws an exception if the count of <paramref name="argument"/> is outside the specified range [<paramref name="minCount"/>, <paramref name="maxCount"/>].</summary>
        /// <typeparam name="T">The type of objects in the collection.</typeparam>
        /// <param name="argument">The collection argument to validate.</param>
        /// <param name="minCount">The minimum required count (inclusive).</param>
        /// <param name="maxCount">The maximum allowed count (inclusive).</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">The count of <paramref name="argument"/> is outside the specified range.</exception>
        [OverloadResolutionPriority(1)]
        public static void ThrowIfCountOutOfRange<T>(
            [NotNull] IReadOnlyCollection<T>? argument,
            int minCount,
            int maxCount,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (argument.Count < minCount || argument.Count > maxCount)
            {
                throw new ArgumentException(
                    $"The collection count {argument.Count} is outside the allowed range [{minCount}, {maxCount}].",
                    paramName
                );
            }
        }

        /// <summary>Throws an exception if the length of <paramref name="argument"/> is outside the specified range [<paramref name="minCount"/>, <paramref name="maxCount"/>].</summary>
        /// <typeparam name="T">The type of objects in the array.</typeparam>
        /// <param name="argument">The array argument to validate.</param>
        /// <param name="minCount">The minimum required length (inclusive).</param>
        /// <param name="maxCount">The maximum allowed length (inclusive).</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">The length of <paramref name="argument"/> is outside the specified range.</exception>
        [OverloadResolutionPriority(3)]
        public static void ThrowIfCountOutOfRange<T>(
            [NotNull] T[]? argument,
            int minCount,
            int maxCount,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (argument.Length < minCount || argument.Length > maxCount)
            {
                throw new ArgumentException(
                    $"The array length {argument.Length} is outside the allowed range [{minCount}, {maxCount}].",
                    paramName
                );
            }
        }

        /// <summary>Throws an exception if the count of <paramref name="argument"/> is outside the specified range [<paramref name="minCount"/>, <paramref name="maxCount"/>].</summary>
        /// <param name="argument">The enumerable argument to validate.</param>
        /// <param name="minCount">The minimum required count (inclusive).</param>
        /// <param name="maxCount">The maximum allowed count (inclusive).</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">The count of <paramref name="argument"/> is outside the specified range.</exception>
        [OverloadResolutionPriority(-1)]
        public static void ThrowIfCountOutOfRange(
            [NotNull] IEnumerable? argument,
            int minCount,
            int maxCount,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            int count;
            if (argument is ICollection collection)
            {
                count = collection.Count;
            }
            else
            {
                count = 0;
                foreach (var _ in argument)
                {
                    count++;
                }
            }

            if (count < minCount || count > maxCount)
            {
                throw new ArgumentException(
                    $"The collection count {count} is outside the allowed range [{minCount}, {maxCount}].",
                    paramName
                );
            }
        }

        /// <summary>Throws an exception if <paramref name="argument"/> contains duplicate elements.</summary>
        /// <typeparam name="T">The type of objects to enumerate.</typeparam>
        /// <param name="argument">The enumerable argument to validate.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="argument"/> contains duplicate elements.</exception>
        public static void ThrowIfContainsDuplicates<T>(
            [NotNull] IEnumerable<T>? argument,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            var set = new HashSet<T>();
            if (!argument.All(item => set.Add(item)))
            {
                throw new ArgumentException("The collection cannot contain duplicate elements.", paramName);
            }
        }

        /// <summary>Throws an exception if <paramref name="argument"/> contains duplicate elements using the specified equality comparer.</summary>
        /// <typeparam name="T">The type of objects to enumerate.</typeparam>
        /// <param name="argument">The enumerable argument to validate.</param>
        /// <param name="comparer">The equality comparer to use for comparing elements.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="argument"/> contains duplicate elements.</exception>
        public static void ThrowIfContainsDuplicates<T>(
            [NotNull] IEnumerable<T>? argument,
            IEqualityComparer<T>? comparer,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            var set = new HashSet<T>(comparer);

            if (!argument.All(item => set.Add(item)))
            {
                throw new ArgumentException("The collection cannot contain duplicate elements.", paramName);
            }
        }

        /// <summary>Throws an exception if <paramref name="argument"/> is equal to its default value.</summary>
        /// <typeparam name="T">The type of the value to validate.</typeparam>
        /// <param name="argument">The argument to validate as non-default.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentException"><paramref name="argument"/> is equal to its default value.</exception>
        public static void ThrowIfDefault<T>(
            T argument,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
            where T : struct, IEquatable<T>
        {
            if (argument.Equals(default))
            {
                throw new ArgumentException("The value cannot be the default value.", paramName);
            }
        }

        /// <summary>Throws an exception if <paramref name="argument"/> is equal to <see cref="Guid.Empty"/>.</summary>
        /// <param name="argument">The GUID argument to validate as non-empty.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentException"><paramref name="argument"/> is equal to <see cref="Guid.Empty"/>.</exception>
        public static void ThrowIfEmptyGuid(
            Guid argument,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument == Guid.Empty)
            {
                throw new ArgumentException("The GUID cannot be empty.", paramName);
            }
        }

        /// <summary>Throws an exception if <paramref name="argument"/> is <see langword="null"/> or equal to <see cref="Guid.Empty"/>.</summary>
        /// <param name="argument">The nullable GUID argument to validate as non-<see langword="null"/> and non-empty.</param>
        /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
        /// <exception cref="ArgumentNullException"><paramref name="argument"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="argument"/> is equal to <see cref="Guid.Empty"/>.</exception>
        /// <remarks>
        /// The overload ranks below the other <c>ThrowIfNullOrEmpty</c> overloads, so a <see langword="null"/> literal keeps binding to the <see cref="string"/> overload.
        /// For a non-nullable <see cref="Guid"/>, prefer <c>ThrowIfEmptyGuid</c>.
        /// </remarks>
        [OverloadResolutionPriority(-1)]
        public static void ThrowIfNullOrEmpty(
            [NotNull] Guid? argument,
            [CallerArgumentExpression(nameof(argument))] string? paramName = null
        )
        {
            if (argument is null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (argument.Value == Guid.Empty)
            {
                throw new ArgumentException("The GUID cannot be empty.", paramName);
            }
        }
    }
}
