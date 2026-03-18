namespace EtfSA.Security.Models.Dtos;

public class OtpVerificationRequest
{
  public int RegistrationId { get; set; }

  public required string Otp { get; set; }
}
