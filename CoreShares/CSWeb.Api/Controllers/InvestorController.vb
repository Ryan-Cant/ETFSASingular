Imports System.Net
Imports System.Web.Http

Public Class InvestorController
  Inherits APIControllerBase(Of CSLib.Investors.Investor, CSLib.Investors.InvestorList, Api.Models.Investor)

#Region " Investor Helpers "

  Protected Overloads Function GetItemFromBusinessObject() As CSLib.Investors.Investor

    Dim invList As CSLib.Investors.InvestorList = CSLib.Investors.InvestorList.GetInvestorList()
    Dim inv As CSLib.Investors.Investor = Nothing
    If invList.Count > 0 Then
      inv = invList(0)
    Else
      Throw New HttpException(410, "Investor not found.")
    End If
    Return inv

  End Function

  Private Function GetListFromBusinessObject() As CSLib.Investors.InvestorList

    'Return CSLib.Investors.InvestorList.GetInvestorList()

    Dim invList As CSLib.Investors.InvestorList = CSLib.Investors.InvestorList.GetInvestorList()
    Dim inv As CSLib.Investors.Investor = Nothing
    If invList.Count > 0 Then
      inv = invList(0)
      If inv.InvestorStatusID = CSLib.CommonData.Enums.InvestorStatus.FICAVerified Then
        ' Call Global API to fetch balances
        ' If Investor has a balance, first ensure the balance is updated in the DB
        ' then use Investor.UpdateInvestorStatusHistory sub to insert a new InvestorStatusHistory record
        CSLib.Investors.Investor.UpdateInvestorStatusHistory()
        invList = CSLib.Investors.InvestorList.GetInvestorList()
      End If
    Else
      Throw New HttpException(410, "Investor not found.")
    End If

    Return invList

  End Function

  Protected Overrides Sub SetObjectCustomMappedProperties(ByRef BusinessObject As CSLib.Investors.Investor, ByVal Model As Api.Models.Investor)

    ' Bank Details
    If BusinessObject.InvestorBankDetailList IsNot Nothing AndAlso BusinessObject.InvestorBankDetailList.Count > 0 Then
      With BusinessObject.InvestorBankDetailList(0)
        .BankID = Model.BankID
        .AccountNo = Model.AccountNo
        .BankAccountTypeID = Model.BankAccountTypeID
        .BranchCode = Model.BranchCode

        '-- Don't need AccountName in the API, will just use the Investor's name
        '.AccountName = Model.AccountName

        '-- BankDetailAuthorisedDate should never be updated through this API, should be updated through Global API,
        '-- but will still be returned in the SetModelCustomMappedProperties so that the front end can see it
        '.BankDetailAuthorisedDate = Model.BankDetailAuthorisedDate
      End With
    Else
      If Not Singular.Misc.IsNullNothingOrEmpty(Model.AccountNo) Then
        Dim NewBD = BusinessObject.InvestorBankDetailList.AddNew
        With NewBD
          .BankID = Model.BankID
          .AccountNo = Model.AccountNo
          .BankAccountTypeID = Model.BankAccountTypeID
          .BranchCode = Model.BranchCode
        End With
      End If
    End If

    '' Communication Preferences
    '' BBishop: At the time of implementing, OTP was the only communication preference exposed to the front end
    '' and all other communication preferences were defaulted to the same as the OTP preference. 
    '' This fuctionality has been future proofed using the CommunicationPreferenceType and AllowedCommunicationPreferenceType objects 
    '' which should be used when more communication preferences are exposed
    'If BusinessObject.InvestorCommunicationPreferenceList IsNot Nothing AndAlso BusinessObject.InvestorCommunicationPreferenceList.Count > 0 Then
    '  For Each icp As CSLib.Investors.InvestorCommunicationPreference In BusinessObject.InvestorCommunicationPreferenceList
    '    Select Case icp.CommunicationTypeID
    '      Case CSLib.CommonData.Enums.CommunicationTypes.OTP ' OTP
    '        icp.CommunicationPreferenceTypeID = Model.OTPMethod
    '      Case CSLib.CommonData.Enums.CommunicationTypes.Statement ' Statement
    '        icp.CommunicationPreferenceTypeID = CSLib.CommonData.Enums.CommunicationPreferenceType.Email ' Statements can only be sent by Email
    '      Case CSLib.CommonData.Enums.CommunicationTypes.TradeInstructionNotification ' Trade Instruction Notification
    '        icp.CommunicationPreferenceTypeID = Model.OTPMethod
    '      Case CSLib.CommonData.Enums.CommunicationTypes.CashDepositsOrWithdrawalsNotification ' Cash Deposits/Withdrawals Notification
    '        icp.CommunicationPreferenceTypeID = Model.OTPMethod
    '      Case CSLib.CommonData.Enums.CommunicationTypes.LoginNotification ' Login Notification
    '        icp.CommunicationPreferenceTypeID = Model.OTPMethod
    '    End Select
    '  Next
    'Else
    '  If Model.OTPMethod <> 0 Then
    '    ' OTP
    '    With BusinessObject.InvestorCommunicationPreferenceList.AddNew()
    '      .CommunicationTypeID = CSLib.CommonData.Enums.CommunicationTypes.OTP
    '      .CommunicationPreferenceTypeID = Model.OTPMethod
    '    End With
    '    ' Statement
    '    With BusinessObject.InvestorCommunicationPreferenceList.AddNew()
    '      .CommunicationTypeID = CSLib.CommonData.Enums.CommunicationTypes.Statement
    '      .CommunicationPreferenceTypeID = CSLib.CommonData.Enums.CommunicationPreferenceType.Email
    '    End With
    '    ' Trade Instruction Notification
    '    With BusinessObject.InvestorCommunicationPreferenceList.AddNew()
    '      .CommunicationTypeID = CSLib.CommonData.Enums.CommunicationTypes.TradeInstructionNotification
    '      .CommunicationPreferenceTypeID = Model.OTPMethod
    '    End With
    '    ' Cash Deposits/Withdrawals Notification
    '    With BusinessObject.InvestorCommunicationPreferenceList.AddNew()
    '      .CommunicationTypeID = CSLib.CommonData.Enums.CommunicationTypes.CashDepositsOrWithdrawalsNotification
    '      .CommunicationPreferenceTypeID = Model.OTPMethod
    '    End With
    '    ' Login Notification
    '    With BusinessObject.InvestorCommunicationPreferenceList.AddNew()
    '      .CommunicationTypeID = CSLib.CommonData.Enums.CommunicationTypes.LoginNotification
    '      .CommunicationPreferenceTypeID = Model.OTPMethod
    '    End With
    '  End If
    'End If

  End Sub

  Protected Overrides Sub SetModelCustomMappedProperties(ByRef Model As Api.Models.Investor, ByVal BusinessObject As CSLib.Investors.Investor)
    With Model

      .InvestorFICAStatusIdentity = BusinessObject.InvestorFICAStatusIDIdentity
      .IdentityStatusReason = BusinessObject.IdentityFailedReason

      .InvestorFICAStatusAddress = BusinessObject.InvestorFICAStatusIDAddress
      .AddressStatusReason = BusinessObject.AddressFailedReason

      If BusinessObject.InvestorBankDetailList IsNot Nothing AndAlso BusinessObject.InvestorBankDetailList.Count > 0 Then




        .BankID = BusinessObject.InvestorBankDetailList(0).BankID
        .AccountNo = BusinessObject.InvestorBankDetailList(0).AccountNo
        .BranchCode = BusinessObject.InvestorBankDetailList(0).BranchCode
        .BankAccountTypeID = BusinessObject.InvestorBankDetailList(0).BankAccountTypeID

        '-- Don't need AccountName in the API, will just use the Investor's name
        '.AccountName = BusinessObject.InvestorBankDetailList(0).AccountName

        .BankDetailAuthorisedDate = BusinessObject.InvestorBankDetailList(0).BankDetailAuthorisedDate

        .BankDetailStatusReason = ""
        ' Check Bank Details For this status.
        If Not Singular.Misc.IsNullNothingOrEmpty(BusinessObject.InvestorBankDetailList(0).BankDetailAuthorisedDate) Then
          .InvestorBankDetailStatus = CSLib.CommonData.Enums.InvestorFICAStatus.Approved

          ' TODO: Add check for Failed Bank Details
        ElseIf Not Singular.Misc.IsNullNothingOrEmpty(BusinessObject.InvestorBankDetailList(0).FailedMessage) Then
          .InvestorBankDetailStatus = CSLib.CommonData.Enums.InvestorFICAStatus.Rejected
          .BankDetailStatusReason = BusinessObject.InvestorBankDetailList(0).FailedMessage
        Else
          .InvestorBankDetailStatus = CSLib.CommonData.Enums.InvestorFICAStatus.PendingApproval
        End If

      Else
        .InvestorBankDetailStatus = CSLib.CommonData.Enums.InvestorFICAStatus.NotSent

      End If



    End With


    If BusinessObject.InvestorCommunicationPreferenceList IsNot Nothing AndAlso BusinessObject.InvestorCommunicationPreferenceList.Count > 0 Then
      With Model
        .OTPMethod = BusinessObject.InvestorCommunicationPreferenceList.GetItemByType(CSLib.CommonData.Enums.CommunicationTypes.OTP).CommunicationPreferenceTypeID
      End With
    End If

  End Sub

