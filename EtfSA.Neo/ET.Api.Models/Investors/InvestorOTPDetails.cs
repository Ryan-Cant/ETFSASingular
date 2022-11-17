namespace ET.Api.Models.Investors
{
    public class InvestorOTPDetails : APIModelBase
    {
        public string EmailAddress { get; set; }
        public string CellNo { get; set; }
        public int OTPMethod { get; set; }
    }
}