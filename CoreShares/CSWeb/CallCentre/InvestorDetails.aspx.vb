Imports CSLib.CallCentre
Imports CSLib.CallCentre.Documents
Imports CSLib.Investors


Public Class InvestorDetails
    Inherits CSPageBase(Of InvestorDetailsVM)

End Class

Public Class InvestorDetailsVM
    Inherits CSViewModel(Of InvestorDetailsVM)

    Public Property ROInvestorList As ROInvestorList
    Public Property InvestorHistoryList As InvestorHistoryList
    Public Property SelectedInvestor As Documents.ROInvestor
    Public Property SelectedHistory As InvestorHistory

    <System.ComponentModel.DisplayName("ID No")>
    Public Property FindIDNo As String

    Protected Overrides Sub Setup()
        MyBase.Setup()

        InvestorHistoryList = InvestorHistoryList.GetInvestorHistoryList(Nothing)

        ROInvestorList = Documents.ROInvestorList.GetROInvestorList(Nothing)

        ClientDataProvider.AddDataSource("BankList", CSLib.CommonData.Lists.BankList, False)

    End Sub

    Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
        MyBase.HandleCommand(Command, CommandArgs)

        Select Case Command
            'Case "GetDocument"
            '    Dim DocInfo = Documents.RODocument.GetDocument(CommandArgs.ClientArgs)
            '    SendFile(DocInfo(0), DocInfo(1), True)

            Case "Refetch"
                InvestorHistoryList = InvestorHistoryList.GetInvestorHistoryList(Nothing)

            Case "Find"
                InvestorHistoryList = InvestorHistoryList.GetInvestorHistoryList(CommandArgs.ClientArgs)
        End Select
    End Sub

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