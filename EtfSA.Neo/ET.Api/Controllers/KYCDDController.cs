using System;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using ET.Api.Models;
using ET.Lib;
using ET.Lib.Integration;
using ET.Lib.Investors;
using Newtonsoft.Json;
using Singular.Web;

namespace ET.Api.Controllers
{
  [RoutePrefix("api/KYCDD")]
  public class KYCDDController : ApiController
  {
    /// <summary>
    /// Updates a registered authorisedRepresentative's details
    /// </summary>
    [HttpPost]
    [AllowAnonymous]
    // [AuthorizeXSignature256]
    [System.Web.Http.Route("update-investor")]
    public async Task<APIResponse> UpdateInvestorIndividual()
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

      var investor = InvestorList.GetInvestorList(KYCDDInvestor.ClientID, true).FirstOrDefault();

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

      InvestorIntegration.FetchAndSaveVerifiedDocumentsFromKYCDD(investor, KYCDDInvestor.ClientID);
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

      if (KYCDDInvestor.PortfolioTypesSelection != null)
      {
        var investorPortfolioList = Lib.Investors.PortfolioList.GetPortfolioList(investor.InvestorID);

        var requiredPortfolioTypesIndividual = new[]
        {
          CommonData.Enums.PortfolioType.TaxFree,
          CommonData.Enums.PortfolioType.Discretionary
        };

        foreach (var portfolioType in requiredPortfolioTypesIndividual)
        {
          // check if authorisedRepresentative has selected the relevant portfolio and create it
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

      if (KYCDDInvestor.ParentGuardianInformation != null)
      {
        /*
         * This means that the registering investor is a minor
         * The authorised representative needs to be the investor that can log in, the minor should be the linked investor
         * Sets the external registration and User ID of Authorised Representative to that of the minor, to allow parent to log in
         * There can only be one authorised representative for a minor
        */

        var KYCDDparentGuardian = KYCDDInvestor.ParentGuardianInformation.FirstOrDefault();

        if (KYCDDparentGuardian.ClientId != null && KYCDDparentGuardian.ClientId != Guid.Empty && KYCDDparentGuardian.IDNo != null)
        {

          investor.InvestorTypeID = (int)CommonData.Enums.InvestorType.Minor;

          // check for an existing linked authorised representative
          var existingAR = InvestorIntegration.GetAuthorisedRepresentativeForInvestor(investor.InvestorID);

          // check if an existing investor exists with the same ID, if so, don't create a new one. Investor link will be created after KYC verification
          var existingRegisteredInvestor = ET.Lib.Investors.InvestorList.GetInvestorList(KYCDDparentGuardian.IDNo, true)
            .Where(c => c.InvestorStatusID == (int)CommonData.Enums.InvestorStatus.ReadyToInvest).FirstOrDefault();

          if (existingRegisteredInvestor == null)
          {
            if (existingAR == null)
            {
              var authorisedRepresentative = new ET.Lib.Investors.Investor
              {
                FirstName = KYCDDparentGuardian.GivenName,
                Surname = KYCDDparentGuardian.FamilyName,
                EmailAddress = KYCDDparentGuardian.EmailAddress,
                CellNo = KYCDDparentGuardian.CellNumber,
                IDNo = KYCDDparentGuardian.IDNo,
                InvestorTypeID = (int)CommonData.Enums.InvestorType.Individual,
                Title = KYCDDparentGuardian.Title,
                Gender = KYCDDparentGuardian.Sex,
                BirthDate = KYCDDparentGuardian.Birthday,
                TaxNumber = KYCDDparentGuardian.IncomeTaxNumber,
                AddressLine1 = KYCDDparentGuardian.AddressLine1,
                AddressLine2 = KYCDDparentGuardian.AddressLine2,
                PostalCode = KYCDDparentGuardian.PostalCode,
                City = KYCDDparentGuardian.AddressLevel2,
                Suburb = KYCDDparentGuardian.AddressLevel4,
                ProvinceID = ET.Lib.CommonData.Lists.ProvinceList
                  .FirstOrDefault(c => c.ProvinceName.ToLower() == KYCDDparentGuardian.Province?.ToLower())?.ProvinceID,
                CountryID = ET.Lib.CommonData.Lists.ROCountryList
                  .FirstOrDefault(c => c.ISOCode.ToLower() == KYCDDparentGuardian.Country?.ToLower())?.CountryID,
                ExternalRegistrationID = KYCDDparentGuardian.ClientId
              };

              if (!authorisedRepresentative.InvestorCommunicationPreferenceList.Where(cp => cp.CommunicationPreferenceTypeID == (int)CommonData.Enums.CommunicationTypes.OTP).Any())
              {
                authorisedRepresentative.InvestorCommunicationPreferenceList.Add(new ET.Lib.Investors.InvestorCommunicationPreference
                {
                  CommunicationTypeID = (int)CommonData.Enums.CommunicationTypes.OTP,
                  CommunicationPreferenceTypeID = (int)CommonData.Enums.CommunicationPreferenceType.Email,
                });
              }

              if (investor.ProvinceID == null || investor.CountryID == null)
              {
                WebError.LogError("KYCDDController", "", "Province or Country not found", KYCDDInvestor.PhysicalProvince, KYCDDInvestor.PhysicalCountry);
              }

              var save = authorisedRepresentative.TrySave(typeof(InvestorList));
              ET.Lib.Investors.Investor newAR = (ET.Lib.Investors.Investor)save.SavedObject;

              // Fetch and save Authorised representative's documents
              InvestorIntegration.FetchAndSaveVerifiedDocumentsFromKYCDD(newAR, KYCDDparentGuardian.ClientId);

              // Create the Investor Link
              var InvestorLink = new InvestorLink
              {
                InvestorID = newAR.InvestorID,
                LinkedInvestorID = investor.InvestorID,
                IsAuthorisedPerson = true,
                Capacity = KYCDDparentGuardian.Capacity
              };

              InvestorLink.TrySave(typeof(InvestorLinkList));
            }
            else
            {
              existingAR.FirstName = KYCDDparentGuardian.GivenName;
              existingAR.Surname = KYCDDparentGuardian.FamilyName;
              existingAR.EmailAddress = KYCDDparentGuardian.EmailAddress;
              existingAR.CellNo = KYCDDparentGuardian.CellNumber;
              existingAR.IDNo = KYCDDparentGuardian.IDNo;
              existingAR.Title = KYCDDparentGuardian.Title;
              existingAR.Gender = KYCDDparentGuardian.Sex;
              existingAR.BirthDate = KYCDDparentGuardian.Birthday;
              existingAR.TaxNumber = KYCDDparentGuardian.IncomeTaxNumber;
              existingAR.AddressLine1 = KYCDDparentGuardian.AddressLine1;
              existingAR.AddressLine2 = KYCDDparentGuardian.AddressLine2;
              existingAR.PostalCode = KYCDDparentGuardian.PostalCode;
              existingAR.City = KYCDDparentGuardian.AddressLevel2;
              existingAR.ProvinceID = ET.Lib.CommonData.Lists.ProvinceList
                  .FirstOrDefault(c => c.ProvinceName.ToLower() == KYCDDparentGuardian.Province?.ToLower())?.ProvinceID;
              existingAR.CountryID = ET.Lib.CommonData.Lists.ROCountryList
                  .FirstOrDefault(c => c.ISOCode.ToLower() == KYCDDparentGuardian.Country?.ToLower())?.CountryID;
              existingAR.Suburb = KYCDDparentGuardian.AddressLevel4;

              if (existingAR.ProvinceID == null || existingAR.CountryID == null)
              {
                WebError.LogError("KYCDDController", "", "Province or Country not found", KYCDDparentGuardian.Province, KYCDDparentGuardian.Country);
              }

              existingAR.TrySave(typeof(InvestorList));

              // Fetch and save Authorised representative's documents
              InvestorIntegration.FetchAndSaveVerifiedDocumentsFromKYCDD(existingAR, existingAR.ExternalRegistrationID);
            }
          }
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

          /*
           * Handling of minor and authorised representative:
           * If the investor is a minor, the authorised representative will be the one that can log in and trade on behalf of the minor
           * Therefore, we ensure the User record is linked to the authorised representative
           * If the authorised representative was registered and verified previously, we create the investor link and leave the User record as is and set the User on the Minor to inactive
           * If the authorised representative was created as part of the KYC DD registration process, we need to move the UserID from the minor's investor record to the authorised representative's investor record
          */

          if (investor.InvestorTypeID == (int)CommonData.Enums.InvestorType.Minor)
          {
            var AR = InvestorIntegration.GetAuthorisedRepresentativeForInvestor(investor.InvestorID);

            if (AR == null)
            {
              var KYCDDparentGuardian = KYCDDInvestor.ParentGuardianInformation.FirstOrDefault();

              var existingRegisteredInvestor = ET.Lib.Investors.InvestorList.GetInvestorList(KYCDDparentGuardian.IDNo, true)
                .Where(c => c.InvestorStatusID == (int)CommonData.Enums.InvestorStatus.ReadyToInvest).FirstOrDefault();

              if (existingRegisteredInvestor != null)
              {
                var InvestorLink = new InvestorLink
                {
                  InvestorID = existingRegisteredInvestor.InvestorID,
                  LinkedInvestorID = investor.InvestorID,
                  IsAuthorisedPerson = true,
                  Capacity = KYCDDparentGuardian.Capacity
                };

                InvestorLink.TrySave(typeof(InvestorLinkList));

                InvestorIntegration.DeactivateUser(investor.UserID);
              }

              break;
            }
            else
            {
              foreach (var doc in AR.InvestorDocumentList)
              {
                InvestorIntegration.AuthoriseDocumentFromKYCDD(doc.InvestorDocumentID, (int)ET.Lib.CallCentre.Documents.AuthTypes.Authorised, "", "", "", 1);
              }

              var ARpoliticalSensitivity = new ET.Lib.Investors.PoliticalSensitivity
              {
                InvestorID = AR.InvestorID,
                AssociatedInd = false, // We don't have this information from KYCDD
                IsFromKYCDD = true
              };
              AR.PoliticalSensitivityList.Add(politicalSensitivity);

              // Mark Tax number as verified
              AR.InvestorFICAStatusIDTaxNumber = (int)CommonData.Enums.InvestorFICAStatus.Approved;
              AR.FicaVerified = true;

              APIHelpers.AssertSaveResult(AR.TrySave());

              Lib.Investors.Investor.UpdateInvestorStatusHistory(AR.InvestorID);

              // Move the UserID from the minor to the authorised representative
              var cProc = new Singular.CommandProc(
                CommandText: "CmdProcs.cmdSwapInvestorUser",
                new[] { "@RemoveFromInvestorID", "@MoveToInvestorID" },
                new object[] { investor.InvestorID, AR.InvestorID })
              {
                FetchType = Singular.CommandProc.FetchTypes.None
              };

              cProc.Execute();
            }
          }

          break;
      }

      APIHelpers.AssertSaveResult(investor.TrySave());

      Lib.Investors.Investor.UpdateInvestorStatusHistory(investor.InvestorID);

      return new APIResponse { Success = true };
    }

    [HttpPost]
    [AllowAnonymous]
    // [AuthorizeXSignature256]
    [System.Web.Http.Route("update-investor-legal-entity")] // TODO: change the webhook address.
    public async Task<APIResponse> UpdateInvestorLegalEntity()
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
      // authorisedRepresentative.AddressLine3 = legalEntityAuthorisedRepresentative.AddressLine2; 
      authorisedRepresentative.PostalCode = legalEntityAuthorisedRepresentative.PostalCode;
      // authorisedRepresentative.City = legalEntityAuthorisedRepresentative.city;
      authorisedRepresentative.ProvinceID = ET.Lib.CommonData.Lists.ProvinceList
          .FirstOrDefault(c => c.ProvinceName.ToLower() == legalEntityAuthorisedRepresentative.Province?.ToLower())?.ProvinceID;
      authorisedRepresentative.CountryID = ET.Lib.CommonData.Lists.ROCountryList
          .FirstOrDefault(c => c.ISOCode.ToLower() == legalEntityAuthorisedRepresentative.Country?.ToLower())?.CountryID;

      // Populate company data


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