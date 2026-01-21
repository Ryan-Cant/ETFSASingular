Imports System.ComponentModel.DataAnnotations

Public Class CommonData
  Inherits Singular.CommonData.CommonDataBase(Of ETCachedLists)

  Public Const VersionNo As String = "2.0.35.5"

  <Serializable()>
  Public Class ETCachedLists
    Inherits Singular.CommonData.CommonDataBase(Of ETCachedLists).CachedLists

    Public ReadOnly Property ROPaymentMethodList As Maintenance.ROPaymentMethodList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROPaymentMethodList,
                            Function()
                              Return Maintenance.ROPaymentMethodList.GetROPaymentMethodList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property InstrumentList As Maintenance.InstrumentList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.InstrumentList,
                            Function()
                              Return Maintenance.InstrumentList.GetInstrumentList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property InvestorTypeList As Maintenance.InvestorTypeList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.InvestorTypeList,
                            Function()
                              Return Maintenance.InvestorTypeList.GetInvestorTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property BankList As Maintenance.BankList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.BankList,
                            Function()
                              Return Maintenance.BankList.GetBankList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ProvinceList As Maintenance.ROProvinceList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ProvinceList,
                    Function()
                      Return Maintenance.ROProvinceList.GetROProvinceList
                    End Function)
      End Get

    End Property
    Public ReadOnly Property UserList As Maintenance.ROUserList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.UserList,
                            Function()
                              Return Maintenance.ROUserList.GetROUserList
                            End Function)
      End Get

    End Property

    Public ReadOnly Property BankAccountTypeList As Maintenance.BankAccountTypeList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.BankAccountTypeList,
                            Function()
                              Return Maintenance.BankAccountTypeList.GetBankAccountTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property LanguageList As Maintenance.LanguageList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.LanguageList,
                            Function()
                              Return Maintenance.LanguageList.GetLanguageList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property PortFolioTypeList As Maintenance.PortfolioTypeList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.PortFolioTypeList,
                            Function()
                              Return Maintenance.PortfolioTypeList.GetPortfolioTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ThisIsMe As API.ThisIsMeAPI
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Session, Function(c) c.ThisIsMe,
                            Function()
                              Return New API.ThisIsMeAPI
                            End Function)
      End Get
    End Property

    Public ReadOnly Property CallTypeList As CallCentre.ROCallTypeList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.CallTypeList,
                            Function()
                              Return CallCentre.ROCallTypeList.GetROCallTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ROInvestorStatusList As Investors.ROInvestorStatusList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROInvestorStatusList,
                            Function()
                              Return Investors.ROInvestorStatusList.GetROInvestorStatusList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ROTradeTypeList As Trades.ROTradeTypeList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROTradeTypeList,
                            Function()
                              Return Trades.ROTradeTypeList.GetROTradeTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ROInstrumentRiskRatingList As Maintenance.ROInstrumentRiskRatingList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROInstrumentRiskRatingList,
                            Function()
                              Return Maintenance.ROInstrumentRiskRatingList.GetROInstrumentRiskRatingList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ROInstrumentList As Maintenance.ROInstrumentList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROInstrumentList,
                            Function()
                              Return Maintenance.ROInstrumentList.GetROInstrumentList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ROMaintenanceDocTypeList As Maintenance.ROMaintenanceDocTypeList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROMaintenanceDocTypeList,
                            Function()
                              Return Maintenance.ROMaintenanceDocTypeList.GetROMaintenanceDocTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property CommunicationTypeList As Maintenance.CommunicationTypeList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.CommunicationTypeList,
                            Function()
                              Return Maintenance.CommunicationTypeList.GetCommunicationTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property RODocumentRejectionReasonList As Maintenance.RODocumentRejectionReasonList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.RODocumentRejectionReasonList,
                            Function()
                              Return Maintenance.RODocumentRejectionReasonList.GetRODocumentRejectionReasonList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property RODocumentTypeList As Maintenance.RODocumentTypeList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.RODocumentTypeList,
                            Function()
                              Return Maintenance.RODocumentTypeList.GetRODocumentTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property RODocumentTypeBankingList As Maintenance.RODocumentTypeList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.RODocumentTypeList,
                            Function()
                              Return Maintenance.RODocumentTypeList.GetRODocumentTypeBankingList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ROInstrumentProviderList As Maintenance.ROInstrumentProviderList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROInstrumentProviderList,
                            Function()
                              Return Maintenance.ROInstrumentProviderList.GetROInstrumentProviderList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property RORegionList As Maintenance.RORegionList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.RORegionList,
                            Function()
                              Return Maintenance.RORegionList.GetRORegionList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ROAssetClassList As Maintenance.ROAssetClassList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROAssetClassList,
                            Function()
                              Return Maintenance.ROAssetClassList.GetROAssetClassList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ROStrategyList As Maintenance.ROStrategyList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROStrategyList,
                            Function()
                              Return Maintenance.ROStrategyList.GetROStrategyList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ROInstrumentTypeList As Maintenance.ROInstrumentTypeList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROInstrumentTypeList,
                            Function()
                              Return Maintenance.ROInstrumentTypeList.GetROInstrumentTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ROIncomeTreatmentList As Maintenance.ROIncomeTreatmentList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROIncomeTreatmentList,
                            Function()
                              Return Maintenance.ROIncomeTreatmentList.GetROIncomeTreatmentList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property InvestableTypeList As Maintenance.InvestableTypeList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.InvestableTypeList,
                            Function()
                              Return Maintenance.InvestableTypeList.GetInvestableTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property InstrumentProviderList As Maintenance.ROInstrumentProviderList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.InstrumentProviderList,
                            Function()
                              Return Maintenance.ROInstrumentProviderList.GetROInstrumentProviderList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ROCountryList As Maintenance.ROCountryList
      Get
        Return Me.RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROCountryList,
                            Function()
                              Return Maintenance.ROCountryList.GetROCountryList
                            End Function)
      End Get
    End Property

  End Class

  Public Shadows Class Enums

    Public Enum EmailVerificationType As Integer
      Registration = 1
      ForgotPassword = 2
    End Enum

    ' These should match the data in the CommunicationPreferenceTypes table
    Public Enum CommunicationPreferenceType As Integer
      Email = 1
      SMS = 2
      Both = 3
    End Enum

    ' These should match the data in the CommunicationPreferenceTypes table
    Public Enum CommunicationTypes As Integer
      OTP = 1
      Statement = 2
      TradeInstructionNotification = 3
      CashDepositsOrWithdrawalsNotification = 4
      LoginNotification = 5
      NewUserActivation = 6
      UserAlreadyExists = 7
      ForgotPassword = 8
      FICASuccessful = 9
      FICAFailed = 10
      ChangeOTPPreference = 11
      OTPPreferenceConfirmation = 12
      TradeOrderSuccessful = 13
      RecurringTradeOrderSuccessful = 14
      ChangeUserDetail = 15
      ChangePassword = 16
      ChangePhoneNumber = 17
      FirstPhoneNumber = 18
      BankDetailSuccess = 19
      BankDetailFailed = 20
      TradeOrderFailed = 21
      MonthlyStatement = 24
      ThirdPartyBankDetailDontExistTAU = 28
      ForgotUsername = 29
      SwitchOrderFailed = 30
      RecurringTradeOrderCancelled = 31
    End Enum

    Public Enum RecurringTradeRequestNotificationType As Integer
      Submission = 1
      Cancellation = 2
    End Enum

    Public Enum InvestorStatus
      EmailConfirmed = 1
      InvestorTypeSelected = 2
      OTPMethodDefined = 3
      AccountTypeSelected = 4
      AllMandatesSigned = 5
      FICAPending = 6
      FICAFailed = 7
      FICAVerified = 8
      ReadyToInvest = 9

    End Enum

    Public Enum InvestorType
      Individual = 1
      Minor = 2
      Company = 3
      Trust = 4
      Club_Association_Stokvel = 5
      ClosedCorporation = 6
    End Enum

    Public Enum ExternalRegistrationStep
      Incomplete = 1
      AwaitingReview = 2
      Passed = 3
    End Enum

    Public Enum MaintenanceDocumentType As Integer
      NormalMandate = 1
      TaxFreeMandate = 2
      TermsAndConditions = 3
      PrivacyPolicy = 4
      RetirementAnnuityMandate = 5
      DebitOrderAuthority = 6
      InvestmentAdviceMandate = 7
      ThirdPartyDebitOrderAuthority = 8
    End Enum

    Public Enum TradeType As Integer
      Purchase = 1
      Withdrawal = 2
      Switch = 3
    End Enum

    Public Enum DebitOrderFrequency As Integer
      Monthly = 1
    End Enum

    Public Enum DocumentUploadStage As Integer
      NotBusy = 0
      Busy = 1
      Done = 2
    End Enum

    Public Enum DebitOrderDays As Integer
      <Display(Name:="3rd of the Month")>
      MonthStart = 3
      <Display(Name:="15th of the Month")>
      MidMonth = 15
      <Display(Name:="27th of the Month")>
      MonthEnd = 27
    End Enum

    Public Enum InvestorFICAStatus As Integer
      NotSent = 1
      PendingApproval = 2
      Rejected = 3
      Approved = 4
    End Enum

    Public Enum PortfolioType As Integer
      Discretionary = 1
      TaxFree = 3
      RetirementAnnuity = 4
    End Enum

    Public Enum InvestableType As Integer
      Instrument = 1
      ModelPortfolio = 2
    End Enum

    Public Enum InvestorChangeStatus As Integer
      Pending = 0
      Authorised = 1
      Rejected = 2
      OriginalRecord = 3
    End Enum

    Public Enum Country As Integer
      SouthAfrica = 1
    End Enum

    Public Enum TauOperation As Integer
      UpdateExisting = 1
      CreateNew = 2
    End Enum

    Public Enum FundRaisingStrategyType As Integer
      SellInProportionToMarketValue = 1
      SellEffectedInstrument = 2
      SellNominatedInstrument = 3
    End Enum

    Public Enum DuplicateType As Integer
      EmailAddress = 1
      UserName = 2
      IDNo = 3
    End Enum

    Public Enum DocumentType
      ID = 1
      ProofOfAddress = 2
      BankStatement = 3
      BankingDetails = 4
      TaxDocument = 5
      DebitOrderAuthority = 8
      ThirdPartyDebitOrderAuthority = 9
      InvestmentAdvice = 10
      TaxCertificate = 11
      RegistrationDocument = 12
      TrustDeed = 13
    End Enum

    Public Enum BankDetailVerificationType
      Hyphen = 1
      KYCDD = 2
    End Enum

  End Class

  Public Class Structures
    Public Structure TaxYearContributionState
      Public Const Done = "Done"
      Public Const Busy = "Busy"
      Public Const AwaitingCashConfirmation = "Awaiting Cash Confirmation"
    End Structure
  End Class

  Shared Sub New()

    mLists = New ETCachedLists()

  End Sub

  Public Overloads Shared ReadOnly Property Lists() As ETCachedLists
    Get
      Return mLists
    End Get
  End Property

  Public Overloads Shared Sub Refresh()

    mLists = New ETCachedLists

  End Sub

End Class

