namespace ET.Api.Models
{
  using System;

  public class OTPRegistrationVerification : APIModelBase
  {
    /// <summary>
    /// Registatration GUID 
    /// </summary>
    public int RegistrationId { get; set; }

    /// <summary>
    /// Registration otp
    /// </summary>
    public string Otp { get; set; }
  }
}