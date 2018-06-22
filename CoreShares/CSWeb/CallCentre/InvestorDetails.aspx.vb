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

        InvestorHistoryList = InvestorHistoryList.GetInvestorHistoryList()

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
                InvestorHistoryList = InvestorHistoryList.GetInvestorHistoryList()

            Case "Find"
                InvestorHistoryList = InvestorHistoryList.GetInvestorHistoryList(IDNo:=CommandArgs.ClientArgs)
        End Select
    End Sub

    <Singular.Web.WebCallable>
    Public Shared Function CheckUserID(InvestorID As Integer, UserIDChanged As Integer) As Singular.Web.Result
        Try
            If UserIDChanged = Singular.Security.CurrentIdentity.UserID = False Then
                Return New Singular.Web.Result(True)
            End If
            Return New Singular.Web.Result(False, "Changes cannot be authorised by the same user that created the change")
        Catch ex As Exception
            Return New Singular.Web.Result(False, "ErrorID: " & Singular.Web.WebError.LogError(ex))
        End Try
    End Function

    Public Shared Function UpdateInvestorHistory(InvestorHistory As InvestorHistory, AuthoriseOrReject As Integer)
        Dim InvestorH As InvestorHistory = InvestorHistory

        Try
            With InvestorHistory
                .UserIDAuthorised = Singular.Security.CurrentIdentity.UserID
                .AuthDateTime = DateTime.Now
                .ChangeStatus = AuthoriseOrReject
            End With
            InvestorHistory.Save()
        Catch ex As Exception

        End Try
    End Function

    Public Shared Function UpdateInvestor(InvestorHistory As InvestorHistory)
        Dim InvestorH As InvestorHistory = InvestorHistory
        Dim OldInvestor As Investor = InvestorList.GetInvestorList(InvestorHistory.InvestorID).FirstOrDefault

        Try
            With OldInvestor
                .FirstName = InvestorH.FirstName
                .Surname = InvestorH.Surname
                .IDNo = InvestorH.IDNo
                .Title = InvestorH.Title
                .TaxNumber = InvestorH.TaxNumber
                .ProvinceID = InvestorH.ProvinceID
                .AddressLine1 = InvestorH.AddressLine1
                .AddressLine2 = InvestorH.AddressLine2
                .City = InvestorH.City
                .Suburb = InvestorH.Suburb
                .PostalCode = InvestorH.PostalCode
            End With

            OldInvestor.Save()
        Catch ex As Exception

        End Try
    End Function

    Public Shared Function UpdateInvestor(InvestorDocumentID As Integer, AuthType As Integer, RejectReason As String, BranchCode As String, AccNo As String, BankID As Integer) As Singular.Web.Result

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