namespace ET.Api.Models
{
  using System;

  public class Registration : APIModelBase
  {
    /// <summary>
    /// GUID that will be returned after submitting a registration request. (Not Required)
    /// </summary>
    public Guid Guid { get; set; }

    /// <summary>
    /// Investor's First Name (Required)
    /// </summary>
    public string FirstName { get; set; }

    /// <summary>
    /// Investor's Surname (Required)
    /// </summary>
    public string Surname { get; set; }

    /// <summary>
    /// Investor's Email Address. This will be used as the Investors username and must be unique. (Required)
    /// </summary>
    public string EmailAddress { get; set; }

    /// <summary>
    /// User's Password (Required)
    /// </summary>
    public string Password { get; set; }

    /// <summary>
    /// Investor's investor type
    /// </summary>
    public int InvestorTypeID { get; set; }

    /// <summary>
    /// Users OTP Choice (Required)
    /// </summary>
    public int OTPTypeId { get; set; }

    /// <summary>
    /// Users Cell No (Required)
    /// </summary>
    public string CellNo { get; set; }

    /// <summary>
    /// Determines if the controller should only send the verification email.
    /// </summary>
    public bool SendEmailOnly { get; set; }

  }
}