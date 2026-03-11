namespace EtfSA.Security.Models.Dtos;

public class InvestorLookupDto
{
  public int InvestorID { get; set; }

  public int InvestorStatusID { get; set; }

  public int InvestorTypeID { get; set; }

  public string FirstName { get; set; } = string.Empty;

  public string LastName { get; set; } = string.Empty;

  public string? IDNumber { get; set; }

  public string? EmailAddress { get; set; }

  public string? CellphoneNo { get; set; }

  public bool FicaVerified { get; set; }

  public bool ReadyToInvest { get; set; }

  public string? ExternalRegistrationId { get; set; }
}
