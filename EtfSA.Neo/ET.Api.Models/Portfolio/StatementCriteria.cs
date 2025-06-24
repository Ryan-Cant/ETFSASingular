namespace ET.Api.Models
{
  using System;
  using System.Collections.Generic;
  using System.Text;

  public class StatementCriteria
  {
    public int InvestorId { get; set; }

    public int PortfolioTypeId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }
  }
}
