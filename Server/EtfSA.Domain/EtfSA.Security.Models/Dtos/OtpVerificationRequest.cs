namespace EtfSA.Security.Models.Dtos;

public class OtpVerificationRequest
{
  public int RegistrationId { get; set; }

  public string Otp { get; set; } = string.Empty;
}
