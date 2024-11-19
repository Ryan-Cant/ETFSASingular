Public Class InstrumentMaintenance
  Inherits Singular.Web.Controls.HelperControls.HelperBase(Of MaintenanceVM)

  Protected Overrides Sub Setup()
    MyBase.Setup()

    Dim VM As MaintenanceVM = Model

    Using h = Helpers

      h.MessageHolder()

      h.Div()

      With h.Div
        With h.TableFor(Of ET.Lib.Maintenance.Instrument)(Function(c) c.CurrentList, True, False)
          .FirstRow.AddColumn(Function(c) c.InstrumentCode, 80)
          .FirstRow.AddColumn(Function(c) c.InstrumentName, 250)
          .FirstRow.AddColumn(Function(c) c.MoneyMarketInd)
          .FirstRow.AddColumn(Function(c) c.CashInd)
          .FirstRow.AddColumn(Function(c) c.OldInd)
          .FirstRow.AddColumn(Function(c) c.IsTradeable)
          .FirstRow.AddColumn(Function(c) c.InstrumentDescription, 250)
          .FirstRow.AddColumn(Function(c) c.InstrumentRiskRatingID, 250)
          .FirstRow.AddColumn(Function(c) c.HasTradeCosts)
          .FirstRow.AddColumn(Function(c) c.InstrumentProviderID)
          .FirstRow.AddColumn(Function(c) c.RegionID)
          .FirstRow.AddColumn(Function(c) c.AssetClassID)
          .FirstRow.AddColumn(Function(c) c.StrategyID)
          .FirstRow.AddColumn(Function(c) c.TotalExpenseRatio)
          .FirstRow.AddColumn(Function(c) c.ISIN)
          .FirstRow.AddColumn(Function(c) c.InstrumentTypeID)
          .FirstRow.AddColumn(Function(c) c.IncomeTreatmentID)
          .FirstRow.AddColumn(Function(c) c.InvestableTypeID)
          .FirstRow.AddColumn(Function(c) c.MinimumInvestmentAmount)
          With .FirstRow.AddColumn("")
            With .Helpers.Button("", Singular.Web.ButtonMainStyle.Danger, Singular.Web.ButtonSize.Small, Singular.Web.FontAwesomeIcon.trash)
              .AddBinding(Singular.Web.KnockoutBindingString.click, "SoftDeleteInstrument($data)")
            End With
          End With
        End With
      End With
    End Using
  End Sub

  Protected Overrides Sub Render()
    MyBase.Render()
    RenderChildren()
  End Sub

End Class