#End Region





  ''' <summary>
  ''' This methods returns the current logged in Investor.
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetInvestor() As Api.Models.Investor

    Dim list As List(Of Api.Models.Investor) = GetList(GetListFromBusinessObject())
    Dim inv As Api.Models.Investor = Nothing
    If list.Count > 0 Then
      inv = list(0)
    Else
      Throw New HttpException(410, "Investor not found.")
    End If
    Return inv

  End Function


  ''' <summary>
  ''' Updates investor details and validates rules based on current investor status.
  ''' Password is required if the investor
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function PutInvestor(<FromBody()> ByVal Model As Api.Models.InvestorSign) As APIResponse

    Dim Investor As CSLib.Investors.Investor = GetItemFromBusinessObject()
    Dim FICAChanged As Boolean = False

    If Investor.InvestorStatusID >= 8 AndAlso _
        Not CSLib.Integration.InvestorIntegration.ValidateUserPassword(CSLib.Security.CSWebSecurity.CurrentIdentity.UserID, Model.Password) Then
      Throw New HttpException(401, "Unauthorised")
    Else
      'If Investor.InvestorStatusID >= 8 Then

      '  If Model.FirstName <> Investor.FirstName Then FICAChanged = True
      '  If Model.Surname <> Investor.Surname Then FICAChanged = True


      '  If FICAChanged Then
      '    Investor.AddressFailedReason = "User Details updated, Address must be re-submitted"
      '    Investor.FicaVerified = False
      '  End If

      'End If
      Return Put(Investor, Model)
    End If

  End Function


  ' ''' <summary>
  ' ''' FOR TESTING PURPOSES! TO BE REMOVED!
  ' ''' This Method updates both ID and Proof od address to FICA verified without posting to TIM.
  ' ''' Bank Details must be verified as well before the investor is FICA approved.
  ' ''' The correct process is to submit a document. Each ducument will be submitted to TIM and then verified.
  ' ''' </summary>
  ' ''' <returns></returns>
  ' ''' <remarks></remarks>
  'Public Function GetFICAVerified() As Api.Models.Investor

  '  '  TODO: Chase - Change this to be 2 seperate methods, one for ID and one for Address\
  '  ' It should use the same function as it does below, but should include an extra perameter for document type to be authorised.
  '  ' Then the function below should only send that doc
  '  ' Once all that is done, call the cmdUpdateFicaStatus Stored proc to do the update.
  '  ' Update these two procs (UpdROCallCentreInvestorDocumentList, updHyphenVerification) to update the IDApproved and AddressApproved status to use cmdUpdateFicaStatus
  '  ' Also update the UpdInvestor proc and API method to rather use this when changing fica status if possible.
  '  Dim Investor = CSLib.Investors.Investor.GetInvestor(CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)

  '  ' Singular.SystemSettings.ResetSettings(Of CSLib.SystemSettings.CodeFuncAPISettings)()
  '  ' If Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.CodeFuncAPISettings).BypassFicaSubmit Then
  '  Dim cProc As New Singular.CommandProc("[CmdProcs].[cmdUpdateFicaStatus]")
  '  cProc.Parameters.AddWithValue("@InvestorID", Investor.InvestorID)
  '  cProc.Parameters.AddWithValue("@InvestorFICAStatusIDIdentity", CSLib.CommonData.Enums.InvestorFICAStatus.Approved)
  '  cProc.Parameters.AddWithValue("@InvestorFICAStatusIDAddress", CSLib.CommonData.Enums.InvestorFICAStatus.Approved)
  '  cProc.Parameters.AddWithValue("@ErrorMessage", "")
  '  cProc.Parameters.AddWithValue("@tim_id", "")
  '  cProc = cProc.Execute()
  '  'Else
  '  'TODO: Handle false response and build API response error list
  '  'CSLib.Integration.InvestorIntegration.SubmitFICAVerification(Investor)
  '  'End If


  '  Dim list As List(Of Api.Models.Investor) = GetList(GetListFromBusinessObject)
  '  Dim inv As Api.Models.Investor = Nothing
  '  If list.Count > 0 Then
  '    inv = list(0)
  '  Else
  '    Throw New HttpException(410, "Investor not found.")
  '  End If

  '  Return inv

  'End Function


  ''' <summary>
  ''' This method is used to Change the Investor's Password
  ''' Investor Must be Logged in to change pasword.
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function ChangePassword(<FromBody()> ByVal Model As Api.Models.ChangePassword) As APIResponse

    Dim Response As New APIResponse()
    Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)

    ' Verify Password
    Dim ChangePasswordRequest = New CSLib.Security.ChangePassword
    With ChangePasswordRequest
      .OldPassword = Model.OldPassword
      .NewPassword = Model.NewPassword
    End With
    If Not ChangePasswordRequest.IsValid Then
      APIHelpers.BuildErrorLists(ApiErrorList, ChangePasswordRequest)
      Response.APIValidationMessageList = ApiErrorList
    Else
      Try
        Dim ChangePasswordResult = ChangePasswordRequest.SaveNewPassword()
        If ChangePasswordResult = "" Then
          Response.Success = True
        Else
          Dim ae = New APIValidationMessage()
          ae.Detail = ChangePasswordResult
          ae.PrimaryProperty = "ChangePassword"
          ApiErrorList.Add(ae)
          Response.APIValidationMessageList = ApiErrorList
        End If
      Catch ex As Exception
        'Throw New HttpException(401, "Unauthorised")
        Throw ex
      End Try

    End If

    Return Response

  End Function


  ''' <summary>
  ''' This is the Generic method used to Generate and Send an OTP to the Investor.
  ''' The Investor's Default OTP Communication Method will be used (Email / SMS).
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function RequestOTP() As APIResponse

    Dim Investor = CSLib.Investors.Investor.GetInvestor(CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)

    Dim result = CSLib.Integration.InvestorIntegration.SendOTP(Investor)

    Dim Response As New APIResponse()

    Response.ObjectType = "RequestOTP"

    If result = 0 Then
      Response.Success = False

      Dim ae = New APIValidationMessage()
      ae.Detail = "One time pin failed to generate"
      ae.PrimaryProperty = "OTP"
      Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
      ApiErrorList.Add(ae)
      Response.APIValidationMessageList = ApiErrorList

    Else
      Response.Success = True
    End If

    Return Response

  End Function


  ''' <summary>
  ''' Method used to Change the Investor's Cell Number.
  ''' An OTP will be generated and split, the first half is sent to the new number and the other half to the Email Address.
  ''' Notifications will be sent to The old number and Email.
  ''' </summary>
  ''' <param name="CellNo"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function ChangeCellNo(ByVal CellNo As String) As APIResponse

    Dim Investor = CSLib.Investors.Investor.GetInvestor(CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)

    Dim result = CSLib.Integration.InvestorIntegration.SendOTPChangeCellNo(Investor, CellNo)

    Dim Response As New APIResponse()

    Response.ObjectType = "ChangeCellNo"

    If result = "Success" Then
      Response.Success = True
    Else
      Response.Success = False

      Dim ae = New APIValidationMessage()
      ae.Detail = result
      ae.PrimaryProperty = "CellNo"
      Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
      ApiErrorList.Add(ae)
      Response.APIValidationMessageList = ApiErrorList
    End If

    Return Response

  End Function


  ''' <summary>
  ''' Method used to Change the Investor's Default OTP Communication Preference.
  ''' An OTP will be generated and sent to the investor's Current Cell Number.
  ''' </summary>
  ''' <param name="CommunicationPreferenceTypeID"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function ChangeOTPMethod(ByVal CommunicationPreferenceTypeID As Integer) As APIResponse

    Dim Investor = CSLib.Investors.Investor.GetInvestor(CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)

    Dim result = CSLib.Integration.InvestorIntegration.SendOTPChangeOTPMethod(Investor, CommunicationPreferenceTypeID)

    Dim Response As New APIResponse()

    Response.ObjectType = "ChangeOTPMethod"

    If result = "Success" Then
      Response.Success = True
    Else
      Response.Success = False

      Dim ae = New APIValidationMessage()
      ae.Detail = result
      ae.PrimaryProperty = "CommunicationPreferenceTypeID"
      Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
      ApiErrorList.Add(ae)
      Response.APIValidationMessageList = ApiErrorList
    End If

    Return Response

  End Function



  ''' <summary>
  ''' This method is used to verify the Investor's new Cell Number.
  ''' The OTP provided will be the concatenated OTP from the SMS and the Email.
  ''' </summary>
  ''' <param name="OTP"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function VerifyCellNo(ByVal OTP As String) As APIResponse

    Dim Investor = CSLib.Investors.Investor.GetInvestor(CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)
    'TODO: Test This URI Thing
    Dim result = CSLib.Integration.InvestorIntegration.VerifyOTPCellNo(Investor, Uri.EscapeDataString(OTP))

    Dim Response As New APIResponse()
    Response.ObjectType = "VerifyOTP"

    If result = "Success" Then
      Response.Success = True
    Else
      Response.Success = False

      Dim ae = New APIValidationMessage()
      ae.Detail = result
      ae.PrimaryProperty = "OTP"
      Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
      ApiErrorList.Add(ae)
      Response.APIValidationMessageList = ApiErrorList
    End If

    Return Response

  End Function


  ''' <summary>
  ''' This method is used to verify the Investor's default OTP method change.
  ''' </summary>
  ''' <param name="OTP"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function VerifyOTPMethod(ByVal OTP As String) As APIResponse

    Dim Investor = CSLib.Investors.Investor.GetInvestor(CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)
    'TODO: Test This URI Thing
    Dim result = CSLib.Integration.InvestorIntegration.VerifyOTPMethod(Investor, Uri.EscapeDataString(OTP))

    Dim Response As New APIResponse()
    Response.ObjectType = "VerifyOTP"

    If result = "Success" Then
      Response.Success = True
    Else
      Response.Success = False

      Dim ae = New APIValidationMessage()
      ae.Detail = result
      ae.PrimaryProperty = "OTP"
      Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
      ApiErrorList.Add(ae)
      Response.APIValidationMessageList = ApiErrorList
    End If

    Return Response

  End Function


  ''' <summary>
  ''' Updates the Investor Status to "Ready to Invest", provided the user has been FICA verified.
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function PutReadyToInvest() As APIResponse
    Dim Investor = CSLib.Investors.Investor.GetInvestor(CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)

    Dim result = CSLib.Integration.InvestorIntegration.MarkReadyToInvest(Investor)

    Dim Response As New APIResponse()

    Response.ObjectType = "SetReadyToInvest"

    If result = 0 Then
      Response.Success = False

      Dim ae = New APIValidationMessage()
      ae.Detail = "Failed to update Investor status."
      ae.PrimaryProperty = "InvestorStatus"
      Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
      ApiErrorList.Add(ae)
      Response.APIValidationMessageList = ApiErrorList

    Else
      Response.Success = True
    End If

    Return Response

  End Function

End Class
