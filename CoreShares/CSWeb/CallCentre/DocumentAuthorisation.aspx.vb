Imports CSLib.CallCentre
Imports CSLib.CallCentre.Documents
Imports CSLib.Investors
Imports System.Linq
Imports Singular.Web
Public Class DocumentAuthorisation
  Inherits CSPageBase(Of DocumentAuthorisationVM)

End Class

Public Class DocumentAuthorisationVM
  Inherits CSViewModel(Of DocumentAuthorisationVM)

    Public Property InvestorHistoryList As InvestorHistoryList
    Public Property ROInvestorList As ROInvestorList
    Public Property SelectedInvestor As Documents.ROInvestor

    Public Property InvestorList As InvestorList

    Public Property SelectedHistory As Investor

    <System.ComponentModel.DisplayName("ID No")>
    Public Property FindIDNo As String

    Public Property FindInvestor As Integer

    Public Property FetchInvestor As Integer

    Protected Overrides Sub Setup()
    MyBase.Setup()


    ROInvestorList = Documents.ROInvestorList.GetROInvestorList(Nothing)

    ClientDataProvider.AddDataSource("BankList", CSLib.CommonData.Lists.BankList, False)

  End Sub

  Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
    MyBase.HandleCommand(Command, CommandArgs)

    Select Case Command
      Case "GetDocument"
        Dim DocInfo = Documents.RODocument.GetDocument(CommandArgs.ClientArgs)
        SendFile(DocInfo(0), DocInfo(1), True)

      Case "Refetch"
        ROInvestorList = Documents.ROInvestorList.GetROInvestorList(Nothing)

      Case "Find"
                ROInvestorList = Documents.ROInvestorList.GetROInvestorList(CommandArgs.ClientArgs)

            Case "Exchange"
                ROInvestorList = ROInvestorList.GetROInvestorList(IDNo:=CommandArgs.ClientArgs)
            Case "Fetch"
                InvestorList = InvestorList.GetInvestorList(InvestorID:=CommandArgs.ClientArgs)
        End Select
  End Sub

    <Singular.Web.WebCallable>
    Public Shared Function GetInvestor(InvestorID As Integer) As Investor
        Dim investor As Investor = InvestorList.GetInvestorList(InvestorID).FirstOrDefault
        Dim InvHistoryList As InvestorHistoryList = New InvestorHistoryList
        Dim newInvHistory As InvestorHistory = InvHistoryList.AddNew



        With newInvHistory
            .InvestorID = investor.InvestorID
            .FirstName = investor.FirstName
            .Surname = investor.Surname
            .IDNo = investor.IDNo
            .Title = investor.Title
            .TaxNumber = investor.TaxNumber
            .ProvinceID = investor.ProvinceID
            .AddressLine1 = investor.AddressLine1
            .AddressLine2 = investor.AddressLine2
            .City = investor.City
            .Suburb = investor.Suburb
            .PostalCode = investor.PostalCode
            .UserIDChanged = investor.UserID
            .CreateDateTime = DateTime.Now
            .ChangeStatus = 0
        End With



        InvHistoryList.Save()
        Return investor
    End Function

    Public Shared Function StoreHistory(NewInvestorHistory As Investor) As Investor
        'Dim investor As InvestorHistory = NewInvestorHistory
        'Dim InvHistoryList As InvestorHistoryList = New InvestorHistoryList
        'InvHistoryList.Add(NewInvestorHistory)

        'With newInvHistory
        '    .InvestorID = Investor.InvestorID
        '    .FirstName = Investor.FirstName
        '    .Surname = Investor.Surname
        '    .IDNo = Investor.IDNo
        '    .Title = Investor.Title
        '    .TaxNumber = Investor.TaxNumber
        '    .ProvinceID = Investor.ProvinceID
        '    .AddressLine1 = Investor.AddressLine1
        '    .AddressLine2 = Investor.AddressLine2
        '    .City = Investor.City
        '    .Suburb = Investor.Suburb
        '    .PostalCode = Investor.PostalCode
        '    .UserIDChanged = Investor.UserID
        '    .CreateDateTime = DateTime.Now
        '    .ChangeStatus = 0
        'End With

        Dim investor As Investor = NewInvestorHistory
        Dim InvHistoryList As InvestorHistoryList = New InvestorHistoryList
        Dim newInvHistory As InvestorHistory = InvHistoryList.AddNew

        With newInvHistory
            .InvestorID = investor.InvestorID
            .FirstName = investor.FirstName
            .Surname = investor.Surname
            .IDNo = investor.IDNo
            .Title = investor.Title
            .TaxNumber = investor.TaxNumber
            .ProvinceID = investor.ProvinceID
            .AddressLine1 = investor.AddressLine1
            .AddressLine2 = investor.AddressLine2
            .City = investor.City
            .Suburb = investor.Suburb
            .PostalCode = investor.PostalCode
            .UserIDChanged = investor.UserID
            .CreateDateTime = DateTime.Now
            .ChangeStatus = 0
        End With

        InvHistoryList.Save()
    End Function

    'Public Shared Function StoreHistory() As InvestorHistory
    '    Return InvestorHistory.InsInvestorHistoryList().FirstOrDefault
    'End Function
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