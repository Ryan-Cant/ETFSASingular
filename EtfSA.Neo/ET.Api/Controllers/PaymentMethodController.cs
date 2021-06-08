namespace ET.Api
{
  using System.Web.Http;
  using System.Collections.Generic;

  public class PaymentMethodController : APIReadOnlyControllerBase<ET.Lib.Maintenance.ROPaymentMethod, ET.Lib.Maintenance.ROPaymentMethodList, Models.PaymentMethod>
  {
    /// <summary>
    /// Returns all Payment Methods
    /// </summary>
    [HttpGet]
    public List<Models.PaymentMethod> GetPaymentMethodList()
    {
      return GetList(ET.Lib.Maintenance.ROPaymentMethodList.GetROPaymentMethodList());
    }
  }
}