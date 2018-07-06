Imports CSLib.CallCentre
Imports CSLib.CallCentre.Documents
Imports CSLib.Investors
Imports System.Linq
Imports Singular.Web
Imports System.Windows.Forms
Imports CSLib

Public Class BankingDetailsAuthorisation
    Inherits CSPageBase(Of BankingDetailsAuthorisationVM)

End Class

Public Class BankingDetailsAuthorisationVM
    Inherits CSViewModel(Of BankingDetailsAuthorisationVM)

    Public Property InvestorHistoryList As InvestorHistoryList
    Public Property ROInvestorList As ROInvestorList
    Public Property SelectedInvestor As Documents.ROInvestor

    Public Property InvestorList As InvestorList

    Public Property FilteredInvestorList As InvestorList
    Public Property Document As Document

    Public Property SelectedHistory As Investor

    Public Property CurrentInvestor As Investor
    Public Property CurrentBankDetail As InvestorBankDetail

    <System.ComponentModel.DisplayName("ID No")>
    Public Property FindIDNo As String

    Public Property FindInvestor As Integer

    Public Property FetchInvestor As Integer

    Protected Overrides Sub Setup()
        MyBase.Setup()
        FilteredInvestorList = New InvestorList

        InvestorList = InvestorList.GetInvestorListAll()
        For Each item As Investor In InvestorList
            Dim length As Integer = item.InvestorBankDetailList.Count
            If (length <> 0) Then
                If (IsNothing(item.InvestorBankDetailList.Last().BankDetailAuthorisedDate)) Then
                    FilteredInvestorList.Add(item)
                End If
            End If
        Next

        ClientDataProvider.AddDataSource("BankList", CSLib.CommonData.Lists.BankList, False)

    End Sub

    Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
        MyBase.HandleCommand(Command, CommandArgs)

        Select Case Command
            Case "GetDocument"
                Dim DocInfo = Documents.RODocument.GetDocument(CommandArgs.ClientArgs)
                SendFile(DocInfo(0), DocInfo(1), True)

            Case "Refetch"
                InvestorList = Investors.InvestorList.GetInvestorListAll()

            Case "Find"
                If (IsNothing(CommandArgs.ClientArgs)) Then
                    Setup()
                Else
                    FilteredInvestorList = InvestorList.GetInvestorList(IDNo:=CommandArgs.ClientArgs)
                    CurrentInvestor = Investor.GetInvestor(FilteredInvestorList(0).InvestorID)
                    CurrentBankDetail = CurrentInvestor.InvestorBankDetailList().Last()
                    If (IsNothing(FilteredInvestorList(0).InvestorBankDetailList.Last().BankDetailAuthorisedDate)) Then

                    Else
                        FilteredInvestorList = New InvestorList
                        CurrentInvestor = New Investor
                    End If
                End If

                    Case "Exchange"
                ROInvestorList = ROInvestorList.GetROInvestorList(IDNo:=CommandArgs.ClientArgs)
            Case "Fetch"
                InvestorList = InvestorList.GetInvestorList(InvestorID:=CommandArgs.ClientArgs)
        End Select
    End Sub

    <Singular.Web.WebCallable>
    Public Shared Function GetInvestor(InvestorID As Integer) As Investor
        Dim investor As Investor = InvestorList.GetInvestorList(InvestorID).FirstOrDefault
        Return investor
    End Function

    <Singular.Web.WebCallable>
    Public Shared Function StoreHistory(NewInvestorHistory As Investor) As Investor
        Dim investor As Investor = NewInvestorHistory
        Return (investor)
    End Function

    <Singular.Web.WebCallable>
    Public Shared Function CheckPending(InvestorID As Integer) As Singular.Web.Result
        Try
            Dim ih As InvestorHistory = InvestorHistoryList.GetInvestorHistoryList(InvestorID, 0).FirstOrDefault
            If Singular.Misc.IsNullNothing(ih) Then
                Return New Singular.Web.Result(True)
            End If
            Return New Singular.Web.Result(False, "There is already a change pending approval for this record")
        Catch ex As Exception
            Return New Singular.Web.Result(False, "ErrorID: " & Singular.Web.WebError.LogError(ex))
        End Try
    End Function

    <Singular.Web.WebCallable>
    Public Shared Function SaveInvestor(Currentinvestor As Investor) As Singular.Web.Result
        Try
            Dim saveResult = Currentinvestor.TrySave(GetType(InvestorList))
            If saveResult.Success Then
                Return New Singular.Web.Result(True)
            End If
            Return New Singular.Web.Result(False, saveResult.ErrorText)
        Catch ex As Exception
            Return New Singular.Web.Result(False, "ErrorID: " & Singular.Web.WebError.LogError(ex))
        End Try
    End Function


    Public Shared Function Update(InvestorDocumentID As Integer, AuthType As Integer, RejectReason As String, BranchCode As String, AccNo As String, BankID As Integer) As Singular.Web.Result

        Return New Singular.Web.Result(
      Function()

          Try
              'Dim RejectReason As String = ""
              'If AuthType = Documents.AuthTypes.Rejected Then
              '  For Each rejReason In CSLib.CommonData.Lists.RODocumentRejectionReasonList
              '    If rejReason.DocumentRejectionReasonID = DocumentRejectionReasonID Then
              '      RejectReason = rejReason.DocumentRejectionReason
              '      Exit For
              '    End If
              '  Next
              'End If
              If AuthType = Documents.AuthTypes.Rejected AndAlso Singular.Misc.IsNullNothingOrEmpty(RejectReason) Then
                  Return New Singular.Web.Result(False, "Missing reject reason")
              Else

                  'Update the document.
                  Dim cProc As New Singular.CommandProc(
              "UpdProcs.UpdROCallCentreInvestorDocumentList",
              {"@InvestorDocumentID", "@AuthType", "@RejectReason", "@UserID", "@BranchCode", "@AccountNo", "@BankID"},
              {InvestorDocumentID, AuthType, RejectReason, Singular.Security.CurrentIdentity.UserID, BranchCode, AccNo, BankID})
                  cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow

                  cProc = cProc.Execute

                  Return New Singular.Web.Result(True)
              End If
          Catch ex As Exception
              Return New Singular.Web.Result(False, "ErrorID: " & Singular.Web.WebError.LogError(ex))
          End Try

      End Function)

    End Function

    Public Function RefreshLock() As Singular.Web.Result
        Return New Singular.Web.Result(
     Sub()

         Dim cProc As New Singular.CommandProc("CmdProcs.cmdRefreshDocumentLocks", "@UserID", Singular.Security.CurrentIdentity.UserID)
         cProc.Execute()

     End Sub)
    End Function

End Class