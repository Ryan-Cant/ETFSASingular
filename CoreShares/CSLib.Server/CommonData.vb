Imports Csla.Serialization

Public Class CommonData
  Inherits Singular.CommonData.CommonDataBase(Of CSCachedLists)

  Public Const VersionNo As String = "1.0.5.0"

  <Serializable()>
  Public Class CSCachedLists
    Inherits Singular.CommonData.CommonDataBase(Of CSCachedLists).CachedLists

    Public ReadOnly Property ROPaymentMethodList As CSLib.Maintenance.ROPaymentMethodList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROPaymentMethodList,
                            Function()
                              Return CSLib.Maintenance.ROPaymentMethodList.GetROPaymentMethodList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property InstrumentList As CSLib.Maintenance.InstrumentList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.InstrumentList,
                            Function()
                              Return CSLib.Maintenance.InstrumentList.GetInstrumentList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property InvestorTypeList As CSLib.Maintenance.InvestorTypeList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.InvestorTypeList,
                            Function()
                              Return CSLib.Maintenance.InvestorTypeList.GetInvestorTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property BankList As CSLib.Maintenance.BankList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.BankList,
                            Function()
                              Return CSLib.Maintenance.BankList.GetBankList
                            End Function)
      End Get
    End Property

        Public ReadOnly Property ProvinceList As CSLib.Maintenance.ROProvinceList
            Get
                Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ProvinceList,
                            Function()
                                Return CSLib.Maintenance.ROProvinceList.GetROProvinceList
                            End Function)
            End Get

        End Property
        Public ReadOnly Property UserList As CSLib.Maintenance.ROUserList
            Get
                Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.UserList,
                                    Function()
                                        Return CSLib.Maintenance.ROUserList.GetROUserList
                                    End Function)
            End Get

        End Property

        Public ReadOnly Property BankAccountTypeList As CSLib.Maintenance.BankAccountTypeList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.BankAccountTypeList,
                            Function()
                              Return CSLib.Maintenance.BankAccountTypeList.GetBankAccountTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property LanguageList As CSLib.Maintenance.LanguageList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.LanguageList,
                            Function()
                              Return CSLib.Maintenance.LanguageList.GetLanguageList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property PortFolioTypeList As CSLib.Maintenance.PortfolioTypeList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.PortFolioTypeList,
                            Function()
                              Return CSLib.Maintenance.PortfolioTypeList.GetPortfolioTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ThisIsMe As CSLib.API.ThisIsMeAPI
      Get
        Return RegisterList(Singular.CommonData.ContextType.Session, Function(c) c.ThisIsMe,
                            Function()
                              Return New CSLib.API.ThisIsMeAPI
                            End Function)
      End Get
    End Property

    Public ReadOnly Property CallTypeList As CSLib.CallCentre.ROCallTypeList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.CallTypeList,
                            Function()
                              Return CSLib.CallCentre.ROCallTypeList.GetROCallTypeList
                            End Function)
      End Get
    End Property


    Public ReadOnly Property ROInvestorStatusList As CSLib.Investors.ROInvestorStatusList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROInvestorStatusList,
                            Function()
                              Return CSLib.Investors.ROInvestorStatusList.GetROInvestorStatusList
                            End Function)
      End Get
    End Property



    Public ReadOnly Property ROTradeTypeList As CSLib.Trades.ROTradeTypeList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROTradeTypeList,
                            Function()
                              Return CSLib.Trades.ROTradeTypeList.GetROTradeTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property ROInstrumentRiskRatingList As CSLib.Maintenance.ROInstrumentRiskRatingList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROInstrumentRiskRatingList,
                            Function()
                              Return CSLib.Maintenance.ROInstrumentRiskRatingList.GetROInstrumentRiskRatingList
                            End Function)
      End Get
    End Property


    Public ReadOnly Property ROInstrumentList As CSLib.Maintenance.ROInstrumentList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROInstrumentList,
                            Function()
                              Return CSLib.Maintenance.ROInstrumentList.GetROInstrumentList
                            End Function)
      End Get
    End Property


    Public ReadOnly Property ROMaintenanceDocTypeList As CSLib.Maintenance.ROMaintenanceDocTypeList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.ROMaintenanceDocTypeList,
                            Function()
                              Return CSLib.Maintenance.ROMaintenanceDocTypeList.GetROMaintenanceDocTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property CommunicationTypeList As CSLib.Maintenance.CommunicationTypeList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.CommunicationTypeList,
                            Function()
                              Return CSLib.Maintenance.CommunicationTypeList.GetCommunicationTypeList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property RODocumentRejectionReasonList As CSLib.Maintenance.RODocumentRejectionReasonList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.RODocumentRejectionReasonList,
                            Function()
                              Return CSLib.Maintenance.RODocumentRejectionReasonList.GetRODocumentRejectionReasonList
                            End Function)
      End Get
    End Property

    Public ReadOnly Property RODocumentTypeList As CSLib.Maintenance.RODocumentTypeList
      Get
        Return RegisterList(Singular.CommonData.ContextType.Application, Function(c) c.RODocumentTypeList,
                            Function()
                              Return CSLib.Maintenance.RODocumentTypeList.GetRODocumentTypeList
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

  End Class

  Shared Sub New()

    mLists = New CSCachedLists()

  End Sub

  Public Overloads Shared ReadOnly Property Lists() As CSCachedLists
    Get
      Return mLists
    End Get
  End Property

  Public Overloads Shared Sub Refresh()

    mLists = New CSCachedLists

  End Sub

End Class

