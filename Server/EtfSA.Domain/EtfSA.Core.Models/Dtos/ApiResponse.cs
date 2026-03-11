namespace EtfSA.Core.Models.Dtos;

using System;
using System.Collections.Generic;

/// <summary>
/// Standard API response matching the frontend <c>APIResponse</c> model.
/// </summary>
public class ApiResponse
{
  /// <summary>Gets or sets whether the operation succeeded.</summary>
  public bool Success { get; set; }

  /// <summary>Gets or sets the record GUID returned on success.</summary>
  public Guid Guid { get; set; }

  /// <summary>Gets or sets the entity type associated with this response.</summary>
  public string ObjectType { get; set; } = string.Empty;

  /// <summary>Gets or sets the validation messages populated on failure.</summary>
  public List<ApiValidationMessage>? ApiValidationMessageList { get; set; }

  /// <summary>Gets or sets supplementary string data returned on success.</summary>
  public string AdditionalData { get; set; } = string.Empty;

  /// <summary>Creates a success response with optional additional data.</summary>
  public static ApiResponse Ok(string? additionalData = null) => new()
  {
    Success = true,
    AdditionalData = additionalData ?? string.Empty
  };

  /// <summary>Creates a failure response with a single validation message.</summary>
  public static ApiResponse Fail(string message) => new()
  {
    Success = false,
    ApiValidationMessageList = [new() { Detail = message }]
  };

  /// <summary>Creates a failure response with a list of validation messages.</summary>
  public static ApiResponse Fail(List<ApiValidationMessage> messages) => new()
  {
    Success = false,
    ApiValidationMessageList = messages
  };
}

/// <summary>
/// A single validation message within an <see cref="ApiResponse"/>.
/// </summary>
public class ApiValidationMessage
{
  /// <summary>Gets or sets the validation category (default: <c>"Error"</c>).</summary>
  public string ValidationCategory { get; set; } = "Error";

  /// <summary>Gets or sets the name of the primary property that failed validation.</summary>
  public string PrimaryProperty { get; set; } = string.Empty;

  /// <summary>Gets or sets the human-readable validation detail.</summary>
  public string Detail { get; set; } = string.Empty;
}
