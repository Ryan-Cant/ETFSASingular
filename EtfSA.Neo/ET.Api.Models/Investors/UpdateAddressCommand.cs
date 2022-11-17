namespace ET.Api.Models.Investors
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class UpdateAddressCommand
  {
    public int InvestorId { get; set; }

    public InvestorAddressDetail AddressDetail { get; set; }

    [NonDefault]
    public int DocumentId { get; set; }
  }
}