Imports ET.Lib.API.GlobalAPI
Imports ET.Lib.Investors.ReadOnly

Public Class TAUSynchronisationScheduleProgram
  Inherits Singular.Service.ScheduleProgramBase

  Public Enum TAUSyncJob
    InvestorDetails = 1
    FeeConfiguration = 2
  End Enum

  Public Sub New()
    MyBase.New(7, "TAU Synchronisation Schedule Program")
  End Sub

  Protected Overrides Function StartSchedule() As Boolean
    WriteProgress("TAU Synchronisation Schedule Program Started")
    Return True
  End Function

  Protected Overrides Function StopSchedule() As Boolean
    WriteProgress("TAU Synchronisation Schedule Program Stopped")
    Return True
  End Function

  Protected Overrides Sub TimeUp()

    SyncPrices()
    SyncInvestorDetails()
    UpdateFeeConfigurations()
  End Sub

  Private Sub SyncPrices()

    Dim sh As Singular.SaveHelper

    Try

      Dim IL = ET.Lib.Maintenance.InstrumentList.GetInstrumentList
      Dim GlobalInstrumentList = Instrument.GetInstruments(Nothing, IL)

      WriteProgress("Updating prices from TAU...")

      For Each GlobalInstrument In GlobalInstrumentList
        Dim i = IL.Where(Function(f) f.InstrumentCode.Trim.ToLower = GlobalInstrument.instrument.Trim.ToLower).FirstOrDefault
        If i IsNot Nothing Then
          i.SellPrice = GlobalInstrument.sell_price
          i.BuyPrice = GlobalInstrument.buy_price
        End If
      Next

      sh = IL.TrySave()
      If sh.Result = Singular.SaveHelper.ResultType.Error Then
        WriteProgress("Synchronisation Error: Could not update prices from TAU. " & Singular.Debug.RecurseExceptionMessage(sh.Error))
      End If

    Catch ex As Exception
      WriteProgress("Error synchronising prices data. " & Singular.Debug.RecurseExceptionMessage(ex))
    End Try

  End Sub

  Private Sub SyncInvestorDetails()

    Dim LastRunDate As Date = JobManager.GetLastRunTime(TAUSyncJob.InvestorDetails).JobDate.Date

    Try

      If LastRunDate = Date.MinValue Then
        LastRunDate = New Date(1900, 1, 1)
      End If

      If Now.Date > LastRunDate Then
        WriteProgress("Updating TAU Investor Details...")
        Person.PutPersons(LastRunDate)
        Person.PostInvestors()

        JobManager.MarkJobComplete(TAUSyncJob.InvestorDetails, Now)
        WriteProgress("Investor Details synchronisation was successful.")
      End If

    Catch ex As Exception
      WriteProgress("Error synchronising Investor Details data. " & Singular.Debug.RecurseExceptionMessage(ex))
    End Try

  End Sub

  Private Sub UpdateFeeConfigurations()

    Dim LastRunDate As Date = JobManager.GetLastRunTime(TAUSyncJob.FeeConfiguration).JobDate.Date

    Try

      If LastRunDate = Date.MinValue Then
        LastRunDate = New Date(1900, 1, 1)
      End If

      If Now.Date > LastRunDate Then
        WriteProgress("Updating TAU contract fee configuration...")
        Dim investorList = ROInvestorList.GetROInvestorListForTauUpdate(LastRunDate)
        Dim investorPortfolioList = ROPortfolioList.GetROPortfolioList()

        For Each i In investorList
          Dim description = i.FirstName.Substring(0, 1) + " " + i.Surname

          Dim SkipUpdate = False

          If i.RequiresInvestmentAdvice AndAlso Not i.IsInvestmentAdviceDocumentAuthorised Then
            SkipUpdate = True
          End If

          If Not SkipUpdate Then
            For Each p In investorPortfolioList.FilterList("InvestorID", i.InvestorID)
              Dim contractSummary = Contract.GetContractSummary(i.IDNo, p.PortfolioTypeID)

              If contractSummary IsNot Nothing Then
                Contract.PostFees(contractSummary.number, description, i.RequiresInvestmentAdvice)
              End If
            Next
          End If
        Next

        JobManager.MarkJobComplete(TAUSyncJob.FeeConfiguration, Now)
        WriteProgress("Contract fee configurations were updated successfully.")
      End If

    Catch ex As Exception
      WriteProgress("Error updating contract fee configurations. " & Singular.Debug.RecurseExceptionMessage(ex))
    End Try

  End Sub
End Class
