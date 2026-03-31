namespace EtfSA.Core.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Neo.Identity;

/// <summary>
/// Lightweight user entity for Neo's <see cref="IUserResolver{TUser}"/> framework.
/// Maps to the same Users table as <see cref="User"/> but implements
/// <see cref="IClientUser"/> as required by <c>ClientUserResolver</c>.
/// </summary>
[Table("Users")]
public class CoreUser : IClientUser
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
  public string UserIdentifier => UserId.ToString();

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
