namespace ET.Api.Models.Base
{
  using System;
  using System.Collections.Generic;
  using System.Text;

  public class User : APIModelBase
  {
    /// <summary>
    /// Unique Identifier used to identify a User
    /// </summary>
    public int UserID { get; set; }

    /// <summary>
    /// Users first name
    /// </summary>
    public string FirstName { get; set; }

    /// <summary>
    /// Users last name
    /// </summary>
    public string LastName { get; set; }

    /// <summary>
    /// Users password
    /// </summary>
    public string Password { get; set; }

    /// <summary>
    /// Password change date
    /// </summary>
    public DateTime PasswordChangeDate { get; set; }

    /// <summary>
    /// Is it the first time a user has logged in
    /// </summary>
    public bool FirstTimeLogin { get; set; }

    /// <summary>
    /// Users email address
    /// </summary>
    public string EmailAddress { get; set; }
  }
}