namespace ET.Api.Controllers
{
  using ET.Api.Models.Enums;
  using ET.Api.Models.Investors;
  using ET.Api.Services;
  using ET.Lib.Investors;
  using System;
  using System.Collections.Generic;
  using System.Data;
  using System.Linq;
  using System.Net;
  using System.Web.Http;

  [RoutePrefix("api/investor-cart")]
  public class InvestorCartController : APIControllerBase<ET.Lib.Investors.InvestorCart, ET.Lib.Investors.InvestorCartList, Models.InvestorCart>
  {

    /// <summary>
    /// Returns all Instruments Including Instrument information from Global.
    /// </summary>
    [HttpGet]
    public List<Models.InvestorCart> GetInvestorCartList(int portfolioID)
    {
      return GetList(ET.Lib.Investors.InvestorCartList.GetInvestorCartList(portfolioID));
    }

    /// <summary>
    /// Returns all Instruments Including Instrument information from Global.
    /// </summary>
    [HttpPut]
    [System.Web.Mvc.Route("PutInvestorCart")]
    public void SaveInvestorCart(InvestorCart investorCart)
    {
      var save = investorCart.TrySave(typeof(ET.Lib.Investors.InvestorCartList));
      APIHelpers.AssertSaveResult(save);
    }

    ///// <summary>
    ///// Returns all Instruments Including Instrument information from Global.
    ///// </summary>
    //protected override void SetModelCustomMappedProperties(Models.InvestorCart Model, ET.Lib.Investors.InvestorCart BusinessObject)
    //{
    //  Model.InvestorFICAStatusIdentity = BusinessObject.InvestorFICAStatusIDIdentity;
    //  Model.IdentityStatusReason = BusinessObject.IdentityFailedReason;
    //  Model.InvestorFICAStatusAddress = BusinessObject.InvestorFICAStatusIDAddress;
    //  Model.AddressStatusReason = BusinessObject.AddressFailedReason;
    //  Model.InvestorFICAStatusTaxNumber = BusinessObject.InvestorFICAStatusIDTaxNumber;
    //  Model.TaxStatusReason = BusinessObject.TaxFailedReason;
      
    //  if (BusinessObject.InvestorCommunicationPreferenceList != null && BusinessObject.InvestorCommunicationPreferenceList.Count > 0)
    //  {
    //    Model.OTPMethod = (int)BusinessObject.InvestorCommunicationPreferenceList.GetItemByType((int)ET.Lib.CommonData.Enums.CommunicationTypes.OTP).CommunicationPreferenceTypeID;
    //  }
    //}

  }
}