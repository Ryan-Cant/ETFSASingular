using System;

namespace ET.Api.Models
{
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