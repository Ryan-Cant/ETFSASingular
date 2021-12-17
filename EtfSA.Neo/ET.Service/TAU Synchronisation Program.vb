Imports ET.Lib.API.GlobalAPI

Public Class TAUSynchronisationScheduleProgram
  Inherits Singular.Service.ScheduleProgramBase

  Public Enum TAUSyncJob
    Daily = 1
  End Enum

  Public Sub New()
    MyBase.New(7, "TAU Synchronisation Program")
  End Sub

  Protected Overrides Function StartSchedule() As Boolean
    WriteProgress("TAU Synchronisation Program")
    Return True
  End Function

  Protected Overrides Function StopSchedule() As Boolean
    WriteProgress("TAU Synchronisation Program")
    Return True
  End Function

  Protected Overrides Sub TimeUp()

    SyncPrices()
    SyncInvestorDetails()

  End Sub

  Private Sub SyncPrices()

    Dim sh As Singular.SaveHelper

    Try

      Dim IL = ET.Lib.Maintenance.InstrumentList.GetInstrumentList
      Dim GlogalInstrumentList = Instrument.GetInstruments(Nothing, IL)

      WriteProgress("Updating prices from TAU...")

      For Each GlogalInstrument In GlogalInstrumentList
        Dim i = IL.Where(Function(f) f.InstrumentCode.Trim.ToLower = GlogalInstrument.instrument.Trim.ToLower).FirstOrDefault
        If i IsNot Nothing Then
          i.SellPrice = GlogalInstrument.sell_price
          i.BuyPrice = GlogalInstrument.buy_price
        End If
      Next

      sh = IL.TrySave()
      If sh.Result = Singular.SaveHelper.ResultType.Error Then
        WriteProgress("Synchronisation Error: Could not update prices from TAU. " & Singular.Debug.RecurseExceptionMessage(sh.Error))
      End If

    Catch ex As Exception
      WriteProgress("Error synchronisating Prices data. " & Singular.Debug.RecurseExceptionMessage(ex))
    End Try

  End Sub

  Private Sub SyncInvestorDetails()

    Dim LastRunDate As Date = JobManager.GetLastRunTime(TAUSyncJob.Daily).JobDate.Date

    Try

      If LastRunDate = Date.MinValue Then
        LastRunDate = New Date(1900, 1, 1)
      End If

      If Now.Date > LastRunDate Then
        WriteProgress("Updating TAU Investor Details...")
        Person.PutPersons(LastRunDate)

        JobManager.MarkJobComplete(TAUSyncJob.Daily, Now)
        WriteProgress("Investor Details synchronisation was successful.")
      End If

    Catch ex As Exception
      WriteProgress("Error synchronisating Investor Details data. " & Singular.Debug.RecurseExceptionMessage(ex))
    End Try

  End Sub
End Class
