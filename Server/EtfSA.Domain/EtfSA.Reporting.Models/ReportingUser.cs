namespace EtfSA.Reporting.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Neo.Identity;

/// <summary>
/// Lightweight user entity for the Neo Reporting framework.
/// Maps to the same Users table as <see cref="Core.Models.Models.User"/> but
/// implements <see cref="IClientUser"/> as required by ReportingDbContextBase.
/// </summary>
[Table("Users")]
public class ReportingUser : IClientUser
{
  /// <inheritdoc />
  [Key]
  public int UserId { get; set; }

  /// <summary>
  /// Gets or sets the unique record identifier.
  /// </summary>
  public Guid Guid { get; set; }

  /// <inheritdoc />
  [NotMapped]
  public Guid? IdentityGuid => Guid;

  /// <inheritdoc />
  [NotMapped]
  public string ClientId => UserId.ToString();

  /// <inheritdoc />
  [NotMapped]
  public string UserIdentifier => Guid.ToString();

  /// <summary>
  /// Gets or sets the username.
  /// </summary>
  [Required]
  [MaxLength(100)]
  public string UserName { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the email address.
  /// </summary>
  [Required]
  [MaxLength(255)]
  public string EmailAddress { get; set; } = string.Empty;
}
