Public Class TradeRequestScheduleProgram
  Inherits Singular.Service.ScheduleProgramBase

  Public Sub New()
    MyBase.New(8, "Trade Request Program")
  End Sub

  Protected Overrides Function StartSchedule() As Boolean
    WriteProgress("Trade Request Program Started")
    Return True
  End Function

  Protected Overrides Function StopSchedule() As Boolean
    WriteProgress("Trade Request Program Stopped")
    Return True
  End Function

  Protected Overrides Sub TimeUp()

    Try

      Dim LinksUpdated As Integer = 0
      Dim PendingTrades = ET.Lib.Trades.ROTradeRequestList.GetROTradeRequestListALL(True)
      Dim links = (From pt In PendingTrades
                   Where Not String.IsNullOrEmpty(pt.self_link)
                   Group By pt.self_link, pt.PortfolioID, pt.TradeTypeID Into Group
                   Select self_link, PortfolioID, TradeTypeID).ToList

      For Each link In links
        Dim amt As Decimal = 0
        Try

          Dim cmd2 As Singular.CommandProc = Nothing
          Select Case ET.Lib.API.GlobalAPI.Contributions.PendingDirectDebitTradeDone(link.self_link, amt, link.TradeTypeID)
            Case ET.Lib.API.GlobalAPI.Contributions.instruction_state.Done
              Dim cmd As New Singular.CommandProc("[CmdProcs].[cmdUpdTradeLinks]")
              cmd.Parameters.AddWithValue("@PortfolioID", link.PortfolioID)
              cmd.Parameters.AddWithValue("@self_link", link.self_link)
              cmd.CommandType = CommandType.StoredProcedure
              cmd.FetchType = Singular.CommandProc.FetchTypes.DataRow
              cmd2 = cmd.Execute()

              If IsNothing(cmd2) OrElse Singular.Misc.IsNullNothingOrEmpty(cmd2.DataRow(0)) Then
                WriteProgress("Pending Trade link update command failed: " & link.self_link)
              Else
                LinksUpdated += 1
              End If
            Case ET.Lib.API.GlobalAPI.Contributions.instruction_state.Failed
              Dim cmd As New Singular.CommandProc("[CmdProcs].[cmdUpdTradeLinks]")
              cmd.Parameters.AddWithValue("@PortfolioID", link.PortfolioID)
              cmd.Parameters.AddWithValue("@self_link", link.self_link)
              cmd.Parameters.AddWithValue("@FailedReason", "Failed")
              cmd.FetchType = Singular.CommandProc.FetchTypes.DataRow
              cmd2 = cmd.Execute()

              If IsNothing(cmd2) OrElse Singular.Misc.IsNullNothingOrEmpty(cmd2.DataRow(0)) Then
                WriteProgress("Pending Trade link update command failed: " & link.self_link)
              Else
                LinksUpdated += 1
              End If
            Case ET.Lib.API.GlobalAPI.Contributions.instruction_state.Cancelled
              Dim cmd As New Singular.CommandProc("[CmdProcs].[cmdUpdTradeLinks]")
              cmd.Parameters.AddWithValue("@PortfolioID", link.PortfolioID)
              cmd.Parameters.AddWithValue("@self_link", link.self_link)
              cmd.Parameters.AddWithValue("@FailedReason", "Cancelled")
              cmd.FetchType = Singular.CommandProc.FetchTypes.DataRow
              cmd2 = cmd.Execute()

              If IsNothing(cmd2) OrElse Singular.Misc.IsNullNothingOrEmpty(cmd2.DataRow(0)) Then
                WriteProgress("Pending Trade link update command failed: " & link.self_link)
              Else
                LinksUpdated += 1
              End If
            Case ET.Lib.API.GlobalAPI.Contributions.instruction_state.LinkNotFound
              If amt = 0 Then
                WriteProgress("Pending Trade link not found at Global: " & link.self_link)
              End If
          End Select
        Catch ex As Exception
          WriteProgress("Error updating Trade Link: (" & link.self_link & ") - " & Singular.Debug.RecurseExceptionMessage(ex))
        End Try
      Next

      WriteProgress(LinksUpdated & " Trade Requests Updated")

    Catch ex As Exception
      WriteProgress("Error updating Trade Links " & Singular.Debug.RecurseExceptionMessage(ex))

    End Try

  End Sub

End Class
