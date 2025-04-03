using System;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using ET.Lib;
using ET.Lib.Integration;
using Newtonsoft.Json;
using Singular.Web;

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

      var investor = ET.Lib.Investors.InvestorList.GetInvestorList(KYCDDInvestor.ClientID, true).FirstOrDefault();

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
      investor.AddressLine1 = KYCDDInvestor.PhysicalAddressLine1;
      investor.AddressLine2 = KYCDDInvestor.PhysicalAddressLine2;
      investor.AddressLine3 = KYCDDInvestor.PhysicalAddressLine3;
      investor.PostalCode = KYCDDInvestor.PhysicalPostalCode;
      investor.City = KYCDDInvestor.PhysicalCity;
      investor.ProvinceID = ET.Lib.CommonData.Lists.ProvinceList
          .FirstOrDefault(c => c.ProvinceName.ToLower() == KYCDDInvestor.PhysicalProvince?.ToLower())?.ProvinceID;
      investor.CountryID = ET.Lib.CommonData.Lists.ROCountryList
          .FirstOrDefault(c => c.ISOCode.ToLower() == KYCDDInvestor.PhysicalCountry?.ToLower())?.CountryID;
      investor.Suburb = KYCDDInvestor.PhysicalSuburb;

      if (investor.ProvinceID == null || investor.CountryID == null)
      {
        WebError.LogError("KYCDDController", "", "Province or Country not found", KYCDDInvestor.PhysicalProvince, KYCDDInvestor.PhysicalCountry);
      }

      InvestorIntegration.FetchAndSaveVerifiedDocumentsFromKYCDD(investor);
      var investorDocs = ET.Lib.Investors.InvestorDocumentList.GetInvestorDocumentList(investor.InvestorID);

      if (!string.IsNullOrEmpty(KYCDDInvestor.BankAccountNumber) &&
        investorDocs.Any(c => c.DocumentTypeID == (int)CommonData.Enums.DocumentType.ID))
      {
        var investorBankDetail = new Lib.Investors.InvestorBankDetail()
        {
          BankID = ET.Lib.CommonData.Lists.BankList
                .FirstOrDefault(c => c.BankName.ToLower() == KYCDDInvestor.BankName.ToLower())?.BankID,
          FirstName = KYCDDInvestor.BankAccountHolder,
          BankAccountTypeID = ET.Lib.CommonData.Lists.BankAccountTypeList
                .FirstOrDefault(c => c.BankAccountTypeName.ToLower() == KYCDDInvestor.AccountType.ToLower())?.BankAccountTypeID,
          BranchCode = KYCDDInvestor.BankBranchCode.Replace(" ", ""),
          AccountNo = KYCDDInvestor.BankAccountNumber.Replace(" ", ""),
          BankDetailVerificationType = CommonData.Enums.BankDetailVerificationType.KYCDD
        };

        if (investorBankDetail.BankID != null &&
            !string.IsNullOrEmpty(investorBankDetail.FirstName) &&
            investorBankDetail.BankAccountTypeID != null &&
            !string.IsNullOrEmpty(investorBankDetail.BranchCode))
        {

          bool exists = investor.InvestorBankDetailList.Any(existing =>
              existing.BankID == investorBankDetail.BankID &&
              string.Equals(StringHelper.NormalizeSpaces(existing.AccountName), investorBankDetail.FirstName, StringComparison.OrdinalIgnoreCase) &&
              existing.BankAccountTypeID == investorBankDetail.BankAccountTypeID &&
              existing.BranchCode == investorBankDetail.BranchCode &&
              existing.AccountNo == investorBankDetail.AccountNo);

          if (!exists)
          {
            investor.InvestorBankDetailList.Add(investorBankDetail);
          }
        }
        else
        {
          WebError.LogError("KYCDDController", "", "Bank details not saved", KYCDDInvestor.BankName, KYCDDInvestor.AccountType);
        }
      }

      if (KYCDDInvestor.ThirdPartyBankDetails != null)
      {
        var kycddThirdPartyBank = KYCDDInvestor.ThirdPartyBankDetails.FirstOrDefault();

        var thirdpartyBankDetail = new Lib.Investors.InvestorBankDetail()
        {
          BankID = ET.Lib.CommonData.Lists.BankList
            .FirstOrDefault(c => c.BankName.ToLower() == kycddThirdPartyBank.BankName?.ToLower())?.BankID,
          FirstName = kycddThirdPartyBank.BankAccountHolder,
          BankAccountTypeID = ET.Lib.CommonData.Lists.BankAccountTypeList
            .FirstOrDefault(c => c.BankAccountTypeName.ToLower() == kycddThirdPartyBank.AccountType?.ToLower())?.BankAccountTypeID,
          BranchCode = kycddThirdPartyBank.BankBranchCode?.Replace(" ", ""),
          AccountNo = kycddThirdPartyBank.BankAccountNumber?.Replace(" ", ""),
          ThirdPartyIDNo = kycddThirdPartyBank.NationalID,
          BankDetailVerificationType = CommonData.Enums.BankDetailVerificationType.KYCDD
        };

        if (thirdpartyBankDetail.BankID != null && !string.IsNullOrEmpty(thirdpartyBankDetail.FirstName)
            && thirdpartyBankDetail.BankAccountTypeID != null && !string.IsNullOrEmpty(thirdpartyBankDetail.BranchCode)
            && !string.IsNullOrEmpty(thirdpartyBankDetail.ThirdPartyIDNo))
        {

          bool exists = investor.InvestorBankDetailList.Any(existing =>
            existing.BankID == thirdpartyBankDetail.BankID &&
            string.Equals(StringHelper.NormalizeSpaces(existing.AccountName), thirdpartyBankDetail.FirstName, StringComparison.OrdinalIgnoreCase) &&
            existing.BankAccountTypeID == thirdpartyBankDetail.BankAccountTypeID &&
            existing.BranchCode == thirdpartyBankDetail.BranchCode &&
            existing.AccountNo == thirdpartyBankDetail.AccountNo &&
            existing.ThirdPartyIDNo == thirdpartyBankDetail.ThirdPartyIDNo);

          if (!exists)
          {
            investor.InvestorBankDetailList.Add(thirdpartyBankDetail);
          }


          if (kycddThirdPartyBank.ThirdPartyBankingDocument != null)
          {
            InvestorIntegration.DownloadAndSaveKYCDDDocument(kycddThirdPartyBank.ThirdPartyBankingDocument.Link,
              kycddThirdPartyBank.ThirdPartyBankingDocument.Name, investor.InvestorID, CommonData.Enums.DocumentType.ThirdPartyDebitOrderAuthority);
          }
        }
        else
        {
          WebError.LogError("KYCDDController", "Third Party Bank details not saved", $"ID no is null? {String.IsNullOrEmpty(kycddThirdPartyBank.NationalID)}",
            kycddThirdPartyBank.BankName, kycddThirdPartyBank.AccountType);
        }
      }

      if (investor.InvestorTypeID == (int)CommonData.Enums.InvestorType.Individual && KYCDDInvestor.PortfolioTypesSelection != null)
      {
        var investorPortfolioList = Lib.Investors.PortfolioList.GetPortfolioList(investor.InvestorID);

        var requiredPortfolioTypesIndividual = new[]
        {
          CommonData.Enums.PortfolioType.TaxFree,
          CommonData.Enums.PortfolioType.Discretionary
        };

        foreach (var portfolioType in requiredPortfolioTypesIndividual)
        {
          // check if investor has selected the relevant portfolio and create it
          if (!investorPortfolioList.Any(p => p.PortfolioTypeID == (int)portfolioType) && KYCDDInvestor.PortfolioTypesSelection.Any(c => StringHelper.CompareIgnoreCaseAndSpaces(c.ToString(), portfolioType.ToString())))
          {
            var newPortfolio = new ET.Lib.Investors.Portfolio
            {
              InvestorID = investor.InvestorID,
              PortfolioTypeID = (int)portfolioType
            };

            newPortfolio.TrySave(typeof(ET.Lib.Investors.PortfolioList));
          }
        }
      }

      if (!String.IsNullOrEmpty(KYCDDInvestor.RegisteredForTaxInAnotherCountry))
      {
        if (KYCDDInvestor.RegisteredForTaxInAnotherCountry.Equals("yes", StringComparison.OrdinalIgnoreCase))
        {
          var investorTaxRegisteredCountry = CommonData.Lists.ROCountryList.FirstOrDefault(c => c.ISOCode.ToLower() == KYCDDInvestor.TaxRegisteredCountry.ToLower());

          if (investorTaxRegisteredCountry == null)
          {
            WebError.LogError("KYCDDController", "", "Foreign Tax details not saved", "Country not found", KYCDDInvestor.TaxRegisteredCountry);
            throw new HttpResponseException(HttpStatusCode.BadRequest);
          }
          else
          {
            bool exists = investor.InvestorForeignTaxList.Any(foreignTax =>
              foreignTax.CountryID == investorTaxRegisteredCountry.CountryID && foreignTax.TaxNumber == KYCDDInvestor.ForeignTaxNumber);

            if (!exists)
            {
              var investorForeignTax = new Lib.Investors.InvestorForeignTax()
              {
                CountryID = investorTaxRegisteredCountry.CountryID,
                TaxNumber = KYCDDInvestor.ForeignTaxNumber
              };

              investor.InvestorForeignTaxList.Add(investorForeignTax);
            }
          }
        }
        else
        {
          investor.InvestorForeignTaxList.Clear();
        }
      }

      switch (KYCDDInvestor.Step.ToLower())
      {
        case "incomplete":
          investor.ExternalRegistrationStepID = (int)CommonData.Enums.ExternalRegistrationStep.Incomplete;
          break;

        case "awaiting_review":
          investor.ExternalRegistrationStepID = (int)CommonData.Enums.ExternalRegistrationStep.AwaitingReview;

          // Mark all portfolios as accepted
          var investorPortfolioList = Lib.Investors.PortfolioList.GetPortfolioList(investor.InvestorID);
          foreach (var portfolio in investorPortfolioList)
          {
            portfolio.TermsAcceptedDate = DateTime.Now;
          }
          investorPortfolioList.TrySave();
          break;

        case "passed":
          investor.ExternalRegistrationStepID = (int)CommonData.Enums.ExternalRegistrationStep.Passed;

          foreach (var doc in investorDocs)
          {
            InvestorIntegration.AuthoriseDocumentFromKYCDD(doc.InvestorDocumentID, (int)ET.Lib.CallCentre.Documents.AuthTypes.Authorised, "", "", "", 1);
          }

          // Mark as not politically exposed
          var politicalSensitivity = new ET.Lib.Investors.PoliticalSensitivity
          {
            InvestorID = investor.InvestorID,
            AssociatedInd = false, // We don't have this information from KYCDD
            IsFromKYCDD = true
          };
          investor.PoliticalSensitivityList.Add(politicalSensitivity);

          // Mark Tax number as verified
          investor.InvestorFICAStatusIDTaxNumber = (int)CommonData.Enums.InvestorFICAStatus.Approved;
          investor.FicaVerified = true;

          // Mark bank details as verified
          var bankDetails = investor.InvestorBankDetailList.FirstOrDefault(c => !c.OldInd);
          if (bankDetails != null)
          {
            bankDetails.BankDetailAuthorisedDate = DateTime.Now;
          }
          break;
      }

      APIHelpers.AssertSaveResult(investor.TrySave());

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