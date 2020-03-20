

Public Class Test
  Inherits ETPageBase(Of TestVM)

End Class

Public Class TestVM
  Inherits ETViewModel(Of TestVM)


  Protected Overrides Sub Setup()

  End Sub

  <Singular.Web.WebCallable>
  Public Sub TestPriceImport()

    If Debugger.IsAttached Then

      Dim x As New EtfSA.Service.GlobalInstrumentScheduleProgram()
      'x.TestStartSchedule()
      x.TestTimeUp()

      'Dim sh As Singular.SaveHelper

      'Try

      '  Dim GlogalInstrumentList = ETLib.API.GlobalAPI.Instrument.GetInstruments
      '  Dim IL = ETLib.Maintenance.InstrumentList.GetInstrumentList
      '  For Each GlogalInstrument In GlogalInstrumentList
      '    Dim i = IL.Where(Function(f) f.InstrumentCode.Trim.ToLower = GlogalInstrument.instrument.Trim.ToLower).FirstOrDefault
      '    If i IsNot Nothing Then
      '      i.SellPrice = GlogalInstrument.sell_price
      '      i.BuyPrice = GlogalInstrument.buy_price
      '    End If
      '  Next
      '  sh = IL.TrySave()
      '  If sh.Result = Singular.SaveHelper.ResultType.Error Then
      '  End If
      'Catch ex As Exception

      'End Try

    End If

  End Sub

  <Singular.Web.WebCallable>
  Public Sub TestGlobalSchedule()

    If Debugger.IsAttached Then

      Dim x As New EtfSA.Service.GlobalScheduleProgram()
      'x.TestStartSchedule()
      x.TestTimeUp()

    End If
  End Sub

  <Singular.Web.WebCallable>
  Public Sub TestTradeRequestSchedule()

    If Debugger.IsAttached Then

      Dim x As New EtfSA.Service.TradeRequestScheduleProgram()
      'x.TestStartSchedule()
      x.TestTimeUp()

    End If
  End Sub

  <Singular.Web.WebCallable>
  Public Sub TestHyphenSchedule()
    If Debugger.IsAttached Then
      Dim x As New EtfSA.Service.HyphenScheduleProgram()
      x.TestTimeUp()
    End If
  End Sub

  <Singular.Web.WebCallable>
  Public Sub TestEmailSchedule()
    If Debugger.IsAttached Then

      Dim mc = New Singular.Emails.SingularMailSettings.MailCredential()
      mc.FriendlyFrom = Singular.SystemSettings.GetSystemSetting(Of ETLib.SystemSettings.CorrespondenceSettings).OutgoingMailUsername
      mc.FromAccount = Singular.SystemSettings.GetSystemSetting(Of ETLib.SystemSettings.CorrespondenceSettings).OutgoingMailUsername
      mc.FromPassword = Singular.SystemSettings.GetSystemSetting(Of ETLib.SystemSettings.CorrespondenceSettings).GetDecryptedOutgoingMailPassword
      mc.FromAddress = Singular.SystemSettings.GetSystemSetting(Of ETLib.SystemSettings.CorrespondenceSettings).OutgoingMailUsername
      mc.FromServer = Singular.SystemSettings.GetSystemSetting(Of ETLib.SystemSettings.CorrespondenceSettings).OutgoingMailServer

      Dim x As New EtfSA.Service.EmailScheduledProgram(mc)
      x.TestTimeUp()
    End If
  End Sub

End Class