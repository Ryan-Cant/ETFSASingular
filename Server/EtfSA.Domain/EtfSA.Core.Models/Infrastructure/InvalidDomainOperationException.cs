namespace EtfSA.Core.Models.Infrastructure;

using System;
using System.Diagnostics.CodeAnalysis;

/// <summary>
/// Exception thrown when a domain operation is invalid.
/// </summary>
public class InvalidDomainOperationException : Exception
{
  /// <summary>
  /// Initializes a new instance of the <see cref="InvalidDomainOperationException"/> class.
  /// </summary>
  public InvalidDomainOperationException()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="InvalidDomainOperationException"/> class.
  /// </summary>
  /// <param name="message">The error message.</param>
  public InvalidDomainOperationException(string message) : base(message)
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="InvalidDomainOperationException"/> class.
  /// </summary>
  /// <param name="message">The error message.</param>
  /// <param name="innerException">The inner exception.</param>
  public InvalidDomainOperationException(string message, Exception innerException)
    : base(message, innerException)
  {
  }

  /// <summary>
  /// Throws if the value is null.
  /// </summary>
  /// <param name="value">The value to check.</param>
  /// <param name="message">The error message.</param>
  /// <exception cref="InvalidDomainOperationException">Thrown when value is null.</exception>
  public static void ThrowIfNull([NotNull] object? value, string message)
  {
    if (value is null)
    {
      throw new InvalidDomainOperationException(message);
    }
  }

  /// <summary>
  /// Throws if the value is negative or zero.
  /// </summary>
  /// <param name="value">The value to check.</param>
  /// <param name="message">The error message.</param>
  /// <exception cref="InvalidDomainOperationException">Thrown when value is negative or zero.</exception>
  public static void ThrowIfNegativeOrZero(int value, string message)
  {
    if (value <= 0)
    {
      throw new InvalidDomainOperationException(message);
    }
  }

  /// <summary>
  /// Throws if the value is negative or zero.
  /// </summary>
  /// <param name="value">The value to check.</param>
  /// <param name="message">The error message.</param>
  /// <exception cref="InvalidDomainOperationException">Thrown when value is negative or zero.</exception>
  public static void ThrowIfNegativeOrZero(decimal value, string message)
  {
    if (value <= 0)
    {
      throw new InvalidDomainOperationException(message);
    }
  }

  /// <summary>
  /// Throws if the string is null or whitespace.
  /// </summary>
  /// <param name="value">The value to check.</param>
  /// <param name="message">The error message.</param>
  /// <exception cref="InvalidDomainOperationException">Thrown when value is null or whitespace.</exception>
  public static void ThrowIfNullOrWhiteSpace([NotNull] string? value, string message)
  {
    if (string.IsNullOrWhiteSpace(value))
    {
      throw new InvalidDomainOperationException(message);
    }
  }
}
