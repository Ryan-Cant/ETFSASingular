Public Class CommonData
  Inherits Singular.CommonData.CommonDataBase(Of ETCachedLists)

  Public Const VersionNo As String = "1.0.5.11"

  <Serializable()>
  Public Class ETCachedLists
    Inherits Singular.CommonData.CommonDataBase(Of ETCachedLists).CachedLists

    Public ReadOnly Property ROPaymentMethodList As ETLib.Maintenance.ROPaymentMethodList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROPaymentMethodList,
                            Function()
                              Return ETLib.Maintenance.ROPaymentMethodList.GetROPaymentMethodList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property InstrumentList As ETLib.Maintenance.InstrumentList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.InstrumentList,
                            Function()
                              Return ETLib.Maintenance.InstrumentList.GetInstrumentList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property InvestorTypeList As ETLib.Maintenance.InvestorTypeList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.InvestorTypeList,
                            Function()
                              Return ETLib.Maintenance.InvestorTypeList.GetInvestorTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property BankList As ETLib.Maintenance.BankList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.BankList,
                            Function()
                              Return ETLib.Maintenance.BankList.GetBankList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ProvinceList As ETLib.Maintenance.ROProvinceList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ProvinceList,
                    Function()
                      Return ETLib.Maintenance.ROProvinceList.GetROProvinceList
                    End Function)
      End Get

    End Property
    Public ReadOnly Property UserList As ETLib.Maintenance.ROUserList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.UserList,
                            Function()
                              Return ETLib.Maintenance.ROUserList.GetROUserList
                            End Function)
      End Get

    End Property

    Public ReadOnly Property BankAccountTypeList As ETLib.Maintenance.BankAccountTypeList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.BankAccountTypeList,
                            Function()
                              Return ETLib.Maintenance.BankAccountTypeList.GetBankAccountTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property LanguageList As ETLib.Maintenance.LanguageList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.LanguageList,
                            Function()
                              Return ETLib.Maintenance.LanguageList.GetLanguageList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property PortFolioTypeList As ETLib.Maintenance.PortfolioTypeList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.PortFolioTypeList,
                            Function()
                              Return ETLib.Maintenance.PortfolioTypeList.GetPortfolioTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ThisIsMe As ETLib.API.ThisIsMeAPI
      Get
        Return RegisterList(Singular.CommonData.ContextType.Session, Function(c) c.ThisIsMe,
                            Function()
                              Return New ETLib.API.ThisIsMeAPI
                            End Function)
      End Get
    End Property

    Public ReadOnly Property CallTypeList As ETLib.CallCentre.ROCallTypeList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.CallTypeList,
                            Function()
                              Return ETLib.CallCentre.ROCallTypeList.GetROCallTypeList
                            End Function)
      End Get
    End Property


    Public ReadOnly Property ROInvestorStatusList As ETLib.Investors.ROInvestorStatusList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROInvestorStatusList,
                            Function()
                              Return ETLib.Investors.ROInvestorStatusList.GetROInvestorStatusList
                            End Function)
      End Get
    End Property



    Public ReadOnly Property ROTradeTypeList As ETLib.Trades.ROTradeTypeList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROTradeTypeList,
                            Function()
                              Return ETLib.Trades.ROTradeTypeList.GetROTradeTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ROInstrumentRiskRatingList As ETLib.Maintenance.ROInstrumentRiskRatingList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROInstrumentRiskRatingList,
                            Function()
                              Return ETLib.Maintenance.ROInstrumentRiskRatingList.GetROInstrumentRiskRatingList
                            End Function)
      End Get
    End Property


    Public ReadOnly Property ROInstrumentList As ETLib.Maintenance.ROInstrumentList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROInstrumentList,
                            Function()
                              Return ETLib.Maintenance.ROInstrumentList.GetROInstrumentList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ROMaintenanceDocTypeList As ETLib.Maintenance.ROMaintenanceDocTypeList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROMaintenanceDocTypeList,
                            Function()
                              Return ETLib.Maintenance.ROMaintenanceDocTypeList.GetROMaintenanceDocTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property CommunicationTypeList As ETLib.Maintenance.CommunicationTypeList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.CommunicationTypeList,
                            Function()
                              Return ETLib.Maintenance.CommunicationTypeList.GetCommunicationTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property RODocumentRejectionReasonList As ETLib.Maintenance.RODocumentRejectionReasonList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.RODocumentRejectionReasonList,
                            Function()
                              Return ETLib.Maintenance.RODocumentRejectionReasonList.GetRODocumentRejectionReasonList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property RODocumentTypeList As ETLib.Maintenance.RODocumentTypeList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.RODocumentTypeList,
                            Function()
                              Return ETLib.Maintenance.RODocumentTypeList.GetRODocumentTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ROInstrumentProviderList As ETLib.Maintenance.ROInstrumentProviderList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROInstrumentProviderList,
                            Function()
                              Return ETLib.Maintenance.ROInstrumentProviderList.GetROInstrumentProviderList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property RORegionList As ETLib.Maintenance.RORegionList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.RORegionList,
                            Function()
                              Return ETLib.Maintenance.RORegionList.GetRORegionList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ROAssetClassList As ETLib.Maintenance.ROAssetClassList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROAssetClassList,
                            Function()
                              Return ETLib.Maintenance.ROAssetClassList.GetROAssetClassList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ROStrategyList As ETLib.Maintenance.ROStrategyList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROStrategyList,
                            Function()
                              Return ETLib.Maintenance.ROStrategyList.GetROStrategyList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ROInstrumentTypeList As ETLib.Maintenance.ROInstrumentTypeList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROInstrumentTypeList,
                            Function()
                              Return ETLib.Maintenance.ROInstrumentTypeList.GetROInstrumentTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ROIncomeTreatmentList As ETLib.Maintenance.ROIncomeTreatmentList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROIncomeTreatmentList,
                            Function()
                              Return ETLib.Maintenance.ROIncomeTreatmentList.GetROIncomeTreatmentList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property InvestableTypeList As ETLib.Maintenance.InvestableTypeList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.InvestableTypeList,
                            Function()
                              Return ETLib.Maintenance.InvestableTypeList.GetInvestableTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property InstrumentProviderList As ETLib.Maintenance.InstrumentProviderList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.InstrumentProviderList,
                            Function()
                              Return ETLib.Maintenance.InstrumentProviderList.GetInstrumentProviderList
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

    Public Enum DocumentType As Integer
      Identity = 1
      ProofOfAddress = 2
      BankStatement = 3
      TaxDocument = 5

    End Enum

    Public Enum TradeType As Integer
      Purchase = 1
      Withdrawal = 2
      Switch = 3
    End Enum

    Public Enum PaymentMethod As Integer
      EFT = 1
      DirectDebit = 2
      RecurringDebit = 3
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
      MonthStart = 3
      MonthEnd = 27
    End Enum

    Public Enum InvestorFICAStatus As Integer
      NotSent = 1
      PendingApproval = 2
      Rejected = 3
      Approved = 4
    End Enum

    Public Enum PortfolioTypeID As Integer
      Normal = 1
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

