Imports ET.Lib.CallCentre
Imports ET.Lib.CallCentre.Documents
Imports ET.Lib.CommonData.Enums
Imports ET.Lib.Investors
Imports Singular.Web

Public Class DocumentAuthorisation
  Inherits ETPageBase(Of DocumentAuthorisationVM)

End Class

Public Class DocumentAuthorisationVM
  Inherits ETViewModel(Of DocumentAuthorisationVM)

  Public Property InvestorHistoryList As InvestorHistoryList
  Public Property ROInvestorList As ROInvestorList
  Public Property SelectedInvestor As Documents.ROInvestor

  Public Property InvestorList As InvestorList

  Public Property SelectedHistory As Investor

  <System.ComponentModel.DisplayName("ID No")>
  Public Property FindIDNo As String

  Public Property FindInvestor As Integer

  Public Property FetchInvestor As Integer

  Public Property UserIsInRollInd As Boolean

  Public ReadOnly Property CurrentUserID As Integer
    Get
      Return Singular.Security.CurrentIdentity.UserID
    End Get
  End Property

  Protected Overrides Sub Setup()
    MyBase.Setup()

    UserIsInRollInd = ET.Lib.Security.ETWebSecurity.CurrentIdentity.IsInRole("Maintenance.Document Upload")
    ROInvestorList = Documents.ROInvestorList.GetROInvestorList(Nothing)
    ClientDataProvider.AddDataSource("BankList", ET.Lib.CommonData.Lists.BankList, False)

  End Sub

  Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
    MyBase.HandleCommand(Command, CommandArgs)

    Select Case Command
      Case "GetDocument"
        Dim DocInfo = Documents.RODocument.GetDocument(CommandArgs.ClientArgs)
        SendFile(DocInfo(0), DocInfo(1), True)

      Case "Refetch"
        SelectedInvestor = Nothing    'fixes previous bug when reloading and refreshing
        ROInvestorList = Documents.ROInvestorList.GetROInvestorList(Nothing)

      Case "Find"
        If FindIDNo = "" Then
          FindIDNo = CommandArgs.ClientArgs
        End If
        ROInvestorList = Documents.ROInvestorList.GetROInvestorList(FindIDNo)

      Case "Exchange"
        ROInvestorList = ROInvestorList.GetROInvestorList(IDNo:=CommandArgs.ClientArgs)
      Case "Fetch"
        InvestorList = InvestorList.GetInvestorList(InvestorID:=CommandArgs.ClientArgs)
    End Select
  End Sub

  <Singular.Web.WebCallable>
  Public Shared Function GetInvestor(InvestorID As Integer) As Investor
    Dim investor As Investor = InvestorList.GetInvestorList(InvestorID).FirstOrDefault
    Dim ih As InvestorHistory = InvestorHistoryList.GetInvestorHistoryList(InvestorID, InvestorChangeStatus.OriginalRecord).FirstOrDefault
    Try
      If (Singular.Misc.IsNullNothing(ih, True)) Then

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
          .AddressLine3 = investor.AddressLine3
          .City = investor.City
          .Suburb = investor.Suburb
          .PostalCode = investor.PostalCode
          .EmailAddress = investor.EmailAddress
          .CellNo = investor.CellNo
          .UserIDChanged = Singular.Security.CurrentIdentity.UserID
          .CreateDateTime = DateTime.Now
          .ChangeStatus = InvestorChangeStatus.OriginalRecord
          .RequiresInvestmentAdvice = investor.RequiresInvestmentAdvice
          .UserName = investor.UserName
          .PassportCountryOfIssueID = investor.PassportCountryOfIssueID
          .CountryID = investor.CountryID
        End With

        InvHistoryList.Save()
      End If
    Catch ex As Exception
    End Try

    Return investor
  End Function

  <Singular.Web.WebCallable>
  Public Shared Function CheckDuplicate(NewInvestorHistory As Investor)
    Dim investor As Investor = NewInvestorHistory

    If Singular.Emails.ValidEmailAddress(investor.EmailAddress) = False Then
      Return New Singular.Web.Result(False, "Please provide a valid email address.")
    End If

    Dim cProc As New Singular.CommandProc(
      "CmdProcs.cmdCheckForDuplicates",
      {"@EmailAddress", "@IDNo", "@UserName", "@InvestorID"},
      {investor.EmailAddress, investor.IDNo, investor.UserName, investor.InvestorID})
    cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow

    Dim result = cProc.Execute()

    If result.DataRow IsNot Nothing Then
      Dim duplicateNumber = result.DataRow.Item(0).ToString
      Select Case duplicateNumber
        Case DuplicateType.EmailAddress
          Return New Singular.Web.Result(False, "This email already exists in the system. Please use a unique email address")
        Case DuplicateType.UserName
          Return New Singular.Web.Result(False, "This username already exists in the system. Please use a unique username")
        Case DuplicateType.IDNo
          Return New Singular.Web.Result(False, "This ID number already exists in the system. Please use a unique ID number")
        Case Else
          Return New Singular.Web.Result(False, "An issue occurred while checking for duplicate values. Please make sure the values entered is correct.")
      End Select
    Else
      Return New Singular.Web.Result(True)
    End If
  End Function

  <Singular.Web.WebCallable>
  Public Shared Function StoreHistory(NewInvestorHistory As Investor) As Investor
    Dim investor As Investor = NewInvestorHistory
    Dim InvHistoryList As InvestorHistoryList = New InvestorHistoryList
    Dim newInvHistory As InvestorHistory = InvHistoryList.AddNew

    Dim ih As InvestorHistory = InvestorHistoryList.GetInvestorHistoryList(InvestorChangeStatus.Pending, investor.InvestorID).FirstOrDefault
    Try
      If (Singular.Misc.IsNullNothing(ih, True)) Then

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
          .AddressLine3 = investor.AddressLine3
          .City = investor.City
          .Suburb = investor.Suburb
          .PostalCode = investor.PostalCode
          .EmailAddress = investor.EmailAddress
          .CellNo = investor.CellNo
          .UserIDChanged = Singular.Security.CurrentIdentity.UserID
          .CreateDateTime = DateTime.Now
          .ChangeStatus = InvestorChangeStatus.Pending
          .RequiresInvestmentAdvice = investor.RequiresInvestmentAdvice
          .IDTypeID = investor.IDTypeID
          .UserName = investor.UserName
          .PassportCountryOfIssueID = investor.PassportCountryOfIssueID
          .CountryID = investor.CountryID
        End With

        InvHistoryList.Save()
      End If
    Catch ex As Exception
    End Try
    Return (investor)
  End Function

  <Singular.Web.WebCallable>
  Public Shared Function CheckPending(InvestorID As Integer) As Singular.Web.Result
    Try
      Dim ih As InvestorHistory = InvestorHistoryList.GetInvestorHistoryList(InvestorChangeStatus.Pending, InvestorID).FirstOrDefault
      If Singular.Misc.IsNullNothing(ih) Then
        Return New Singular.Web.Result(True)
      End If
      Return New Singular.Web.Result(False, "There is already a change pending approval for this record")
    Catch ex As Exception
      Return New Singular.Web.Result(False, "ErrorID: " & Singular.Web.WebError.LogError(ex))
    End Try
  End Function

  <Singular.Web.WebCallable>
  Public Function CreateTAUProfile(InvestorID As Integer) As Singular.Web.Result
    Try
      Dim i As Investor = InvestorList.GetInvestorList(InvestorID).FirstOrDefault
      Return ET.Lib.Integration.InvestorIntegration.CheckInvestorPortfolios(i)
    Catch ex As Exception
      Return New Singular.Web.Result(False, "An error occurred while submitting investor to Wealthport. ErrorID: " & Singular.Web.WebError.LogError(ex))
    End Try
  End Function

  <Singular.Web.WebCallable>
  Public Shared Function SaveInvestorDocumentList(ROInvestorList As ROInvestorList) As Singular.Web.SaveResult
    Dim NewRecordInd = False

    Dim InvalidDocumentTypes As New List(Of Integer)

    For Each docType In ET.Lib.CommonData.Lists.RODocumentTypeBankingList
      InvalidDocumentTypes.Add(docType.DocumentTypeID)
    Next

    For Each investor As ROInvestor In ROInvestorList
      For Each document As RODocument In investor.RODocumentList
        If document.IsNew AndAlso document.DocumentTypeID <> 0 Then
          If InvalidDocumentTypes.Contains(document.DocumentTypeID) Then
            Return New Singular.Web.SaveResult(False) With {.ErrorText = "You cannot upload banking documents on this page. </br> To upload banking documents, please navigate to the <a href=./BankingDetailsAuthorisation.aspx>Banking Detail Authorisation</a> screen"}
          End If
          NewRecordInd = True
        End If
      Next
    Next

    If NewRecordInd Then
      ROInvestorList.CheckAllRules()
      Return New Singular.Web.SaveResult(ROInvestorList.TrySave())
    Else
      Return New Singular.Web.SaveResult(False)
    End If

  End Function

  Public Shared Function Update(InvestorDocumentID As Integer, AuthType As Integer, RejectReason As String, BranchCode As String, AccNo As String, BankID As Integer, CreatedBy As Integer, PreApprovedBy As Integer?) As Singular.Web.Result

    Return New Singular.Web.Result(
      Function()

        Try
          'Dim RejectReason As String = ""
          'If AuthType = Documents.AuthTypes.Rejected Then
          '  For Each rejReason In ET.Lib.CommonData.Lists.RODocumentRejectionReasonList
          '    If rejReason.DocumentRejectionReasonID = DocumentRejectionReasonID Then
          '      RejectReason = rejReason.DocumentRejectionReason
          '      Exit For
          '    End If
          '  Next
          'End If

          If AuthType = Documents.AuthTypes.Authorised Then
            If CreatedBy = ET.Lib.Security.ETWebSecurity.CurrentIdentity.UserID Then
              Return New Singular.Web.Result(False, "You can't authorize a document you added.")
            End If
            If PreApprovedBy = ET.Lib.Security.ETWebSecurity.CurrentIdentity.UserID Then
              Return New Singular.Web.Result(False, "You can't authorize a document you pre-authorised.")
            End If
          End If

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