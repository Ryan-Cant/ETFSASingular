namespace ET.Api.Models
{
  using System;

  public class GetStatement : APIModelBase
  {
    /// <summary>
    /// Unique Portfolio Type Identifier from the Portfolio Types list.
    /// </summary>
    public int PortfolioTypeID { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    // public Guid PortfolioGuid { get; set; }
  }
}