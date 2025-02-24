namespace ET.Api.Controllers
{
  using System;
  using System.Linq;
  using System.Net;
  using System.Text;
  using System.Threading.Tasks;
  using System.Web.Http;
  using ET.Api.Models;
  using ET.Lib;
  using ET.Lib.CallCentre.Documents;
  using ET.Lib.Integration;
  using Newtonsoft.Json;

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

      var secretKey = System.Web.Configuration.WebConfigurationManager.AppSettings["WebhookSigningKey"];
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
      var KYCDDInvestor = JsonConvert.DeserializeObject<Models.KYCDDInvestor>(requestBodyString) ?? throw new HttpResponseException(HttpStatusCode.BadRequest);

      var investor = ET.Lib.Investors.InvestorList.GetInvestorList(KYCDDInvestor.ClientID).FirstOrDefault() ?? throw new HttpResponseException(HttpStatusCode.BadRequest);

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
      investor.City = KYCDDInvestor.PostalCity;
      investor.PostalCode = KYCDDInvestor.PostalCode;
      investor.ProvinceID = ET.Lib.Maintenance.ROProvinceList.GetROProvinceList()
          .FirstOrDefault(c => c.ProvinceName.ToLower() == KYCDDInvestor.Province.ToLower())?.ProvinceID;
      investor.CountryID = ET.Lib.Maintenance.ROCountryList.GetROCountryList()
          .FirstOrDefault(c => c.CountryName.ToLower() == KYCDDInvestor.Country.ToLower())?.CountryID;

      if (!String.IsNullOrEmpty(KYCDDInvestor.BankAccountNumber))
      {
        var investorBankDetail = new Lib.Investors.InvestorBankDetail()
        {
          BankID = ET.Lib.Maintenance.ROBankList.GetROBankList()
              .FirstOrDefault(c => c.BankName.ToLower() == KYCDDInvestor.BankName.ToLower())?.BankID,
          FirstName = KYCDDInvestor.BankAccountHolder,
          BankAccountTypeID = ET.Lib.Maintenance.ROBankAccountTypeList.GetROBankAccountTypeList()
              .FirstOrDefault(c => c.BankAccountTypeName.ToLower() == KYCDDInvestor.AccountType.ToLower())?.BankAccountTypeID,
          BranchCode = KYCDDInvestor.BankBranchCode.Replace(" ",""),
          AccountNo = KYCDDInvestor.BankAccountNumber.Replace(" ", "")
        };

        if (investorBankDetail.BankID != null && !String.IsNullOrEmpty(investorBankDetail.FirstName)
            && investorBankDetail.BankAccountTypeID != null && !string.IsNullOrEmpty(investorBankDetail.BranchCode))
        {
          investor.InvestorBankDetailList.Add(investorBankDetail);
        }
      }

      APIHelpers.AssertSaveResult(investor.TrySave());

      InvestorIntegration.UpdateInvestorStatusHistory(investor.InvestorID);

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