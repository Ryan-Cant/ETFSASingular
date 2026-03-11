namespace EtfSA.Core.Models.Infrastructure;

using System;
using Microsoft.AspNetCore.Authorization;

/// <summary>
/// Attribute to require a specific role for an action.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class RequireRoleAttribute : AuthorizeAttribute
{
  /// <summary>
  /// Initializes a new instance of the <see cref="RequireRoleAttribute"/> class.
  /// </summary>
  /// <param name="role">The role required.</param>
  public RequireRoleAttribute(object role)
  {
    Role = role;
    Roles = role.ToString();
  }

  /// <summary>
  /// Gets the role required.
  /// </summary>
  public object Role { get; }
}
