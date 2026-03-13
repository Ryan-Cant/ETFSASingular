namespace EtfSA.Core.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a system user.
/// </summary>
public class User : EtfSAModelBase<User>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the user ID.
  /// </summary>
  [Key]
  public int UserId { get; set; }

  /// <summary>
  /// Gets or sets the unique record identifier.
  /// </summary>
  public Guid Guid { get; set; }

  /// <summary>
  /// Gets or sets the username.
  /// </summary>
  [Required]
  [MaxLength(100)]
  public required string UserName { get; set; }

  /// <summary>
  /// Gets or sets the email address.
  /// </summary>
  [Required]
  [MaxLength(255)]
  public required string EmailAddress { get; set; }

  /// <summary>
  /// Gets or sets the password hash.
  /// </summary>
  [JsonIgnore]
  public byte[]? Password { get; set; }

  /// <summary>
  /// Gets or sets the password salt.
  /// </summary>
  [JsonIgnore]
  public byte[]? Salt { get; set; }

  /// <summary>
  /// Gets or sets the first name.
  /// </summary>
  [MaxLength(100)]
  public string? FirstName { get; set; }

  /// <summary>
  /// Gets or sets the last name.
  /// </summary>
  [MaxLength(100)]
  public string? LastName { get; set; }

  /// <summary>
  /// Gets or sets the date when the password was last changed.
  /// </summary>
  [Column(TypeName = "datetime2")]
  public DateTime? PasswordChangeDate { get; set; }

  /// <summary>
  /// Gets or sets whether the user is in a password reset state.
  /// </summary>
  public bool ResetState { get; set; }

  /// <summary>
  /// Gets or sets whether this is the user's first login.
  /// </summary>
  public bool FirstTimeLogin { get; set; }

  /// <summary>
  /// Gets or sets whether the user is inactive.
  /// </summary>
  public bool Inactive { get; set; }

  /// <summary>
  /// Gets or sets whether the user is active.
  /// </summary>
  public bool IsActive { get; set; } = true;

  /// <summary>
  /// Gets or sets the last login date.
  /// </summary>
  [Column(TypeName = "datetime2")]
  public DateTime? LastLoginDate { get; set; }

  /// <summary>
  /// Gets or sets the user who last modified this record.
  /// </summary>
  [JsonIgnore]
  public int ModifiedBy { get; set; }

  /// <summary>
  /// Gets or sets when this record was last modified.
  /// </summary>
  [JsonIgnore]
  [Column(TypeName = "datetime2")]
  public DateTime ModifiedOn { get; set; }

  /// <summary>
  /// Navigation property to the user who modified this record.
  /// </summary>
  [JsonIgnore]
  [ForeignKey(nameof(ModifiedBy))]
  public User? ModifiedByUser { get; set; }
}
