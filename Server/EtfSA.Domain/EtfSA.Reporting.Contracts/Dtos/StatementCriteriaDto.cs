namespace EtfSA.Reporting.Contracts.Dtos;

using System;

/// <summary>
/// Criteria for statement and distribution report queries.
/// </summary>
public class StatementCriteriaDto
{
  public int InvestorId { get; set; }

  public int PortfolioTypeId { get; set; }

  public DateTime StartDate { get; set; }

  public DateTime EndDate { get; set; }
}
