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
  Public Property ViewInd As Boolean
  Public Property EditInd As Boolean
  Public Property ViewColumnInd As Boolean
  Public Property ViewUnauthMsgInd As Boolean
  Public Property EnableAddBtnInd As Boolean

    Public Property FilteredInvestorList As InvestorList
    Public Property Document As Document

    Public Property SelectedHistory As Investor
    
  Public Property CurrentInvestor As Investor
    Public Property CurrentBankDetail As InvestorBankDetail

  <System.ComponentModel.DisplayName("ID No")>
  Public Property FindIDNo As String

  Public Property IDNo As String

  Public Property FindInvestor As Integer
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

    'InvestorList = InvestorList.GetInvestorListAll()
    'For Each item As Investor In InvestorList
    '    Dim length As Integer = item.InvestorBankDetailList.Count
    '    If (length <> 0) Then
    '        If (IsNothing(item.InvestorBankDetailList.Last().BankDetailAuthorisedDate)) Then
    '            FilteredInvestorList.Add(item)
    '        End If
    '    End If
    'Next

        ClientDataProvider.AddDataSource("BankList", CSLib.CommonData.Lists.BankList, False)

    End Sub

    Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
        MyBase.HandleCommand(Command, CommandArgs)

    Select Case Command
      Case "Save"
        With SelectedHistory.TrySave(GetType(CSLib.Investors.InvestorList))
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

      Case "Find"

        ROInvestorList = Documents.ROInvestorList.GetROInvestorList(CommandArgs.ClientArgs, -1)
        If Not IsNothing(ROInvestorList.FirstOrDefault) Then

          IDNo = ROInvestorList.FirstOrDefault.IDNo
        End If
        '      If (IsNothing(CommandArgs.ClientArgs)) Then
        '          Setup()
        '      Else
        'FilteredInvestorList = InvestorList.GetInvestorList(IDNo:=CommandArgs.ClientArgs)
        '          CurrentInvestor = Investor.GetInvestor(FilteredInvestorList(0).InvestorID)
        '          CurrentBankDetail = CurrentInvestor.InvestorBankDetailList().Last()
        '          If (IsNothing(FilteredInvestorList(0).InvestorBankDetailList.Last().BankDetailAuthorisedDate)) Then

        '          Else
        '              FilteredInvestorList = New InvestorList
        '              CurrentInvestor = New Investor
        '          End If
        'End If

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
  Public Shared Function DeleteInvestorBankDetailDocument(ByVal InvestorBankDetailDocumentID As Integer, ByVal IDNo As String) As ROInvestorList

    Dim cmd = New Singular.CommandProc("CmdProcs.cmdDelDeleteInvestorBankDetailDocument", {"@InvestorBankDetailDocumentID"}, {InvestorBankDetailDocumentID})
    cmd.Execute()

    Dim mROInvestorList As ROInvestorList = Documents.ROInvestorList.GetROInvestorList(IDNo, -1)
    Return mROInvestorList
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
  Public Shared Function SaveInvestor(ByVal mROInvestor As ROInvestor) As Singular.Web.Result
    Return New Singular.Web.Result(Function()

                                     Try


                                       Dim InvestorBankDetailDocument As InvestorBankDetailDocument = mROInvestor.InvestorBankDetailDocumentList.FirstOrDefault

                                         Dim cmd = New Singular.CommandProc("CmdProcs.cmdinsInvestorBankDetailDocument", {"@investorID", "@DocumentID", "@DocumentTypeID", "@CreatedBy"}, {mROInvestor.InvestorID, InvestorBankDetailDocument.DocumentID, InvestorBankDetailDocument.DocumentTypeID, Singular.Security.CurrentIdentity.UserID})
                                         cmd.FetchType = Singular.CommandProc.FetchTypes.None
                                         cmd.Execute()

                                         Dim mROInvestorList = CSLib.CallCentre.Documents.ROInvestorList.GetROInvestorList(mROInvestor.IDNo, -1)

                                         Return mROInvestorList
                                     


                                       '    Dim CProc As New Singular.CommandProc(
                                       '"InsProcs.insInvestorBankDetailDocument",
                                       '{"@investorID", "@DocumentID", "@DocumentTypeID", "@CreatedBy"},
                                       '{Investor.InvestorID, InvestorBankDetailDocument.DocumentID, InvestorBankDetailDocument.DocumentTypeID, Singular.Security.CurrentIdentity.UserID})
                                       '    CProc.FetchType = Singular.CommandProc.FetchTypes.DataRow

                                       '    CProc = CProc.Execute

                                       '  Return New Singular.Web.Result(True)

                                     Catch ex As Exception
                                       Return New Singular.Web.Result(False, "errorid: " & Singular.Web.WebError.LogError(ex))
                                     End Try

                                   End Function)



  End Function

  <Singular.Web.WebCallable>
  Public Shared Function Update(ByVal InvestorBankDetailDocumentID As Integer, AuthType As Integer, RejectReason As String, ByVal IDNo As String) As Singular.Web.Result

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
    "CmdProcs.cmdUpdBankingDetailDocument",
    {"@InvestorBankDetailDocumentID", "@AuthType", "@RejectReason", "@UserID"},
    {InvestorBankDetailDocumentID, AuthType, RejectReason, Singular.Security.CurrentIdentity.UserID})
        cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow

        cProc = cProc.Execute
        Dim mROInvestorList = CSLib.CallCentre.Documents.ROInvestorList.GetROInvestorList(IDNo, -1)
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