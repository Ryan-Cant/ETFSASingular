

Public Class Test
  Inherits CSPageBase(Of TestVM)

End Class

Public Class TestVM
  Inherits CSViewModel(Of TestVM)


  Protected Overrides Sub Setup()

  End Sub

  <Singular.Web.WebCallable>
  Public Sub TestPriceImport()

    If Debugger.IsAttached Then

      Dim sh As Singular.SaveHelper

      Try

        Dim GlogalInstrumentList = CSLib.API.GlobalAPI.Instrument.GetInstruments
        Dim IL = CSLib.Maintenance.InstrumentList.GetInstrumentList
        For Each GlogalInstrument In GlogalInstrumentList
          Dim i = IL.Where(Function(f) f.InstrumentCode.Trim.ToLower = GlogalInstrument.instrument.Trim.ToLower).FirstOrDefault
          If i IsNot Nothing Then
            i.SellPrice = GlogalInstrument.sell_price
            i.BuyPrice = GlogalInstrument.buy_price
          End If
        Next
        sh = IL.TrySave()
        If sh.Result = Singular.SaveHelper.ResultType.Error Then
        End If
      Catch ex As Exception

      End Try

    End If

  End Sub

  <Singular.Web.WebCallable>
  Public Sub TestGlobalSchedule()

    If Debugger.IsAttached Then

      Dim x As New CoreShares.Service.GlobalScheduleProgram()
      'x.TestStartSchedule()
      x.TestTimeUp()

    End If
  End Sub

  <Singular.Web.WebCallable>
  Public Sub TestTradeRequestSchedule()

    If Debugger.IsAttached Then

      Dim x As New CoreShares.Service.TradeRequestScheduleProgram()
      'x.TestStartSchedule()
      x.TestTimeUp()

    End If
  End Sub

  <Singular.Web.WebCallable>
  Public Sub TestHyphenSchedule()
    If Debugger.IsAttached Then
      Dim x As New CoreShares.Service.HyphenScheduleProgram()
      x.TestTimeUp()
    End If
  End Sub

End Class