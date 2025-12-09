namespace ET.Api.Models.Investors
{
  using System.Collections.Generic;

  public class InvestorLookup
  {
    public int InvestorID { get; set; }

    public int InvestorStatusID { get; set; }

    public int InvestorTypeID { get; set; }

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public bool HasRecurringTradeRequest { get; set; }

    public bool FicaVerified { get; set; }

    public bool IsAuthorisedPerson { get; set; }

    public List<InvestorLinkedPortfolioLookup> PortfolioList { get; } = new List<InvestorLinkedPortfolioLookup>();

    public List<LinkedInvestorLookup> LinkedInvestorList { get; } = new List<LinkedInvestorLookup>();

    public int ExternalRegistrationStepID { get; set; }
  }
}