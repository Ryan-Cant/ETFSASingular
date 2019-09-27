Public Class Maintenance
  Inherits Singular.Web.PageBase(Of MaintenanceVM)

End Class

Public Class MaintenanceVM
  Inherits Singular.Web.MaintenanceHelpers.StatelessMaintenanceVM

  Protected Overrides Sub Setup()
    MyBase.Setup()

    'TODO: Add Maintenance pages here.
    'Please don't leave any commented out text here!

    With AddMainSection("General")

      '.AddMaintenancePage(Of CSLib.Maintenance.List)("Display Name")
      With .AddMaintenancePage(Of CSLib.CallCentre.CallTypeList)("Call Types")
        .AddRefreshType(Of CSLib.CallCentre.CallTypeList)()
        .AddRefreshType(Of CSLib.CallCentre.ROCallTypeList)()
      End With
      With .AddMaintenancePage(Of CSLib.Maintenance.BankList)("Banks")
        .AddRefreshType(Of CSLib.Maintenance.BankList)()
      End With
      With .AddMaintenancePage(Of CSLib.Maintenance.BankAccountTypeList)("Bank Account Types")
        .AddRefreshType(Of CSLib.Maintenance.BankAccountTypeList)()
      End With
      With .AddMaintenancePage(Of CSLib.Maintenance.InvestorTypeList)("Investor Types")
        .AddRefreshType(Of CSLib.Maintenance.InvestorTypeList)()
      End With
      With .AddMaintenancePage(Of CSLib.Maintenance.LanguageList)("Languages")
        .AddRefreshType(Of CSLib.Maintenance.LanguageList)()
      End With
      With .AddMaintenancePage(Of CSLib.Maintenance.PortfolioTypeList)("Portfolio Types")
        .AddRefreshType(Of CSLib.Maintenance.PortfolioTypeList)()
      End With
      With .AddMaintenancePage(Of CSLib.Maintenance.InstrumentList)("Instruments")
        .AddRefreshType(Of CSLib.Maintenance.InstrumentList)()
        .AddRefreshType(Of CSLib.Maintenance.ROInstrumentList)()
      End With
      With .AddMaintenancePage(Of CSLib.Maintenance.TradeTypeList)("Trade Types")
        .AddRefreshType(Of CSLib.Maintenance.TradeTypeList)()
      End With
      With .AddMaintenancePage(Of CSLib.Maintenance.DocumentTypeList)("Document Types")
        .AddRefreshType(Of CSLib.Maintenance.DocumentTypeList)()
      End With
      With .AddMaintenancePage(Of CSLib.Maintenance.InstrumentRiskRatingList)("Instrument Risk Ratings")
        .AddRefreshType(Of CSLib.Maintenance.ROInstrumentRiskRatingList)()
        .AddRefreshType(Of CSLib.Maintenance.InstrumentRiskRatingList)()
      End With
      With .AddMaintenancePage(Of CSLib.Maintenance.DocumentRejectionReasonList)("Document Rejection Reasons")
        .AddRefreshType(Of CSLib.Maintenance.RODocumentRejectionReasonList)()
        .AddRefreshType(Of CSLib.Maintenance.DocumentRejectionReasonList)()
      End With
      '.AddMaintenancePage(Of CSLib.Maintenance.ROPaymentMethodList)("Payment Methods")
      'With .AddMaintenancePage(Of CSLib.Maintenance.ROProvinceList)("Provinces")

      '  .AllowAdd = False
      '  .AllowRemove = False
      'End With



    End With

  End Sub

End Class
