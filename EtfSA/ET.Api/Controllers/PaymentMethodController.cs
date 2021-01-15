namespace ET.Api
{
  using System.Web.Http;
  using System.Collections.Generic;

  public class PaymentMethodController : APIReadOnlyControllerBase<ETLib.Maintenance.ROPaymentMethod, ETLib.Maintenance.ROPaymentMethodList, Models.PaymentMethod>
  {
    /// <summary>
    /// Returns all Payment Methods
    /// </summary>
    [HttpGet]
    public List<Models.PaymentMethod> GetPaymentMethodList()
    {
      return GetList(ETLib.Maintenance.ROPaymentMethodList.GetROPaymentMethodList());
    }
  }
}