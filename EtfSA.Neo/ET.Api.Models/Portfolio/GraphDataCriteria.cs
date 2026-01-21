namespace ET.Api.Models
{
  using System;
  using ET.Api.Models.Enums;

  public class GraphDataCriteria
  {
    public int InvestorID { get; set; }

    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public DataFrequency Frequency { get; set; }
  }
}