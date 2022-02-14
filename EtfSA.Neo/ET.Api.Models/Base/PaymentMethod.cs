namespace ET.Api.Models
{
  public class PaymentMethod : APIModelBase
  {
    /// <summary>
    /// Unique identifier used to identify a Payment Method
    /// </summary>
    public int PaymentMethodID { get; set; }

    /// <summary>
    /// A payment method
    /// </summary>
    public string PaymentMethodName { get; set; }
  }
}