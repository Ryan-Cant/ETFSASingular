namespace ET.Api.Models
{
  using System;
  using System.Collections.Generic;
  using System.Text;
  using ET.Api.Models.Enums;

  public class GraphDataCriteria
  {
    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public DataFrequency Frequency { get; set; }
  }
}