Imports CSLib.HyphenVerification

Public Class GlobalInstrumentScheduleProgram
  Inherits Singular.Service.ScheduleProgramBase

  Public Sub New()
    MyBase.New(6, "Global Instrument Program")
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

    Dim GlogalInstrumentList = CSLib.API.GlobalAPI.Instrument.GetInstruments
    Dim IL = CSLib.Maintenance.InstrumentList.GetInstrumentList
    For Each GlogalInstrument In GlogalInstrumentList
      Dim i = IL.Where(Function(f) f.InstrumentCode = GlogalInstrument.instrument).FirstOrDefault
      If i IsNot Nothing Then
        'i.sell_price = GlogalInstrument.sell_price
        'i.buy_price = GlogalInstrument.buy_price
      End If
    Next
    IL.TrySave()

  End Sub

End Class
