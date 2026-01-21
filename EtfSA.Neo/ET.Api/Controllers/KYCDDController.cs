namespace ET.Api.Controllers
{
  using System;
  using System.Linq;
  using System.Net;
  using System.Net.Http;
  using System.Text;
  using System.Threading.Tasks;
  using System.Web.Http;
  using ET.Api.Models;
  using ET.Lib.Integration;
  using ET.Lib.Investors;
  using Newtonsoft.Json;
  using Singular.Web;

  [RoutePrefix("api/KYCDD")]
  public class KYCDDController : ApiController
  {
    /// <summary>
    /// Updates a registered investor's details
    /// </summary>
    [HttpPost]
    [AllowAnonymous]
    [Route("update-investor")]
    public async Task<APIResponse> UpdateInvestorIndividual()
    {
      var RequestBodyString = await this.ValidateRequest(this.Request);

      var KYCDDInvestor = this.GetKYCDDInvestor(RequestBodyString);

      var Investor = this.GetInvestorFromKYCDDClientID(KYCDDInvestor.ClientID);

      Investor.UpdateInvestorPersonalInformation(KYCDDInvestor);

      Investor.CreateInvestorBankDetail(KYCDDInvestor);

      InvestorIntegration.FetchAndSaveVerifiedDocumentsFromKYCDD(Investor, KYCDDInvestor.ClientID);

      Investor.UpdateInvestorThirdPartyBankDetails(KYCDDInvestor);

      Investor.HandleInvestorForeignTax(KYCDDInvestor);

      Investor.CreateInvestorPortfolios(KYCDDInvestor);

      Investor.HandleAuthorisedRepresentative(KYCDDInvestor);

      // Save investor to persist bank documents and bank details, ensuring they are available for authorisation
      var saveResult = Investor.TrySave();
      APIHelpers.AssertSaveResult(saveResult);
      Investor = (Lib.Investors.Investor)saveResult.SavedObject;

      Investor.HandleRegistrationStep(KYCDDInvestor);

      // Save investor again to persist all changes made during the registration step
      APIHelpers.AssertSaveResult(Investor.TrySave());

      Investor.AuthoriseKYCDDDocuments(Investor.InvestorID);

      Lib.Investors.Investor.UpdateInvestorStatusHistory(Investor.InvestorID);

      return new APIResponse { Success = true };
    }

    [HttpPost]
    [AllowAnonymous]
    [Route("update-investor-legal-entity")]
    public async Task<APIResponse> UpdateInvestorLegalEntity()
    {
      var requestBodyString = await this.ValidateRequest(this.Request);
      var KYCDDLegalEntity = JsonConvert.DeserializeObject<Models.KYCDDLegalEntity>(requestBodyString);

      if (KYCDDLegalEntity == null)
      {
        WebError.LogError("KYCDDController", "", "", "KYCDDInvestor null after deserialisation", "");
        throw new HttpResponseException(HttpStatusCode.BadRequest);
      }

      var authorisedRepresentative = ET.Lib.Investors.InvestorList.GetInvestorList(KYCDDLegalEntity.ClientID, true).FirstOrDefault();

      if (authorisedRepresentative == null)
      {
        WebError.LogError("KYCDDController", "", "", "Investor not found", KYCDDLegalEntity.ClientID.ToString());
        throw new HttpResponseException(HttpStatusCode.BadRequest);
      }

      // Populate authorised representative data
      var legalEntityAuthorisedRepresentative = KYCDDLegalEntity.AuthorisedRepresentative.First();

      InvestorIntegration.FetchAndSaveVerifiedDocumentsFromKYCDD(authorisedRepresentative, legalEntityAuthorisedRepresentative.ClientID);
      var authorisedRepresentativeDocs = ET.Lib.Investors.InvestorDocumentList.GetInvestorDocumentList(authorisedRepresentative.InvestorID);

      authorisedRepresentative.FirstName = legalEntityAuthorisedRepresentative.FirstName;
      authorisedRepresentative.Surname = legalEntityAuthorisedRepresentative.LastName;
      authorisedRepresentative.EmailAddress = legalEntityAuthorisedRepresentative.EmailAddress;
      authorisedRepresentative.CellNo = legalEntityAuthorisedRepresentative.CellNumber;
      authorisedRepresentative.IDNo = legalEntityAuthorisedRepresentative.IdOrPassportNumber;
      authorisedRepresentative.Title = legalEntityAuthorisedRepresentative.Title;
      authorisedRepresentative.Gender = legalEntityAuthorisedRepresentative.Sex;
      authorisedRepresentative.BirthDate = legalEntityAuthorisedRepresentative.DateOfBirth;
      authorisedRepresentative.TaxNumber = legalEntityAuthorisedRepresentative.IncomeTaxNumber;
      authorisedRepresentative.AddressLine1 = legalEntityAuthorisedRepresentative.AddressLine1;
      authorisedRepresentative.AddressLine2 = legalEntityAuthorisedRepresentative.AddressLine2;
      authorisedRepresentative.PostalCode = legalEntityAuthorisedRepresentative.PostalCode;
      authorisedRepresentative.PassportCountryOfIssueID = ET.Lib.CommonData.Lists.ROCountryList.GetROCountryIDByISO(legalEntityAuthorisedRepresentative.PlaceOfIssue);
      authorisedRepresentative.ProvinceID = ET.Lib.CommonData.Lists.ProvinceList
        .FirstOrDefault(c => c.ProvinceName.ToLower() == legalEntityAuthorisedRepresentative.Province.ToLower()).ProvinceID;
      authorisedRepresentative.CountryID = ET.Lib.CommonData.Lists.ROCountryList
        .FirstOrDefault(c => c.ISOCode.ToLower() == legalEntityAuthorisedRepresentative.Country.ToLower()).CountryID;

      // TODO: Populate company data

      return new APIResponse { Success = true };
    }

    private KYCDDInvestor GetKYCDDInvestor(string requestBodyString)
    {
      var KYCDDInvestor = JsonConvert.DeserializeObject<Models.KYCDDInvestor>(requestBodyString);

      if (KYCDDInvestor == null)
      {
        WebError.LogError("KYCDDController", "", "", "KYCDDInvestor null after deserialisation", "");
        throw new HttpResponseException(HttpStatusCode.BadRequest);
      }

      return KYCDDInvestor;
    }

    private ET.Lib.Investors.Investor GetInvestorFromKYCDDClientID(Guid KYCDDClientID)
    {
      var investor = InvestorList.GetInvestorList(KYCDDClientID, true).FirstOrDefault();

      if (investor == null)
      {
        WebError.LogError("KYCDDController", "", "", "Investor not found", KYCDDClientID.ToString());
        throw new HttpResponseException(HttpStatusCode.BadRequest);
      }

      return investor;
    }

    private async Task<string> ValidateRequest(HttpRequestMessage Request)
    {
      var RequestBody = await Request.Content.ReadAsByteArrayAsync();

      if (!Request.Headers.Contains("X-Signature-SHA256"))
      {
        throw new HttpResponseException(HttpStatusCode.Unauthorized);
      }

      var receivedSignature = Request.Headers.GetValues("X-Signature-SHA256").FirstOrDefault();
      if (string.IsNullOrEmpty(receivedSignature))
      {
        throw new HttpResponseException(HttpStatusCode.Forbidden);
      }

      var secretKey = System.Configuration.ConfigurationManager.AppSettings["KYCDDWebhookSigningKey"];
      if (string.IsNullOrEmpty(secretKey))
      {
        throw new HttpResponseException(HttpStatusCode.InternalServerError);
      }

      var computedSignature = ComputeHmacSha256(RequestBody, secretKey);

      if (!computedSignature.Equals(receivedSignature, StringComparison.OrdinalIgnoreCase))
      {
        throw new HttpResponseException(HttpStatusCode.Forbidden);
      }

      return System.Text.Encoding.UTF8.GetString(RequestBody);
    }

    private static string ComputeHmacSha256(byte[] data, string secretKey)
    {
      using (var hmac = new System.Security.Cryptography.HMACSHA256(Encoding.UTF8.GetBytes(secretKey)))
      {
        var hash = hmac.ComputeHash(data);
        return Convert.ToBase64String(hash);
      }
    }
  }
}