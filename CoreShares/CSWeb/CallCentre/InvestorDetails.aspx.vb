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

    InvestorHistoryList = InvestorHistoryList.NewInvestorHistoryList()

    ClientDataProvider.AddDataSource("BankList", CSLib.CommonData.Lists.BankList, False)

  End Sub

  Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
    MyBase.HandleCommand(Command, CommandArgs)

    Select Case Command
            'Case "GetDocument"
            '    Dim DocInfo = Documents.RODocument.GetDocument(CommandArgs.ClientArgs)
            '    SendFile(DocInfo(0), DocInfo(1), True)

      Case "Refetch"
        InvestorHistoryList = InvestorHistoryList.GetInvestorHistoryList(-1, 0)

      Case "Find"
        InvestorHistoryList = InvestorHistoryList.GetInvestorHistoryList(IDNo:=CommandArgs.ClientArgs, Authorised:=False)
    End Select
  End Sub

  <Singular.Web.WebCallable>
  Public Sub Reload()
    InvestorHistoryList = InvestorHistoryList.GetInvestorHistoryList(-1, 0)
  End Sub

  <Singular.Web.WebCallable>
  Public Shared Function CheckUserID(UserIDChanged As Integer) As Singular.Web.Result
    Try
      If (UserIDChanged = Singular.Security.CurrentIdentity.UserID) = False Then
        Return New Singular.Web.Result(True)
      End If
      Return New Singular.Web.Result(False, "Changes cannot be authorised by the same user that created the change")
    Catch ex As Exception
      Return New Singular.Web.Result(False, "ErrorID: " & Singular.Web.WebError.LogError(ex))
    End Try
  End Function

  <Singular.Web.WebCallable>
  Public Shared Function AuthoriseChange(InvestorHistory As InvestorHistory, AuthoriseOrReject As Integer) As InvestorHistoryList
    With InvestorHistory
      .UserIDAuthorised = Singular.Security.CurrentIdentity.UserID
      .AuthDateTime = DateTime.Now
      .ChangeStatus = AuthoriseOrReject
    End With
    Dim Investor = CSLib.Investors.Investor.GetInvestor(InvestorHistory.InvestorID)
    With Investor
      .FirstName = InvestorHistory.FirstName
      .Surname = InvestorHistory.Surname
      .IDNo = InvestorHistory.IDNo
      .Title = InvestorHistory.Title
      .TaxNumber = InvestorHistory.TaxNumber
      .ProvinceID = InvestorHistory.ProvinceID
      .AddressLine1 = InvestorHistory.AddressLine1
      .AddressLine2 = InvestorHistory.AddressLine2
      .City = InvestorHistory.City
      .Suburb = InvestorHistory.Suburb
      .PostalCode = InvestorHistory.PostalCode
    End With
    Dim SaveHelper = Investor.TrySave(GetType(InvestorList))
    If SaveHelper.Success Then
      Dim HistorySaveHelper = InvestorHistory.TrySave(GetType(InvestorHistoryList))
      If Not HistorySaveHelper.Success Then
        Singular.Web.WebError.LogError(IIf(HistorySaveHelper.Error Is Nothing, New Exception("Investor HistoryList Error"), HistorySaveHelper.Error), "InvestorDetails.aspx", HistorySaveHelper.ErrorText)
        Throw New Exception(HistorySaveHelper.ErrorText)
      End If
    Else
      Singular.Web.WebError.LogError(IIf(SaveHelper.Error Is Nothing, New Exception("Invalid Investor"), SaveHelper.Error), "InvestorDetails.aspx", SaveHelper.ErrorText)
      Throw New Exception(SaveHelper.ErrorText)
    End If

    Return InvestorHistoryList.GetInvestorHistoryList(-1, 0)

  End Function

  <Singular.Web.WebCallable>
  Public Shared Sub UpdateInvestor(InvestorHistory As InvestorHistory)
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

      OldInvestor.TrySave(GetType(InvestorList))
    Catch ex As Exception

    End Try
  End Sub


  Public Function RefreshLock() As Singular.Web.Result
    Return New Singular.Web.Result(
Sub()

  Dim cProc As New Singular.CommandProc("CmdProcs.cmdRefreshDocumentLocks", "@UserID", Singular.Security.CurrentIdentity.UserID)
  cProc.Execute()

End Sub)
  End Function


End Class