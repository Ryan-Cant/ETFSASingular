Imports ET.Lib.CallCentre
Imports ET.Lib.CallCentre.Documents
Imports ET.Lib.Investors
Imports System.Linq
Imports Singular.Web
Imports System.Windows.Forms
Imports ET.Lib.CommonData.Enums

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
      "CmdProcs.cmdCheckEmailAddress",
      {"@EmailAddress", "@InvestorID"},
      {investor.EmailAddress, investor.InvestorID})
    cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow

    Dim result = cProc.Execute()

    If result.DataRow IsNot Nothing Then
      Return New Singular.Web.Result(False, "This email already exists in the system. Please use a unique email address.")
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

    Dim BankDocumentTypes As New List(Of Integer)

    For Each doc In [Enum].GetValues(GetType(ET.Lib.CommonData.Enums.BankingDocuments))
      BankDocumentTypes.Add(doc)
    Next

    'If an administrator adds a banking Document, this will be added to the RODocumentList initially. This would prevent the administrators from authorising the document.
    'As such, we add the document to the InvestorBankDetailDocumentList and then remove the document from the RODocumentList.
    'When this is saved, it will save the document to the correct table in the database.
    For Each investor As ROInvestor In ROInvestorList
      For i As Integer = investor.RODocumentList.Count - 1 To 0 Step -1
        If investor.RODocumentList(i).IsNew AndAlso investor.RODocumentList(i).DocumentTypeID <> 0 Then
          If BankDocumentTypes.Contains(investor.RODocumentList(i).DocumentTypeID) Then
            investor.InvestorBankDetailDocumentList.Add(New InvestorBankDetailDocument With {
                                                            .DocumentTypeID = investor.RODocumentList(i).DocumentTypeID,
                                                            .Document = investor.RODocumentList(i).Document,
                                                            .CreatedBy = investor.RODocumentList(i).CreatedBy,
                                                            .InvestorID = investor.RODocumentList(i).InvestorID,
                                                            .DocumentID = investor.RODocumentList(i).Document.DocumentID,
                                                            .InvestorBankDetailID = investor.InvestorBankDetailID}
                                                           )

            investor.RODocumentList.RemoveAt(i)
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

  Public Shared Function Update(InvestorDocumentID As Integer, AuthType As Integer, RejectReason As String, BranchCode As String, AccNo As String, BankID As Integer, CreatedBy As Integer) As Singular.Web.Result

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

          If AuthType = Documents.AuthTypes.Authorised AndAlso CreatedBy = ET.Lib.Security.ETWebSecurity.CurrentIdentity.UserID Then
            Return New Singular.Web.Result(False, "You can't authorize a document you added.")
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