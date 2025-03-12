using System;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using ET.Api.Models;
using ET.Lib;
using ET.Lib.Integration;
using Newtonsoft.Json;
using Singular.Web;
using static ET.Lib.CommonData.Enums;

namespace ET.Api.Controllers
{
  [RoutePrefix("api/KYCDD")]
  public class KYCDDController : ApiController
  {
    /// <summary>
    /// Updates a registered investor's details
    /// </summary>
    [HttpPost]
    [AllowAnonymous]
    [Route("update-investor")]
    public async Task<APIResponse> UpdateInvestor()
    {

      if (!Request.Headers.Contains("X-Signature-SHA256"))
      {
        throw new HttpResponseException(HttpStatusCode.Unauthorized);
      }

      var receivedSignature = Request.Headers.GetValues("X-Signature-SHA256").FirstOrDefault();
      if (string.IsNullOrEmpty(receivedSignature))
      {
        throw new HttpResponseException(HttpStatusCode.Forbidden);
      }

      var requestBody = await Request.Content.ReadAsByteArrayAsync();

      var secretKey = System.Configuration.ConfigurationManager.AppSettings["KYCDDWebhookSigningKey"];
      if (string.IsNullOrEmpty(secretKey))
      {
        throw new HttpResponseException(HttpStatusCode.InternalServerError);
      }

      var computedSignature = ComputeHmacSha256(requestBody, secretKey);

      if (!computedSignature.Equals(receivedSignature, StringComparison.OrdinalIgnoreCase))
      {
        throw new HttpResponseException(HttpStatusCode.Forbidden);
      }

      var requestBodyString = System.Text.Encoding.UTF8.GetString(requestBody);
      var KYCDDInvestor = JsonConvert.DeserializeObject<Models.KYCDDInvestor>(requestBodyString);

      if (KYCDDInvestor == null)
      {
        WebError.LogError("KYCDDController", "", "", "KYCDDInvestor null after deserialisation", "");
        throw new HttpResponseException(HttpStatusCode.BadRequest);
      }

      var investor = ET.Lib.Investors.InvestorList.GetInvestorList(KYCDDInvestor.ClientID).FirstOrDefault();

      if (investor == null)
      {
        WebError.LogError("KYCDDController", "", "", "Investor not found", KYCDDInvestor.ClientID.ToString());
        throw new HttpResponseException(HttpStatusCode.BadRequest);
      }

      investor.FirstName = KYCDDInvestor.GivenName;
      investor.Surname = KYCDDInvestor.FamilyName;
      investor.EmailAddress = KYCDDInvestor.Email;
      investor.CellNo = KYCDDInvestor.CellNumber;
      investor.IDNo = KYCDDInvestor.NationalID;
      investor.Title = KYCDDInvestor.Title;
      investor.Gender = KYCDDInvestor.Sex;
      investor.BirthDate = KYCDDInvestor.Birthday;
      investor.TaxNumber = KYCDDInvestor.IncomeTaxNumber;
      investor.AddressLine1 = KYCDDInvestor.AddressLine1;
      investor.AddressLine2 = KYCDDInvestor.AddressLine2;
      investor.AddressLine3 = KYCDDInvestor.PostalAddressLine3;
      investor.PostalCode = KYCDDInvestor.PostalCode;
      investor.City = KYCDDInvestor.AddressLevel2;
      investor.PostalCode = KYCDDInvestor.PostalCode;
      investor.ProvinceID = ET.Lib.CommonData.Lists.ProvinceList
          .FirstOrDefault(c => c.ProvinceName.ToLower() == KYCDDInvestor.Province?.ToLower())?.ProvinceID;
      investor.CountryID = ET.Lib.CommonData.Lists.ROCountryList
          .FirstOrDefault(c => c.CountryName.ToLower() == KYCDDInvestor.Country?.ToLower())?.CountryID;

      if (investor.ProvinceID == null || investor.CountryID == null)
      {
        WebError.LogError("KYCDDController", "", "Province or Country not found", KYCDDInvestor.Province, KYCDDInvestor.Country);
      }

      InvestorIntegration.FetchAndSaveVerifiedDocumentsFromKYCDD(investor);

      if (!String.IsNullOrEmpty(KYCDDInvestor.BankAccountNumber) &&
          investor.InvestorDocumentList.Any(c => c.DocumentTypeID == (int)CommonData.Enums.DocumentType.ID))
      {
        var investorBankDetail = new Lib.Investors.InvestorBankDetail()
        {
          BankID = ET.Lib.CommonData.Lists.BankList
            .FirstOrDefault(c => c.BankName.ToLower() == KYCDDInvestor.BankName.ToLower())?.BankID,
          FirstName = KYCDDInvestor.BankAccountHolder,
          BankAccountTypeID = ET.Lib.CommonData.Lists.BankAccountTypeList
            .FirstOrDefault(c => c.BankAccountTypeName.ToLower() == KYCDDInvestor.AccountType.ToLower())?.BankAccountTypeID,
          BranchCode = KYCDDInvestor.BankBranchCode.Replace(" ", ""),
          AccountNo = KYCDDInvestor.BankAccountNumber.Replace(" ", "")
        };

        if (investorBankDetail.BankID != null && !String.IsNullOrEmpty(investorBankDetail.FirstName)
            && investorBankDetail.BankAccountTypeID != null && !string.IsNullOrEmpty(investorBankDetail.BranchCode))
        {
          investor.InvestorBankDetailList.Add(investorBankDetail);
        }
        else
        {
          WebError.LogError("KYCDDController", "", "Bank details not saved", KYCDDInvestor.BankName, KYCDDInvestor.AccountType);
        }
      }

      if (investor.InvestorTypeID == (int)CommonData.Enums.InvestorType.Individual)
      {
        var investorPortfolioList = Lib.Investors.PortfolioList.GetPortfolioList(investor.InvestorID);

        // portfolio types to check & create
        var requiredPortfolioTypesIndividual = new[]
        {
          CommonData.Enums.PortfolioType.TaxFree,
          CommonData.Enums.PortfolioType.Discretionary
        };

        // Iterate over each required portfolio type and create if missing
        foreach (var portfolioType in requiredPortfolioTypesIndividual)
        {
          if (!investorPortfolioList.Any(p => p.PortfolioTypeID == (int)portfolioType))
          {
            var newPortfolio = new ET.Lib.Investors.Portfolio
            {
              InvestorID = investor.InvestorID,
              PortfolioTypeID = (int)portfolioType,
              TermsAcceptedDate = DateTime.UtcNow // Update once property on document is available
            };

            newPortfolio.TrySave(typeof(ET.Lib.Investors.PortfolioList));
          }
        }
      }

      APIHelpers.AssertSaveResult(investor.TrySave());

      if (KYCDDInvestor.Step.ToLower() == InvestorKYCDDStatus.Passed.ToString().ToLower())
      {
        // Handle KYCDD passed
      }

      Lib.Investors.Investor.UpdateInvestorStatusHistory(investor.InvestorID);

      return new APIResponse { Success = true };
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