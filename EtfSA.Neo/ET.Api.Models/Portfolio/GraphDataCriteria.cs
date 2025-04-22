using System;
using ET.Api.Models.Enums;

namespace ET.Api.Models
{
  public class GraphDataCriteria
  {
    public int InvestorID { get; set; }

    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public DataFrequency Frequency { get; set; }
  }
}