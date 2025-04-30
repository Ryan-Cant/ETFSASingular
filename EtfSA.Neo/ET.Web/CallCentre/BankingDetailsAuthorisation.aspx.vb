Imports ET.Lib.CallCentre
Imports ET.Lib.CallCentre.Documents
Imports ET.Lib.Investors
Imports System.Linq
Imports Singular.Web
Imports System.Windows.Forms
Imports ET.Lib
Imports ET.Lib.CommonData.Enums

Public Class BankingDetailsAuthorisation
  Inherits ETPageBase(Of BankingDetailsAuthorisationVM)

End Class

Public Class BankingDetailsAuthorisationVM
  Inherits ETViewModel(Of BankingDetailsAuthorisationVM)

  Public Property InvestorHistoryList As InvestorHistoryList
  Public Property ROInvestorList As ROInvestorList
  Public Property SelectedInvestor As Documents.ROInvestor

  Public Property InvestorList As InvestorList
  Public Property ViewInd As Boolean
  Public Property EditInd As Boolean
  Public Property ViewUnauthMsgInd As Boolean
  Public Property EnableAddBtnInd As Boolean

  <System.ComponentModel.DisplayName("Include Old")>
  Public Property IncludeOld As Boolean

  Public Property FilteredInvestorList As InvestorList
  'Public Property Document As Document

  Public Property SelectedHistory As Investor

  Public Property CurrentInvestor As Investor
  Public Property CurrentBankDetail As InvestorBankDetail

  <System.ComponentModel.DisplayName("ID No")>
  Public Property FindIDNo As String

  Public Property IDNo As String

  Private Shared ReadOnly ValidInvestorDocuments As New List(Of Integer)({Api.Models.Enums.DocumentType.BankStatement, Api.Models.Enums.DocumentType.DebitOrderAuthority, Api.Models.Enums.DocumentType.ProofOfBankingDetail})

  Public ReadOnly Property currentUserID As Integer
    Get
      Return Singular.Security.CurrentIdentity.UserID
    End Get
  End Property

  Public Property FetchInvestor As Integer
  Public Property TempDocument As Singular.Documents.TemporaryDocumentNotRequired = New Singular.Documents.TemporaryDocumentNotRequired

  Protected Overrides Sub Setup()
    MyBase.Setup()
    FilteredInvestorList = New InvestorList

    ClientDataProvider.AddDataSource("BankList", ET.Lib.CommonData.Lists.BankList, False)
    ClientDataProvider.AddDataSource("RODocumentTypeList", ET.Lib.CommonData.Lists.RODocumentTypeBankingList, False)
  End Sub

  Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
    MyBase.HandleCommand(Command, CommandArgs)

    Select Case Command
      Case "Save"
        With SelectedHistory.TrySave(GetType(ET.Lib.Investors.InvestorList))
          If .Success Then
            SelectedHistory = .SavedObject
            ROInvestorList = Documents.ROInvestorList.GetROInvestorList(SelectedHistory.IDNo, -1)
            EditInd = False
            AddMessage(Singular.Web.MessageType.Success, "Investor", "Investor saved Successfully")
          Else
            EditInd = False

            ROInvestorList = Documents.ROInvestorList.GetROInvestorList(SelectedHistory.IDNo, -1)
            SelectedHistory = Nothing
            AddMessage(Singular.Web.MessageType.Error, "Investor", "Record not saved : " + .ErrorText)
          End If
        End With

      Case "GetDocument"
        Dim DocInfo = Documents.RODocument.GetDocument(CommandArgs.ClientArgs)
        SendFile(DocInfo(0), DocInfo(1), True)

      Case "Refetch"
        InvestorList = Investors.InvestorList.GetInvestorListAll()

      Case "Exchange"
        ROInvestorList = ROInvestorList.GetROInvestorList(IDNo:=CommandArgs.ClientArgs)
      Case "Fetch"
        InvestorList = InvestorList.GetInvestorList(InvestorID:=CommandArgs.ClientArgs)
    End Select
  End Sub

  <Singular.Web.WebCallable>
  Public Shared Function FindInvestor(IDNo As String, IncludeOld As Boolean) As ROInvestorList
    Return ROInvestorList.GetROInvestorList(IDNo, -1, IncludeOld)
  End Function

  <Singular.Web.WebCallable>
  Public Shared Function GetInvestor(InvestorID As Integer) As Investor
    Dim investor As Investor = InvestorList.GetInvestorList(InvestorID).FirstOrDefault
    Return investor
  End Function

  <Singular.Web.WebCallable>
  Public Shared Function DeleteInvestorBankDetailDocument(ByVal InvestorBankDetailDocumentID As Integer, ByVal IDNo As String) As ROInvestorList

    Dim cmd = New Singular.CommandProc("CmdProcs.cmdDelDeleteInvestorBankDetailDocument", {"@InvestorBankDetailDocumentID"}, {InvestorBankDetailDocumentID})
    cmd.Execute()

    Dim mROInvestorList As ROInvestorList = Documents.ROInvestorList.GetROInvestorList(IDNo, -1)
    Return mROInvestorList
  End Function

  <Singular.Web.WebCallable>
  Public Shared Function SaveInvestorBankDetailDocument(ByVal InvestorBankDetailDocument As InvestorBankDetailDocument, ByVal Investor As ROInvestor) As Result
    Try

      Dim result = New Result

      If Investor.ThirdPartyInd Then
        If InvestorBankDetailDocument.DocumentTypeID <> Api.Models.Enums.DocumentType.ThirdPartyDebitOrderAuthority Then
          result.ErrorText = "Only 3rd party debit order authority documents can be uploaded for third parties"
          result.Success = False
          Return result
        End If
      ElseIf Not ValidInvestorDocuments.Contains(InvestorBankDetailDocument.DocumentTypeID) Then
        result.ErrorText = "Only bank statements, proof of banking details or debit order authority can be uploaded for investors"
        result.Success = False
        Return result
      End If

      If Singular.Misc.IsNullNothing(Investor.InvestorBankDetailID, True) Then
        Throw New NullReferenceException("InvestorBankDetailID cannot be null for new investor bank detail documents")
      End If

      Dim cmd = New Singular.CommandProc(
        "InsProcs.insInvestorBankDetailDocument",
        {"@InvestorBankDetailDocumentID", "@InvestorID", "@InvestorBankDetailID", "@DocumentID", "@DocumentTypeID", "@CreatedBy"},
        {0, Investor.InvestorID, Investor.InvestorBankDetailID, InvestorBankDetailDocument.DocumentID, InvestorBankDetailDocument.DocumentTypeID, Singular.Security.CurrentIdentity.UserID})

      cmd.FetchType = Singular.CommandProc.FetchTypes.None
      cmd.Execute()

      Dim mROInvestorList = ROInvestorList.GetROInvestorList(Investor.IDNo, -1)
      result.Data = mROInvestorList
      result.Success = True
      Return result

    Catch ex As Exception
      Return New Result(False, "errorid: " & WebError.LogError(ex))
    End Try

  End Function

  <Singular.Web.WebCallable>
  Public Shared Function Update(ByVal InvestorBankDetailDocumentID As Integer, AuthType As Integer, RejectReason As String, ByVal IDNo As String) As Singular.Web.Result

    Return New Singular.Web.Result(
  Function()

    Try

      If AuthType = Documents.AuthTypes.Rejected AndAlso Singular.Misc.IsNullNothingOrEmpty(RejectReason) Then
        Return New Singular.Web.Result(False, "Missing reject reason")
      Else

        'Update the document.
        Dim cProc As New Singular.CommandProc("CmdProcs.cmdUpdBankingDetailDocument", {"@InvestorBankDetailDocumentID", "@AuthType", "@RejectReason", "@UserID"},
        {InvestorBankDetailDocumentID, AuthType, RejectReason, Singular.Security.CurrentIdentity.UserID})
        cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow
        cProc = cProc.Execute

        Dim mROInvestorList = ET.Lib.CallCentre.Documents.ROInvestorList.GetROInvestorList(IDNo, -1)
        Return mROInvestorList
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