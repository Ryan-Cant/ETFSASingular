Public Class frmGlobalAPITest

  Public Sub New()

    ' This call is required by the designer.
    InitializeComponent()

    ' Add any initialization after the InitializeComponent() call.
    Singular.Settings.SetConnectionString("server=singularjhbdev2\sql2012prod;Integrated Security=false;database=CoreShares_dev;uid=acronwright;password=cronwright")

  End Sub

  Private Sub Button1_Click(sender As Object, e As EventArgs) Handles ubtGlobal.Click

    Dim rsult = CSLib.API.GlobalAPI.GlobalAPI.GetResponseStreamResult("https://tau-gfa-clone.lautus.net/rest/contracts/urn:tau:natural:contract:201606080001/instructions", CSLib.API.HttpWebRequestType.GET)
    Dim asd = CSLib.Investors.ROTransactionSummaryList.GetROTransactionSummaryList("7704255088080", True)
    asd = CSLib.Investors.ROTransactionSummaryList.GetROTransactionSummaryList("7704255088080", False)


    Dim amt As Decimal = 0
    If CSLib.API.GlobalAPI.Contributions.PendingDirectDebitTradeDone("https://tau-gfa-clone.lautus.net/rest/instructions/lump_sum_contributions/urn:tau:persistent:209417382764309364:0", amt) Then

    End If
    Dim s = CSLib.Scheduler.SchedulerTradeRequest.NewSchedulerTradeRequest
    s.SubmitTradesToGlobal(Nothing)
    'Dim s As New CoreShares.Service.GlobalScheduleProgram
    's.TestTimeUp()

    Dim i = CSLib.Investors.Investor.GetInvestor(293)
    Dim rate = CSLib.API.GlobalAPI.Contract.GetIRRCalculation(i.IDNo, True)
    rate = CSLib.API.GlobalAPI.Contract.GetIRRCalculation(i.IDNo, False)

    CSLib.API.GlobalAPI.Instrument.GetInstruments()
    Dim InstrumentList = CSLib.Maintenance.InstrumentList.GetInstrumentList()
    CSLib.Integration.InvestorIntegration.UpdateInstrumentListPrices(InstrumentList)

    'still to test
    'CSLib.API.GlobalAPI.Instrument.GetInstruments()
    'CSLib.API.GlobalAPI.Person.PostPerson(CSLib.Investors.Investor.GetInvestor(113), CSLib.Investors.PortfolioList.GetPortfolioList(113))
    Dim PortfolioList = CSLib.Investors.PortfolioList.GetPortfolioList(i.InvestorID)
    For Each p In PortfolioList
      CSLib.API.GlobalAPI.Person.PostPerson(i, p)
      Dim y = CSLib.API.GlobalAPI.Contract.GetContractBalances(i.IDNo, CSLib.CommonData.Lists.PortFolioTypeList.GetItem(p.PortfolioTypeID).TaxFree)

    Next
    Debug.Print(CSLib.API.GlobalAPI.GlobalAPI.GetCountries)
    Dim b = i.InvestorBankDetailList(0)
    CSLib.API.GlobalAPI.Banks.PostBankAccount(b.AccountName, b.AccountNo, CSLib.CommonData.Lists.BankAccountTypeList.GetItem(b.BankAccountTypeID).BankAccountType,
                                              CSLib.CommonData.Lists.BankList.GetItem(b.BankID).BankID, b.BranchCode, "Default bank account", i.IDNo)
    CSLib.API.GlobalAPI.Contract.CheckContract(CSLib.Investors.Investor.GetInvestor(CInt(InputBox("InvestorID"))), CInt(InputBox("PortfolioID")), False)
    ' CSLib.Scheduler.SchedulerTradeRequestList.SubmitTradesToGlobal()
    'Exit Sub

    'CSLib.API.GlobalAPI.Banks.GetBankAccount("62155477123")

    'Dim str As String = "[{""info"": {""update_from"": ""VS0"", ""update_to"": ""VS1"", ""update_type"": ""PROFILE VERIFICATION STATUS CHANGE""}, ""timestamp"": ""2016-02-15T14:32:36.368429+00:00"", ""triggered_alert"": ""WHEN A USERS VERIFICATION STATUS CHANGES"", ""tim_id"": ""TIM_9DFF707B-84589E67-1D575E2A"", ""module"": null}]"
    'Dim obj As CSLib.API.ThisIsMe.CallBacks.VerificationStatusChange() = Newtonsoft.Json.JsonConvert.DeserializeObject(Of CSLib.API.ThisIsMe.CallBacks.VerificationStatusChange())(str)

    Dim Investor = CSLib.Investors.Investor.GetInvestor(139)
    Dim x = CSLib.API.GlobalAPI.Contract.GetContractBalances(Investor.IDNo, False)
    x = CSLib.API.GlobalAPI.Contract.GetContractBalances(Investor.IDNo, False)
    For Each p In PortfolioList
      Dim TaxFree = CSLib.CommonData.Lists.PortFolioTypeList.GetItem(p.PortfolioTypeID).TaxFree
      Dim b1 = CSLib.API.GlobalAPI.Statement.GetDetailedStatement(Investor.IDNo, TaxFree, Singular.Misc.Dates.DateMonthStart(Now), Singular.Misc.Dates.DateMonthEnd(Now))
      Dim b2 = CSLib.API.GlobalAPI.Statement.GetSummaryStatement(Investor.IDNo, TaxFree, Singular.Misc.Dates.DateMonthStart(Now), Singular.Misc.Dates.DateMonthEnd(Now))
      'CSLib.Integration.InvestorIntegration.CheckAvailableBalance(Investor, p.PortfolioID, 0)
      Dim ms As New IO.MemoryStream(b1)
      Dim file As New IO.FileStream("contract_detailed_statement_pdf.pdf", IO.FileMode.Create)
      ms.CopyTo(file)
      file.Close()
      ms = New IO.MemoryStream(b2)
      file = New IO.FileStream("contract_summary_statement_pdf.pdf", IO.FileMode.Create)
      ms.CopyTo(file)
      file.Close()
    Next

    'CSLib.API.GlobalAPI.Withdrawals.PostRecurringWithdrawal("8303195068085", True, Now, 6, 1000, "Monthly", "March", "162411061562066939", 100, {""}, {100})

    CSLib.API.GlobalAPI.Person.GetRoles("8303195068085")

    CSLib.API.GlobalAPI.Contract.PostContract("8303195068085", True, "162411061562066939")
    CSLib.API.GlobalAPI.Contract.GetContract("8303195068085", False)
    'CSLib.API.GlobalAPI.Contributions.PostLumpSumContribution("8303195068085", False, 30000)
    'CSLib.API.GlobalAPI.Contributions.PostRecurringContribution("8303195068085", False, 2000)
    CSLib.API.GlobalAPI.Contributions.GetRecurringContribution("8303195068085", False)
    CSLib.API.GlobalAPI.Contributions.CancelRecurringContribution("8303195068085", False)

    'CSLib.API.GlobalAPI.PostPerson()
    ' CSLib.API.GlobalAPI.GetContractOptions()
    'CSLib.API.GlobalAPI.GetPeopleOptions()
    'CSLib.API.GlobalAPI.GetStatement()
    'CSLib.API.Banks.PostBankAccount("8303195068085")
    'CSLib.API.Banks.GetBankAccountOptions()

    'CSLib.API.Instructions.SubmitTrade.

    MsgBox("Done")
  End Sub

  Private Sub TestCallBack()

    Dim str1 As String = "[{""info"": {""update_from"": ""VS8"", ""update_to"": ""VS1"", ""update_type"": ""MODULE_VS_UPDATE`"", ""module"": ""identity"", ""tim_id"": ""TIM_E83731D2-A1408EF3-DB3C11F1""}, ""timestamp"": ""2016-06-06T09:48:27.063196+00:00"", ""triggered_alert"": ""WHEN USER UPDATES SPECIFIED MODULE IN PROFILE"", ""tim_id"": ""TIM_E83731D2-A1408EF3-DB3C11F1"", ""module"": null}]"
    Dim str2 As String = "[{""info"": {""update_from"": ""VS8"", ""update_to"": ""VS1"", ""update_type"": ""MODULE_VS_UPDATE`"", ""module"": ""identity"", ""tim_id"": ""TIM_E83731D2-A1408EF3-DB3C11F1""}, ""timestamp"": ""2016-06-06T09:48:25.968855+00:00"", ""triggered_alert"": ""WHEN USER UPDATES SPECIFIED MODULE IN PROFILE"", ""tim_id"": ""TIM_E83731D2-A1408EF3-DB3C11F1"", ""module"": null}]"
    Dim str3 As String = "[{""info"": {""update_from"": ""VS0"", ""update_to"": ""VS1"", ""update_type"": ""MODULE_VS_UPDATE`"", ""module"": ""address"", ""tim_id"": ""TIM_E83731D2-A1408EF3-DB3C11F1""}, ""timestamp"": ""2016-06-06T09:47:31.298203+00:00"", ""triggered_alert"": ""WHEN USER UPDATES SPECIFIED MODULE IN PROFILE"", ""tim_id"": ""TIM_E83731D2-A1408EF3-DB3C11F1"", ""module"": null}]"
    Dim str4 As String = "[{""info"": {""update_from"": ""VS0"", ""update_to"": ""VS1"", ""update_type"": ""MODULE_VS_UPDATE`"", ""module"": ""address"", ""tim_id"": ""TIM_E83731D2-A1408EF3-DB3C11F1""}, ""timestamp"": ""2016-06-06T09:47:29.696501+00:00"", ""triggered_alert"": ""WHEN USER UPDATES SPECIFIED MODULE IN PROFILE"", ""tim_id"": ""TIM_E83731D2-A1408EF3-DB3C11F1"", ""module"": null}]"


    Dim cmd As Singular.CommandProc = New Singular.CommandProc("CmdProcs.cmdStoreHTTPResponse", "@Response", str1)
    Dim obj As CSLib.API.ThisIsMe.CallBacks.VerificationStatusChange() = Newtonsoft.Json.JsonConvert.DeserializeObject(Of CSLib.API.ThisIsMe.CallBacks.VerificationStatusChange())(str1)
    Dim InvestorFICAStatusIDIdentity As Integer? = Nothing
    Dim InvestorFICAStatusIDAddress As Integer? = Nothing

    If obj.Count > 0 Then
      If obj(0).info.update_to = CSLib.API.ThisIsMeAPI.VERIFIVATION_STATUS.VS1 Then
        If obj(0).info.module = CSLib.API.ThisIsMeAPI.ModuleTypeNames.identity Then InvestorFICAStatusIDIdentity = CSLib.CommonData.Enums.InvestorFICAStatus.Approved
        If obj(0).info.module = CSLib.API.ThisIsMeAPI.ModuleTypeNames.address Then InvestorFICAStatusIDAddress = CSLib.CommonData.Enums.InvestorFICAStatus.Approved
      Else
        If obj(0).info.module = CSLib.API.ThisIsMeAPI.ModuleTypeNames.identity Then InvestorFICAStatusIDIdentity = CSLib.CommonData.Enums.InvestorFICAStatus.Rejected
        If obj(0).info.module = CSLib.API.ThisIsMeAPI.ModuleTypeNames.address Then InvestorFICAStatusIDAddress = CSLib.CommonData.Enums.InvestorFICAStatus.Rejected
      End If
      Dim cProc As New Singular.CommandProc("[CmdProcs].[cmdUpdateFicaStatus]")
      cProc.Parameters.AddWithValue("@InvestorID", DBNull.Value)
      cProc.Parameters.AddWithValue("@InvestorFICAStatusIDIdentity", Singular.Misc.NothingDBNull(InvestorFICAStatusIDIdentity))
      cProc.Parameters.AddWithValue("@InvestorFICAStatusIDAddress", Singular.Misc.NothingDBNull(InvestorFICAStatusIDAddress))
      cProc.Parameters.AddWithValue("@ErrorMessage", "")
      cProc.Parameters.AddWithValue("@tim_id", obj(0).tim_id)
      cProc = cProc.Execute()
    End If
    cmd.Execute()


  End Sub

  Private Sub ubtThisIsMe_Click(sender As Object, e As EventArgs) Handles ubtThisIsMe.Click

    Dim i = CSLib.Investors.Investor.GetInvestor(CInt(InputBox("InvestorID")))

    CSLib.API.ThisIsMeAPI.DeleteAlert(i.EmailAddress, "")

    Dim InvDocs = CSLib.Investors.InvestorDocumentList.GetInvestorDocumentList(i.InvestorID)
    Dim id_doc = InvDocs.Where(Function(f) f.DocumentTypeID = CSLib.CommonData.Enums.DocumentType.Identity).FirstOrDefault
    Dim id_file As CSLib.API.ThisIsMeAPI.ThisIsMeFile = Nothing
    If id_doc IsNot Nothing Then
      Dim Document = Singular.Documents.Document.GetDocument(id_doc.DocumentID)
      IO.File.WriteAllBytes(Document.DocumentName, Document.Document)
      id_file = New CSLib.API.ThisIsMeAPI.ThisIsMeFile(CSLib.API.ThisIsMeAPI.module.identity, Document.Document, Document.DocumentName)
    End If
    Dim address_doc = InvDocs.Where(Function(f) f.DocumentTypeID = CSLib.CommonData.Enums.DocumentType.ProofOfAddress).FirstOrDefault
    Dim address_file As CSLib.API.ThisIsMeAPI.ThisIsMeFile = Nothing
    If address_doc IsNot Nothing Then
      Dim Document = Singular.Documents.Document.GetDocument(address_doc.DocumentID)
      IO.File.WriteAllBytes(Document.DocumentName, Document.Document)
      address_file = New CSLib.API.ThisIsMeAPI.ThisIsMeFile(CSLib.API.ThisIsMeAPI.module.address, Document.Document, Document.DocumentName)
    End If
    Dim Province = ""
    If i.ProvinceID <> 0 Then Province = CSLib.Maintenance.ROProvinceList.GetROProvinceList.GetItem(i.ProvinceID).Province

    'MsgBox(i.ToString)

    Dim check = CSLib.API.ThisIsMeAPI.IDCheck(i.IDNo)

    Dim ir As CSLib.API.ThisIsMeAPI.InviteResponse = CSLib.API.ThisIsMeAPI.Invite(i.FirstName, i.Surname, i.EmailAddress, i.Gender, i.Title, CSLib.API.ThisIsMeAPI.CallbackURL, "", "", "")
    If ir Is Nothing Then
      ir = New CSLib.API.ThisIsMeAPI.InviteResponse
      ir.response = New CSLib.API.ThisIsMeAPI.InviteResponse.ResponseObjectClass
      ir.response.tim_id = i.tim_id
    Else
      i.tim_id = ir.response.tim_id
      i = i.SaveDirectly
    End If

    Dim r = CSLib.API.ThisIsMeAPI.AppendAddressModule(ir.response.tim_id, i.EmailAddress, i.PostalCode, i.AddressLine1, i.AddressLine2, i.Suburb, i.City, Province, "South Africa", address_file)
    r = CSLib.API.ThisIsMeAPI.AppendIdentityModule(ir.response.tim_id, i.EmailAddress, i.IDNo, id_file)

    TestCallBack()


    'CSLib.API.ThisIsMeAPI.TokenConfirmation("TIM_75147024-53E709EE-347CBA8F", "87E4D994-28822EB8-9710DF53")
    CSLib.API.ThisIsMeAPI.AddAlert("acronwright@singular.co.za", CSLib.API.ThisIsMeAPI.AlertType.WHEN_A_USERS_VERIFICATION_STATUS_CHANGES, "TIM_1EB2863F-D6B107B1-98F5C1A0")
    CSLib.API.ThisIsMeAPI.AddAlert("acronwright@singular.co.za", CSLib.API.ThisIsMeAPI.AlertType.WHEN_USER_ADDS_SPECIFIED_MODULE_TO_PROFILE, "TIM_1EB2863F-D6B107B1-98F5C1A0", {"identity", "mobile_number", "email_address", "bank_account", "address"})
    CSLib.API.ThisIsMeAPI.AddAlert("acronwright@singular.co.za", CSLib.API.ThisIsMeAPI.AlertType.WHEN_USER_DELETES_SPECIFIED_MODULE_FROM_PROFILE, "TIM_1EB2863F-D6B107B1-98F5C1A0", {"identity", "mobile_number", "email_address", "bank_account", "address"})
    CSLib.API.ThisIsMeAPI.AddAlert("acronwright@singular.co.za", CSLib.API.ThisIsMeAPI.AlertType.WHEN_USER_UPDATES_SPECIFIED_MODULE_IN_PROFILE, "TIM_1EB2863F-D6B107B1-98F5C1A0", {"identity", "mobile_number", "email_address", "bank_account", "address"})

    Dim modules As New List(Of CSLib.API.ThisIsMeAPI.PersonRequestBase.c_modulebase)
    modules.Add(New CSLib.API.ThisIsMeAPI.PersonRequestBase.c_email_address() With {.email_address = "acronwright@gmail.com"})
    CSLib.API.ThisIsMeAPI.Update("TIM_1EB2863F-D6B107B1-98F5C1A0", modules.ToArray)

    'MsgBox(Singular.Settings.ConnectionString)
    CSLib.API.ThisIsMeAPI.GetAlertsList()
    CSLib.API.ThisIsMeAPI.VerificationStatus("TIM_1EB2863F-D6B107B1-98F5C1A0", "8303195068085")
    CSLib.API.ThisIsMeAPI.TokenConfirmation("TIM_1EB2863F-D6B107B1-98F5C1A0", "299153D7-12FB74A3-479F991D")
    Exit Sub

    CSLib.Integration.InvestorIntegration.CheckVerificationStatus(CSLib.Investors.Investor.GetInvestor(CInt(InputBox("InvestorID"))))



    Dim filename As String = "Andrew Cronwright ID.pdf"
    Dim files As New List(Of CSLib.API.ThisIsMeAPI.ThisIsMeFile)
    files.Add(New CSLib.API.ThisIsMeAPI.ThisIsMeFile(CSLib.API.ThisIsMeAPI.module.identity, IO.File.ReadAllBytes(filename), filename))

    CSLib.API.ThisIsMeAPI.Invite("8303195068085", "Andrew", "Cronwright", "acronwright@singular.co.za", "M", "Mr",
                                 "0836523379",
                                 "1682", "2911 Midmar Drive", "Maxwell Drive", "Waterfall Country Village", "Johannesburg", "Gauteng", "South Africa",
                                 "", "", "", "",
                                 files, "", "", "", "")
    CSLib.API.ThisIsMeAPI.Append("TIM_3519F31E-A923E44D-4D751F9C")
    CSLib.API.ThisIsMeAPI.GetPerson("TIM_3519F31E-A923E44D-4D751F9C")


    CSLib.API.ThisIsMeAPI.AddAlert("acronwright@singular.co.za", CSLib.API.ThisIsMeAPI.AlertType.ON_USER_LOGIN, "TIM_8279B571-EA7A3C35-4B5789F0")
    CSLib.API.ThisIsMeAPI.AddAlert("acronwright@singular.co.za", CSLib.API.ThisIsMeAPI.AlertType.ON_USER_INFORMATION_UPDATE, "TIM_8279B571-EA7A3C35-4B5789F0")
    CSLib.API.ThisIsMeAPI.GetAvailableModulesMethods()
    CSLib.API.ThisIsMeAPI.IDCheck("8407225013084")
    CSLib.API.ThisIsMeAPI.IDCheck("8303195068085")
  End Sub

  Private Sub btnTIMCallBack_Click(sender As Object, e As EventArgs) Handles btnTIMCallBack.Click

    Dim str As String = InputBox("TIM Call back")
    str = System.Web.HttpUtility.UrlDecode(str)
    Debug.Print(str)

  End Sub

  Private Sub btnTIMCallbackData_Click(sender As Object, e As EventArgs) Handles btnTIMCallbackData.Click

    Dim str As String = InputBox("TIM Call back")
    Dim obj1 As CSLib.API.ThisIsMe.CallBacks.VerificationStatusChange() = Newtonsoft.Json.JsonConvert.DeserializeObject(Of CSLib.API.ThisIsMe.CallBacks.VerificationStatusChange())(str)
    If obj1.Count > 0 Then
      Dim FICAVerified As Boolean = False
      If obj1(0).info.update_to = CSLib.API.ThisIsMeAPI.VERIFIVATION_STATUS.VS1 Then
        FICAVerified = True
      Else
        FICAVerified = False
      End If
      Dim cProc As New Singular.CommandProc("[CmdProcs].[cmdUpdateFicaStatus]")
      cProc.Parameters.AddWithValue("@InvestorID", DBNull.Value)
      cProc.Parameters.AddWithValue("@FicaVerified", FICAVerified)
      cProc.Parameters.AddWithValue("@ErrorMessage", IIf(FICAVerified, "", obj1(0).info.update_type))
      cProc.Parameters.AddWithValue("@tim_id", obj1(0).tim_id)
      cProc = cProc.Execute()
    End If


  End Sub

  Private Sub SubmitTrades()

    Dim TRL As CSLib.Trades.ROTradeRequestList = CSLib.Trades.ROTradeRequestList.GetROTradeRequestList()


  End Sub

  Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
    'CreateMdsClient("")
    'TimeUp()
    Dim x As New CoreShares.Service.GlobalScheduleProgram
    x.TestTimeUp()
  End Sub

  Private Shared mMDSCommonAssembly As System.Reflection.Assembly

  Public Shared Function GetMDSAssembly() As System.Reflection.Assembly

    If mMDSCommonAssembly Is Nothing Then
      Dim MDSFileName As String = IO.Path.Combine(System.Reflection.Assembly.GetEntryAssembly().Location.Substring(0, System.Reflection.Assembly.GetEntryAssembly().Location.LastIndexOf("\")), "CoreShares.Service.exe")
      If IO.File.Exists(MDSFileName) Then
        mMDSCommonAssembly = System.Reflection.Assembly.LoadFrom(MDSFileName)
      Else
        Throw New Exception("CoreShares.Service.exe not found at '" & MDSFileName & "'")
      End If
    End If
    Return mMDSCommonAssembly

  End Function

  Private Shared mMdsClientType As Type = Nothing

  Private Shared Function CreateMdsClient(SourceApplicationName As String) As Object

    If mMdsClientType Is Nothing Then
      mMdsClientType = GetMDSAssembly().GetType("CoreShares.Service.HyphenScheduleProgram")


    End If

    Return Activator.CreateInstance(mMdsClientType)

  End Function


  Protected Sub TimeUp()

    Dim s As New CoreShares.Service.HyphenScheduleProgram
    s.TestTimeUp()

    Dim list As CSLib.HyphenVerification.HyphenVerificationList = CSLib.HyphenVerification.HyphenVerificationList.GetHyphenVerificationList(False, Nothing)
    Dim obj As Singular.SaveHelper
    If list.Count > 0 Then
      Try
        list.Verify()
      Catch ex As Exception
        MsgBox(ex.Message)
        'WriteProgress(String.Format("Error during bank details query: {0}", Singular.Debug.RecurseExceptionMessage(ex)))
      Finally
        obj = list.TrySave
      End Try
      list = obj.SavedObject
      If obj.Success Then
        'WriteProgress(String.Format("{0} bank details to submitted for verification", list.Where(Function(f) f.RequestSentDateTime.HasValue).Count))
      Else
        'WriteProgress(String.Format("Error submitting: {0}", obj.ErrorText))
      End If
    End If

    list = CSLib.HyphenVerification.HyphenVerificationList.GetHyphenVerificationList(Nothing, False)
    If list.Count > 0 Then
      'WriteProgress(String.Format("Found {0} bank details to query", list.Count))
      Try
        list.Query()
      Catch ex As Exception
        'WriteProgress(String.Format("Error during bank details query: {0}", Singular.Debug.RecurseExceptionMessage(ex)))
      Finally
        obj = list.TrySave
      End Try
      list = obj.SavedObject
      If obj.Success Then
        'WriteProgress(String.Format("{0} bank details' status queried", list.Where(Function(f) f.ResponseDateTime.HasValue).Count))
      Else
        'WriteProgress(String.Format("Error querying: {0}", obj.ErrorText))
      End If
    End If

  End Sub

End Class