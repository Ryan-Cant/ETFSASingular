Imports CSLib.HyphenVerification

Public Class GlobalInstrumentScheduleProgram
  Inherits Singular.Service.ScheduleProgramBase

  Public Sub New()
    MyBase.New(7, "Global Instrument Program")
  End Sub

  Protected Overrides Function StartSchedule() As Boolean
    WriteProgress("Global Instrument Program Started")
    Return True
  End Function

  Protected Overrides Function StopSchedule() As Boolean
    WriteProgress("Global Instrument Program Stopped")
    Return True
  End Function

  Protected Overrides Sub TimeUp()

    Dim sh As Singular.SaveHelper
    Try

      Dim GlogalInstrumentList = CSLib.API.GlobalAPI.Instrument.GetInstruments
      Dim IL = CSLib.Maintenance.InstrumentList.GetInstrumentList
      For Each GlogalInstrument In GlogalInstrumentList
        Dim i = IL.Where(Function(f) f.InstrumentCode = GlogalInstrument.instrument).FirstOrDefault
        If i IsNot Nothing Then
          i.SellPrice = GlogalInstrument.sell_price
          i.BuyPrice = GlogalInstrument.buy_price
        End If
      Next
      sh = IL.TrySave()
      If sh.Result = Singular.SaveHelper.ResultType.Error Then
        WriteProgress("Error updating prices from Global. " & Singular.Debug.RecurseExceptionMessage(sh.Error))
      End If
    Catch ex As Exception
      WriteProgress("Error updating prices from Global. " & Singular.Debug.RecurseExceptionMessage(ex))

    End Try

  End Sub

End Class
