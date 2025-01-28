Imports ET.Lib.API.GlobalAPI
Imports ET.Lib.CommonData.Enums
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
        'UpdateFeeConfigurations()
        'SyncModelPortfolios()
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

                    If Not i.RequiresInvestmentAdvice OrElse i.IsInvestmentAdviceDocumentAuthorised Then
                        For Each p In (From ip In investorPortfolioList
                                       Where ip.InvestorID = i.InvestorID).ToList()
                            Dim contractSummary = Contract.GetContractSummary(i.IDNo, p.PortfolioTypeID)

                            If contractSummary IsNot Nothing Then
                                Dim description = i.FirstName.Substring(0, 1) + " " + i.Surname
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

    Private Sub SyncModelPortfolios()

        WriteProgress("Updating Model Portfolios...")

        Dim ModelPortfolios = ET.Lib.Maintenance.InstrumentList.GetInstrumentList(InvestableType.ModelPortfolio, IsTradeable:=True)

        For Each i In ModelPortfolios
            Dim UnderlyingInstruments = ET.Lib.Maintenance.ModelPortfolioInstrumentList.GetModelPortfolioInstrumentList(i.InstrumentID)
            Dim TAUModelPortfolio = Models.ModelPortfolio.ModelPortfolioModel.GetModelPortfolioModelAtDate(i.InstrumentName, Date.Now)

            If TAUModelPortfolio IsNot Nothing Then
                Dim TAUUnderlyingInstruments As List(Of String) = TAUModelPortfolio.instrument_selections.elements _
        .Select(Function(selection) GetInstrumentCode(selection.instrument.text)) _
        .ToList()

                If (TAUUnderlyingInstruments.Count > 0) Then
                    SyncModelPortfolioInstruments(TAUUnderlyingInstruments, UnderlyingInstruments, i.InstrumentID)
                Else
                    WriteProgress("TAU returned zero results for Model Portfolio with InstrumentID: " & i.InstrumentID.ToString())
                End If
            End If

        Next

        WriteProgress("Model Portfolios were updated successfully.")
    End Sub

    Private Sub SyncModelPortfolioInstruments(TAUUnderlyingInstruments As List(Of String), underlyingInstruments As ET.Lib.Maintenance.ModelPortfolioInstrumentList, instrumentID As Integer)

        ' Add instruments that are linked to the Model Portfolio at TAU, but not in our table
        For Each tauInstrumentCode In TAUUnderlyingInstruments
            If Not underlyingInstruments.Any(Function(c) c.InstrumentCode = tauInstrumentCode) Then
                Dim newInstrument As New ET.Lib.Maintenance.ModelPortfolioInstrument With {
          .InstrumentCode = tauInstrumentCode,
          .InstrumentID = instrumentID
        }

                underlyingInstruments.Add(newInstrument)
            End If
        Next

        ' Remove instruments that are in our table, but not linked to the Model Portfolio at TAU
        For Each underlyingInstrument In underlyingInstruments.ToList()
            If Not TAUUnderlyingInstruments.Contains(underlyingInstrument.InstrumentCode) Then
                underlyingInstruments.Remove(underlyingInstrument)
            End If
        Next

        With underlyingInstruments.TrySave()
            If Not .Success Then
                WriteProgress("ModelPortfolioInstruments list failed to save. " & .ErrorText)
            End If
        End With

    End Sub

    Private Function GetInstrumentCode(input As String) As String
        Dim StartIndex As Integer = input.IndexOf("(")
        Dim EndIndex As Integer = input.IndexOf(")")
        If StartIndex >= 0 AndAlso EndIndex > StartIndex Then
            Return input.Substring(StartIndex + 1, EndIndex - StartIndex - 1)
        End If
        Return String.Empty
    End Function
End Class
