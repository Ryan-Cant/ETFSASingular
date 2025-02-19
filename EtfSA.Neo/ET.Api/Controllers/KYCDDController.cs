namespace ET.Api.Controllers
{
  using System.IO;
  using System.Linq;
  using System.Net;
  using System.Threading.Tasks;
  using System.Web;
  using System.Web.Http;
  using ET.Api.Models;

  [RoutePrefix("api/KYCDD")]
  public class KYCDDController : ApiController
  {
    /// <summary>
    /// Updates a registered investor's details
    /// </summary>
    [HttpPost]
    [AllowAnonymous]
    [Route("update-investor")]
    public APIResponse UpdateInvestor([FromBody] Models.KYCDDInvestor KYCDDInvestor)
    {

      if (!Request.Headers.Contains("X-API-KEY"))
      {
        throw new HttpResponseException(HttpStatusCode.Unauthorized);
      }

      var apiKey = Request.Headers.GetValues("X-API-KEY").FirstOrDefault();
      if (string.IsNullOrEmpty(apiKey) || apiKey != "97801e8d-fc6b-4151-901c-c9f4fc9b506c") // TODO: Add api key to config
      {
        throw new HttpResponseException(HttpStatusCode.Forbidden);
      }

      //var Investor = ET.Lib.Investors.InvestorList.GetInvestorList(KYCDDInvestor.ClientID).FirstOrDefault();
      var Investor = ET.Lib.Investors.Investor.GetInvestor(123);

      if (Investor == null)
      {
        throw new HttpResponseException(HttpStatusCode.BadRequest);
      }

      // TODO: Check these incomplete ones
      // Update properties
      Investor.FirstName = KYCDDInvestor.GivenName;
      Investor.Surname = KYCDDInvestor.FamilyName;
      Investor.EmailAddress = KYCDDInvestor.Email;
      Investor.CellNo = KYCDDInvestor.CellNumber;
      Investor.IDNo = KYCDDInvestor.NationalID;
      Investor.Title = KYCDDInvestor.Title;
      Investor.Gender = KYCDDInvestor.Sex;
      Investor.BirthDate = KYCDDInvestor.Birthday;
      Investor.TaxNumber = KYCDDInvestor.IncomeTaxNumber;
      Investor.CountryID = 1; // TODO: Add logic to fetch correct ID based on what KYC DD provides
      // Investor.ProvinceID = KYCDDInvestor. TODO: Check if province ID is needed
      Investor.AddressLine1 = KYCDDInvestor.AddressLine1;
      Investor.AddressLine2 = KYCDDInvestor.AddressLine2;
      Investor.AddressLine3 = KYCDDInvestor.PostalAddressLine3;
      Investor.City = KYCDDInvestor.PostalCity; // TODO: Is this correct?
      //Investor.Suburb = 
      Investor.PostalCode = KYCDDInvestor.PostalCode;
      // Investor.FicaSubmittedDate
      // Investor.PassportCountryOfIssueID =

      // Save
      APIHelpers.AssertSaveResult(Investor.TrySave());

      return new APIResponse { Success = true};
    }
  }
}