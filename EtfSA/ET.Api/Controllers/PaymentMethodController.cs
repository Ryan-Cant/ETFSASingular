namespace ET.Api
{
  using Microsoft.AspNetCore.Mvc;
  using System.Collections.Generic;

  public class PaymentMethodController : APIReadOnlyControllerBase<ETLib.Maintenance.ROPaymentMethod, ETLib.Maintenance.ROPaymentMethodList, Models.PaymentMethod>
  {
    /// <summary>
    /// Returns all Payment Methods
    /// </summary>
    [Route("api/[controller]")]
    [HttpGet]
    public List<Models.PaymentMethod> GetPaymentMethodList()
    {
      return this.GetList(ETLib.Maintenance.ROPaymentMethodList.GetROPaymentMethodList());
    }
  }
}