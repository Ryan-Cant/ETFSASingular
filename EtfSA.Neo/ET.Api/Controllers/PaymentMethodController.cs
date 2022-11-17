namespace ET.Api
{
    using System.Web.Http;
    using System.Collections.Generic;
    using ET.Api.Models.Catalogue;

    public class PaymentMethodController : APIReadOnlyControllerBase<ET.Lib.Maintenance.ROPaymentMethod, ET.Lib.Maintenance.ROPaymentMethodList, PaymentMethod>
  {
    /// <summary>
    /// Returns all Payment Methods
    /// </summary>
    [HttpGet]
    public List<PaymentMethod> GetPaymentMethodList()
    {
      return GetList(ET.Lib.Maintenance.ROPaymentMethodList.GetROPaymentMethodList());
    }
  }
}