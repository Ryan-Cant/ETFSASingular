Imports ET.Lib.CallCentre
Imports ET.Lib.CallCentre.Documents
Imports ET.Lib.Investors
Imports ET.Lib.CommonData.Enums

Public Class InvestorDetails
  Inherits ETPageBase(Of InvestorDetailsVM)

End Class

Public Class InvestorDetailsVM
  Inherits ETViewModel(Of InvestorDetailsVM)

  Public Property ROInvestorList As ROInvestorList
  Public Property InvestorHistoryList As InvestorHistoryList
  Public Property SelectedInvestor As Documents.ROInvestor
  Public Property SelectedHistory As InvestorHistory
  Public Property CurrentInvestor As Investor

  Public Property InvestorInfoHistory As InvestorHistoryInfo

  <System.ComponentModel.DisplayName("ID No")>
  Public Property FindIDNo As String

  Protected Overrides Sub Setup()
    MyBase.Setup()

    InvestorHistoryList = InvestorHistoryList.NewInvestorHistoryList()
    InvestorInfoHistory = New ET.Lib.CallCentre.InvestorHistoryInfo()
    'Dim Investor = ET.Lib.Investors.Investor.GetInvestor(InvestorHistory.InvestorID)
    ClientDataProvider.AddDataSource("BankList", ET.Lib.CommonData.Lists.BankList, False)
    ClientDataProvider.AddDataSource(Of Api.Models.Enums.IDType)(Singular.DataAnnotations.DropDownWeb.SourceType.None)

  End Sub

  Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
    MyBase.HandleCommand(Command, CommandArgs)

    Select Case Command
            'Case "GetDocument"
            '    Dim DocInfo = Documents.RODocument.GetDocument(CommandArgs.ClientArgs)
            '    SendFile(DocInfo(0), DocInfo(1), True)

      Case "Refetch"
        InvestorHistoryList = InvestorHistoryList.GetInvestorHistoryList(InvestorChangeStatus.Pending)

      Case "Find"
        InvestorHistoryList = InvestorHistoryList.GetInvestorHistoryList(IDNo:=CommandArgs.ClientArgs, Authorised:=False)
    End Select
  End Sub

  <Singular.Web.WebCallable>
  Public Sub Reload()
    InvestorHistoryList = InvestorHistoryList.GetInvestorHistoryList(InvestorChangeStatus.Pending)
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
  Public Shared Function AuthoriseChange(InvestorHistory As InvestorHistory, AuthoriseOrReject As Integer) As Singular.Web.Result
    With InvestorHistory
      .UserIDAuthorised = Singular.Security.CurrentIdentity.UserID
      .AuthDateTime = DateTime.Now
      .ChangeStatus = AuthoriseOrReject
    End With
    Dim Investor = ET.Lib.Investors.Investor.GetInvestor(InvestorHistory.InvestorID)

    If Investor.UserName <> InvestorHistory.UserName AndAlso Not Singular.Security.HasAccess("Maintenance.Authorise Username Changes") Then
      Return New Singular.Web.Result(False, "You do not have permission to authorise a user name change.")
    End If

    With Investor
      .FirstName = InvestorHistory.FirstName
      .Surname = InvestorHistory.Surname
      .IDNo = InvestorHistory.IDNo
      .Title = InvestorHistory.Title
      .TaxNumber = InvestorHistory.TaxNumber
      .ProvinceID = InvestorHistory.ProvinceID
      .AddressLine1 = InvestorHistory.AddressLine1
      .AddressLine2 = InvestorHistory.AddressLine2
      .AddressLine3 = InvestorHistory.AddressLine3
      .City = InvestorHistory.City
      .Suburb = InvestorHistory.Suburb
      .PostalCode = InvestorHistory.PostalCode
      .CellNo = InvestorHistory.CellNo
      .EmailAddress = InvestorHistory.EmailAddress
      .RequiresInvestmentAdvice = InvestorHistory.RequiresInvestmentAdvice
      .IDTypeID = InvestorHistory.IDTypeID
      .UserName = InvestorHistory.UserName
    End With
    Dim SaveHelper = Investor.TrySave(GetType(InvestorList))
    If SaveHelper.Success Then
      Dim HistorySaveHelper = InvestorHistory.TrySave(GetType(InvestorHistoryList))
      If Not HistorySaveHelper.Success Then
        Singular.Web.WebError.LogError(IIf(HistorySaveHelper.Error Is Nothing, New Exception("Investor HistoryList Error"), HistorySaveHelper.Error), "InvestorDetails.aspx", HistorySaveHelper.ErrorText)
        Return New Singular.Web.Result(False, HistorySaveHelper.ErrorText)
      End If
    Else
      Singular.Web.WebError.LogError(IIf(SaveHelper.Error Is Nothing, New Exception("Invalid Investor"), SaveHelper.Error), "InvestorDetails.aspx", SaveHelper.ErrorText)
      Return New Singular.Web.Result(False, SaveHelper.ErrorText)
    End If

    Return New Singular.Web.Result(True)
  End Function

  Public Function RefreshLock() As Singular.Web.Result
    Return New Singular.Web.Result(
Sub()

  Dim cProc As New Singular.CommandProc("CmdProcs.cmdRefreshDocumentLocks", "@UserID", Singular.Security.CurrentIdentity.UserID)
  cProc.Execute()

End Sub)
  End Function

  <Singular.Web.WebCallable>
  Public Shared Function GetSelectedInvestorData(InvestorID As Integer) As Investor
    Return ET.Lib.Investors.Investor.GetInvestor(InvestorID)
  End Function

  'Public Class InvestorInfo
  '  Public Property SelectedHistory As InvestorHistory
  '  Public Property CurrentInvestor As Investor
  'End Class

End Class