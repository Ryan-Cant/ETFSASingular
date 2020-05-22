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

      '.AddMaintenancePage(Of ETLib.Maintenance.List)("Display Name")
      With .AddMaintenancePage(Of ETLib.CallCentre.CallTypeList)("Call Types")
        .AddRefreshType(Of ETLib.CallCentre.CallTypeList)()
        .AddRefreshType(Of ETLib.CallCentre.ROCallTypeList)()
      End With
      With .AddMaintenancePage(Of ETLib.Maintenance.BankList)("Banks")
        .AddRefreshType(Of ETLib.Maintenance.BankList)()
      End With
      With .AddMaintenancePage(Of ETLib.Maintenance.BankAccountTypeList)("Bank Account Types")
        .AddRefreshType(Of ETLib.Maintenance.BankAccountTypeList)()
      End With
      With .AddMaintenancePage(Of ETLib.Maintenance.InvestorTypeList)("Investor Types")
        .AddRefreshType(Of ETLib.Maintenance.InvestorTypeList)()
      End With
      With .AddMaintenancePage(Of ETLib.Maintenance.LanguageList)("Languages")
        .AddRefreshType(Of ETLib.Maintenance.LanguageList)()
      End With
      With .AddMaintenancePage(Of ETLib.Maintenance.PortfolioTypeList)("Portfolio Types")
        .AddRefreshType(Of ETLib.Maintenance.PortfolioTypeList)()
      End With
      With .AddMaintenancePage(Of ETLib.Maintenance.InstrumentList)("Instruments")
        .AddRefreshType(Of ETLib.Maintenance.InstrumentList)()
        .AddRefreshType(Of ETLib.Maintenance.ROInstrumentList)()
      End With
      With .AddMaintenancePage(Of ETLib.Maintenance.TradeTypeList)("Trade Types")
        .AddRefreshType(Of ETLib.Maintenance.TradeTypeList)()
      End With
      With .AddMaintenancePage(Of ETLib.Maintenance.DocumentTypeList)("Document Types")
        .AddRefreshType(Of ETLib.Maintenance.DocumentTypeList)()
      End With
      With .AddMaintenancePage(Of ETLib.Maintenance.InstrumentRiskRatingList)("Instrument Risk Ratings")
        .AddRefreshType(Of ETLib.Maintenance.ROInstrumentRiskRatingList)()
        .AddRefreshType(Of ETLib.Maintenance.InstrumentRiskRatingList)()
      End With
      With .AddMaintenancePage(Of ETLib.Maintenance.DocumentRejectionReasonList)("Document Rejection Reasons")
        .AddRefreshType(Of ETLib.Maintenance.RODocumentRejectionReasonList)()
        .AddRefreshType(Of ETLib.Maintenance.DocumentRejectionReasonList)()
      End With
      With .AddMaintenancePage(Of ETLib.Maintenance.InstrumentProviderList)("Instrument Providers")
        .AddRefreshType(Of ETLib.Maintenance.InstrumentProviderList)()
      End With
      With .AddMaintenancePage(Of ETLib.Maintenance.RegionList)("Regions")
        .AddRefreshType(Of ETLib.Maintenance.RegionList)()
      End With
      With .AddMaintenancePage(Of ETLib.Maintenance.AssetClassList)("Asset Class")
        .AddRefreshType(Of ETLib.Maintenance.AssetClassList)()
      End With
      With .AddMaintenancePage(Of ETLib.Maintenance.StrategyList)("Strategies")
        .AddRefreshType(Of ETLib.Maintenance.StrategyList)()
      End With
      '.AddMaintenancePage(Of ETLib.Maintenance.ROPaymentMethodList)("Payment Methods")
      'With .AddMaintenancePage(Of ETLib.Maintenance.ROProvinceList)("Provinces")

      '  .AllowAdd = False
      '  .AllowRemove = False
      'End With



    End With

  End Sub

End Class
