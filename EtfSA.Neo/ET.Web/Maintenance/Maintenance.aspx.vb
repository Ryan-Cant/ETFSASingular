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

      '.AddMaintenancePage(Of ET.Lib.Maintenance.List)("Display Name")
      With .AddMaintenancePage(Of ET.Lib.CallCentre.CallTypeList)("Call Types")
        .AddRefreshType(Of ET.Lib.CallCentre.CallTypeList)()
        .AddRefreshType(Of ET.Lib.CallCentre.ROCallTypeList)()
      End With
      With .AddMaintenancePage(Of ET.Lib.Maintenance.BankList)("Banks")
        .AddRefreshType(Of ET.Lib.Maintenance.BankList)()
      End With
      With .AddMaintenancePage(Of ET.Lib.Maintenance.BankAccountTypeList)("Bank Account Types")
        .AddRefreshType(Of ET.Lib.Maintenance.BankAccountTypeList)()
      End With
      With .AddMaintenancePage(Of ET.Lib.Maintenance.InvestorTypeList)("Investor Types")
        .AddRefreshType(Of ET.Lib.Maintenance.InvestorTypeList)()
      End With
      With .AddMaintenancePage(Of ET.Lib.Maintenance.LanguageList)("Languages")
        .AddRefreshType(Of ET.Lib.Maintenance.LanguageList)()
      End With
      With .AddMaintenancePage(Of ET.Lib.Maintenance.PortfolioTypeList)("Portfolio Types")
        .AddRefreshType(Of ET.Lib.Maintenance.PortfolioTypeList)()
      End With
      With .AddMaintenancePage(Of ET.Lib.Maintenance.InstrumentList)("Instruments")
        .EditMode = Singular.Web.MaintenanceHelpers.MaintenancePage.EditModeType.Custom
        .CustomControlType = GetType(InstrumentMaintenance)
        .AddRefreshType(Of ET.Lib.Maintenance.InstrumentList)()
        .AddRefreshType(Of ET.Lib.Maintenance.ROInstrumentList)()
      End With
      With .AddMaintenancePage(Of ET.Lib.Maintenance.TradeTypeList)("Trade Types")
        .AddRefreshType(Of ET.Lib.Maintenance.TradeTypeList)()
      End With
      With .AddMaintenancePage(Of ET.Lib.Maintenance.DocumentTypeList)("Document Types")
        .AddRefreshType(Of ET.Lib.Maintenance.DocumentTypeList)()
      End With
      With .AddMaintenancePage(Of ET.Lib.Maintenance.MaintenanceDocTypeList)("Maintenance Document Types")
        .AddRefreshType(Of ET.Lib.Maintenance.MaintenanceDocTypeList)()
      End With
      With .AddMaintenancePage(Of ET.Lib.Maintenance.InstrumentRiskRatingList)("Instrument Risk Ratings")
        .AddRefreshType(Of ET.Lib.Maintenance.ROInstrumentRiskRatingList)()
        .AddRefreshType(Of ET.Lib.Maintenance.InstrumentRiskRatingList)()
      End With
      With .AddMaintenancePage(Of ET.Lib.Maintenance.DocumentRejectionReasonList)("Document Rejection Reasons")
        .AddRefreshType(Of ET.Lib.Maintenance.RODocumentRejectionReasonList)()
        .AddRefreshType(Of ET.Lib.Maintenance.DocumentRejectionReasonList)()
      End With
      With .AddMaintenancePage(Of ET.Lib.Maintenance.InstrumentProviderList)("Instrument Providers")
        .AddRefreshType(Of ET.Lib.Maintenance.InstrumentProviderList)()
      End With
      With .AddMaintenancePage(Of ET.Lib.Maintenance.RegionList)("Regions")
        .AddRefreshType(Of ET.Lib.Maintenance.RegionList)()
      End With
      With .AddMaintenancePage(Of ET.Lib.Maintenance.AssetClassList)("Asset Class")
        .AddRefreshType(Of ET.Lib.Maintenance.AssetClassList)()
      End With
      With .AddMaintenancePage(Of ET.Lib.Maintenance.StrategyList)("Strategies")
        .AddRefreshType(Of ET.Lib.Maintenance.StrategyList)()
      End With
      .AddMaintenancePage(Of ET.Lib.Maintenance.SourceOfFundsList)("Source of Funds")
      With .AddMaintenancePage(Of ET.Lib.Maintenance.IncomeTreatmentList)("Income Treatments")
        .AddRefreshType(Of ET.Lib.Maintenance.IncomeTreatmentList)()
      End With
    End With

  End Sub

  <Singular.Web.WebCallable(LoggedInOnly:=True)>
  Public Shared Function SoftDeleteInstrument(InstrumentID As Integer) As Singular.Web.Result
    Dim result = New Singular.Web.Result(True)
    Dim instrument = ET.Lib.Maintenance.InstrumentList.GetInstrumentList(InstrumentID).FirstOrDefault

    instrument.DeletedBy = Singular.Security.CurrentIdentity.UserID
    instrument.DeletedOn = DateTime.Now

    With instrument.TrySave(GetType(ET.Lib.Maintenance.InstrumentList))
      If .Success Then
        Return result
      Else
        result.Success = False
        Return result
      End If
    End With

  End Function

End Class
