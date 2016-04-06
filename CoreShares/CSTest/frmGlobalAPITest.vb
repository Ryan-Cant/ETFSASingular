Public Class frmGlobalAPITest

  Public Sub New()

    ' This call is required by the designer.
    InitializeComponent()

    ' Add any initialization after the InitializeComponent() call.
    Singular.Settings.SetConnectionString("server=singularjhbdev2\sql2012;Integrated Security=true;database=CoreShares;uid=acronwright;password=cronwright")

  End Sub

  Private Sub Button1_Click(sender As Object, e As EventArgs) Handles ubtGlobal.Click

    Dim asd = CSLib.Scheduler.SchedulerTradeRequest.NewSchedulerTradeRequest
    asd.SubmitTradesToGlobal(Nothing)



    Dim TBL = CSLib.Trades.TradeBatchList.GetTradeBatchList


    Dim aax As New CoreShares.Service.GlobalScheduleProgram
    aax.RunNow()

    'still to test
    'CSLib.API.GlobalAPI.Instrument.GetInstruments()
    'CSLib.API.GlobalAPI.Person.PostPerson(CSLib.Investors.Investor.GetInvestor(113), CSLib.Investors.PortfolioList.GetPortfolioList(113))
    Dim i = CSLib.Investors.Investor.GetInvestor(113)
    Dim b = i.InvestorBankDetailList(0)
    CSLib.API.GlobalAPI.Banks.PostBankAccount(b.AccountName, b.AccountNo, CSLib.CommonData.Lists.BankAccountTypeList.GetItem(b.BankAccountTypeID).BankAccountType,
                                              CSLib.CommonData.Lists.BankList.GetItem(b.BankID).BankID, b.BranchCode, "Default bank account", i.IDNo)
    CSLib.API.GlobalAPI.Contract.CheckContract(CSLib.Investors.Investor.GetInvestor(CInt(InputBox("InvestorID"))), CInt(InputBox("PortfolioID")), False)
    ' CSLib.Scheduler.SchedulerTradeRequestList.SubmitTradesToGlobal()
    'Exit Sub

    'CSLib.API.GlobalAPI.Banks.GetBankAccount("62155477123")

    'Dim str As String = "[{""info"": {""update_from"": ""VS0"", ""update_to"": ""VS1"", ""update_type"": ""PROFILE VERIFICATION STATUS CHANGE""}, ""timestamp"": ""2016-02-15T14:32:36.368429+00:00"", ""triggered_alert"": ""WHEN A USERS VERIFICATION STATUS CHANGES"", ""tim_id"": ""TIM_9DFF707B-84589E67-1D575E2A"", ""module"": null}]"
    'Dim obj As CSLib.API.ThisIsMe.CallBacks.VerificationStatusChange() = Newtonsoft.Json.JsonConvert.DeserializeObject(Of CSLib.API.ThisIsMe.CallBacks.VerificationStatusChange())(str)

    Dim Investor = CSLib.Investors.Investor.GetInvestor(106)
    Dim x = CSLib.API.GlobalAPI.Contract.GetContractBalances(Investor.IDNo, True)
    x = CSLib.API.GlobalAPI.Contract.GetContractBalances(Investor.IDNo, False)
    Dim PortfolioList = CSLib.Investors.PortfolioList.GetPortfolioList(Investor.InvestorID)
    For Each p In PortfolioList
      Dim TaxFree = CSLib.CommonData.Lists.PortFolioTypeList.GetItem(p.PortfolioTypeID).TaxFree
      CSLib.API.GlobalAPI.Statement.GetDetailedStatement(Investor.IDNo, TaxFree, Singular.Misc.Dates.DateMonthStart(Now), Singular.Misc.Dates.DateMonthEnd(Now))
      CSLib.API.GlobalAPI.Statement.GetSummaryStatement(Investor.IDNo, TaxFree, Singular.Misc.Dates.DateMonthStart(Now), Singular.Misc.Dates.DateMonthEnd(Now))
      'CSLib.Integration.InvestorIntegration.CheckAvailableBalance(Investor, p.PortfolioID, 0)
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

    Dim str As String = "[{""info"": {""update_from"": ""VS8"", ""update_to"": ""VS1"", ""update_type"": ""MODULE VERIFICATION STATUS CHANGE""}, ""timestamp"": ""2016-03-17T14:11:27.360830+00:00"", ""triggered_alert"": ""WHEN USER UPDATES SPECIFIED MODULE IN PROFILE"", ""tim_id"": ""TIM_1EB2863F-D6B107B1-98F5C1A0"", ""module"": null}]"
    Dim cmd As Singular.CommandProc = New Singular.CommandProc("CmdProcs.cmdStoreHTTPResponse", "@Response", str)
    Dim obj As CSLib.API.ThisIsMe.CallBacks.VerificationStatusChange() = Newtonsoft.Json.JsonConvert.DeserializeObject(Of CSLib.API.ThisIsMe.CallBacks.VerificationStatusChange())(str)
    If obj.Count > 0 Then
      Dim FICAVerified As Boolean = False
      If obj(0).info.update_to = CSLib.API.ThisIsMeAPI.VERIFIVATION_STATUS.VS1 Then
        FICAVerified = True
      Else
        FICAVerified = False
      End If
      Dim cProc As New Singular.CommandProc("[CmdProcs].[cmdUpdateFicaStatus]")
      cProc.Parameters.AddWithValue("@InvestorID", DBNull.Value)
      cProc.Parameters.AddWithValue("@FicaVerified", FICAVerified)
      cProc.Parameters.AddWithValue("@ErrorMessage", IIf(FICAVerified, "", obj(0).info.update_type))
      cProc.Parameters.AddWithValue("@tim_id", obj(0).tim_id)
      cProc = cProc.Execute()
    End If
    cmd.Execute()


  End Sub

  Private Sub ubtThisIsMe_Click(sender As Object, e As EventArgs) Handles ubtThisIsMe.Click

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
    Dim i = CSLib.Investors.Investor.GetInvestor(CInt(InputBox("InvestorID")))
    'MsgBox(i.ToString)
    CSLib.Integration.InvestorIntegration.SubmitFICAVerification(i)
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
    Dim obj As CSLib.API.ThisIsMeAPI.Callback = Newtonsoft.Json.JsonConvert.DeserializeObject(Of CSLib.API.ThisIsMeAPI.Callback)(str)


  End Sub

  Private Sub SubmitTrades()

    Dim TRL As CSLib.Trades.ROTradeRequestList = CSLib.Trades.ROTradeRequestList.GetROTradeRequestList()


  End Sub


End Class