Imports CSLib.CallCentre
Imports CSLib.CallCentre.Documents

Public Class DocumentAuthorisation
  Inherits CSPageBase(Of DocumentAuthorisationVM)

End Class

Public Class DocumentAuthorisationVM
  Inherits CSViewModel(Of DocumentAuthorisationVM)

  Public Property ROInvestorList As ROInvestorList
  Public Property SelectedInvestor As Documents.ROInvestor

  <System.ComponentModel.DisplayName("ID No")>
  Public Property FindIDNo As String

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
    End Select
  End Sub

  Public Shared Function Update(EmployeeBEEDocumentID As Integer, AuthType As Integer, RejectReason As String, BranchCode As String, AccNo As String, BankID As Integer) As Singular.Web.Result

    Return New Singular.Web.Result(
      Function()

        Try
          If AuthType = Documents.AuthTypes.Rejected AndAlso Singular.Misc.IsNullNothingOrEmpty(RejectReason) Then
            Return New Singular.Web.Result(False, "Missing reject reason")
          Else


            'Update the document.
            Dim cProc As New Singular.CommandProc(
              "UpdProcs.UpdROCallCentreInvestorDocumentList",
              {"@InvestorDocumentID", "@AuthType", "@RejectReason", "@UserID", "@BranchCode", "@AccountNo", "@BankID"},
              {EmployeeBEEDocumentID, AuthType, RejectReason, Singular.Security.CurrentIdentity.UserID, BranchCode, AccNo, BankID})
            cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow

            cProc = cProc.ExecuteBatch("AuthDocument")

            'Authorise Employee
            If cProc.DataRow("EmployeeToCreate") IsNot DBNull.Value Then
              AuthoriseEmployee(cProc.DataRow("EmployeeToCreate"))

            Else

              'Send  sms
              Singular.CommandProc.CommitBatch("AuthDocument")
              If cProc.DataRow("SmsID") IsNot DBNull.Value Then
                If Debugger.IsAttached Then
                  Singular.SmsSending.SmsRecipient.OverrideCellNumber = "0836523379"
                End If
                Singular.SmsSending.Sms.SendImmediate(cProc.DataRow("SmsID"))
              End If

            End If

            Return New Singular.Web.Result(True)
          End If
        Catch ex As Exception
          Return New Singular.Web.Result(False, "ErrorID: " & Singular.Web.WebError.LogError(ex))
        End Try

      End Function)

  End Function

  Private Shared Sub AuthoriseEmployee(EmployeeID As Integer)

    Dim PasswordClearText As String = Singular.Misc.Password.CreateRandomEasyPassword(6)
    Dim Password As String = Singular.Encryption.EncryptString(PasswordClearText)


    Dim cProc As New Singular.CommandProc("CmdProcs.cmdBEEAuthoriseEmployee",
                                          {"@EmployeeID", "@UserID", "@RandomPassword", "@RandomPasswordClearText", "@SmsID"},
                                          {EmployeeID, Singular.Security.CurrentIdentity.UserID, Password, PasswordClearText, 0}, Singular.CommandProc.FetchTypes.DataRow)
    cProc.Parameters("@SmsID").Direction = ParameterDirection.Output

    cProc = cProc.ExecuteBatch("AuthDocument")

    Singular.CommandProc.CommitBatch("AuthDocument")

    Dim SmsID As Object = cProc.Parameters("@SmsID").Value
    If Not Singular.Misc.IsNullNothing(SmsID) Then

      If Debugger.IsAttached Then
        Singular.SmsSending.SmsRecipient.OverrideCellNumber = "0836523379"
      End If
      Singular.SmsSending.Sms.SendImmediate(SmsID)
    End If


  End Sub

  Public Function RefreshLock() As Singular.Web.Result
    Return New Singular.Web.Result(
     Sub()

       Dim cProc As New Singular.CommandProc("CmdProcs.cmdRefreshDocumentLocks", "@UserID", Singular.Security.CurrentIdentity.UserID)
       cProc.Execute()

     End Sub)
  End Function

End Class