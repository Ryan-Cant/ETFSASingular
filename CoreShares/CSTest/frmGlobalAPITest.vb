Public Class frmGlobalAPITest

  Public Sub New()

    ' This call is required by the designer.
    InitializeComponent()

    ' Add any initialization after the InitializeComponent() call.
    'Singular.Settings.SetConnectionString("server=singularjhbdev3\sql16;Integrated Security=true;database=CoreShares;uid=acronwright;password=cronwright")
    Singular.Settings.SetConnectionString("server=singularjhbdev3\sql16;Integrated Security=true;database=CoreShares")

  End Sub

  Private Sub Button1_Click(sender As Object, e As EventArgs) Handles ubtGlobal.Click

    Dim json As String = "{""media_type"":""application/vnd.net.lautus.gls.common.UnpaginatedList+json"",""total"":1,""elements"":[{""media_type"":""application/vnd.net.lautus.gls.instruction.common.contribution.TaxYearContributions+json"",""tax_year"":{""media_type"":""application/vnd.net.lautus.gls.taxyear.TaxYear+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/tax_years/""}],""id"":""urn:tau:persistent:327355398189532694:0"",""all_ids"":[""urn:tau:persistent:327355398189532694:0""],""period"":{""media_type"":""application/vnd.net.lautus.gls.common.Period+json"",""start_date"":""2017-03-01"",""end_date"":""2018-02-28""},""name"":""2018"",""open"":true},""contributions"":{""media_type"":""application/vnd.net.lautus.gls.common.UnpaginatedList+json"",""total"":3,""elements"":[{""media_type"":""application/vnd.net.lautus.gls.instruction.common.contribution.Contribution+json"",""instruction"":{""media_type"":""application/vnd.net.lautus.gls.common.Reference+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/instructions/lump_sum_contributions/urn:tau:persistent:209417383246732807:0""}],""id"":""urn:tau:persistent:209417383246732807:0"",""all_ids"":[""urn:tau:persistent:209417383246732807:0"",""urn:tau:natural:instruction:571124""],""text"":""Recurring Investment (571124)""},""instruction_type"":""Premium Instruction"",""instruction_sub_type"":""Recurring Investment"",""instruction_state"":""Done"",""premium_date"":""2017-12-01"",""cash_in_date"":""2017-12-01"",""premium"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""1000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}}},{""media_type"":""application/vnd.net.lautus.gls.instruction.common.contribution.Contribution+json"",""instruction"":{""media_type"":""application/vnd.net.lautus.gls.common.Reference+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/instructions/lump_sum_contributions/urn:tau:persistent:209417383287019798:0""}],""id"":""urn:tau:persistent:209417383287019798:0"",""all_ids"":[""urn:tau:persistent:209417383287019798:0"",""urn:tau:natural:instruction:606356""],""text"":""Recurring Investment (606356)""},""instruction_type"":""Premium Instruction"",""instruction_sub_type"":""Recurring Investment"",""instruction_state"":""Done"",""premium_date"":""2018-01-01"",""cash_in_date"":""2018-01-02"",""premium"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""1000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}}},{""media_type"":""application/vnd.net.lautus.gls.instruction.common.contribution.Contribution+json"",""instruction"":{""media_type"":""application/vnd.net.lautus.gls.common.Reference+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/instructions/lump_sum_contributions/urn:tau:persistent:209417383325468889:0""}],""id"":""urn:tau:persistent:209417383325468889:0"",""all_ids"":[""urn:tau:persistent:209417383325468889:0"",""urn:tau:natural:instruction:636763""],""text"":""Recurring Investment (636763)""},""instruction_type"":""Premium Instruction"",""instruction_sub_type"":""Recurring Investment"",""instruction_state"":""Done"",""premium_date"":""2018-02-01"",""cash_in_date"":""2018-02-01"",""premium"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""1000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}}}],""links"":null},""lifetime_total"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""3000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}},""year_total"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""3000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}}}],""links"":null}"
    json = "{""media_type"":""application/vnd.net.lautus.gls.common.UnpaginatedList+json"",""total"":1,""elements"":[{""media_type"":""application/vnd.net.lautus.gls.instruction.common.contribution.TaxYearContributions+json"",""tax_year"":{""media_type"":""application/vnd.net.lautus.gls.taxyear.TaxYear+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/tax_years/""}],""id"":""urn:tau:persistent:327355397930684535:0"",""all_ids"":[""urn:tau:persistent:327355397930684535:0""],""period"":{""media_type"":""application/vnd.net.lautus.gls.common.Period+json"",""start_date"":""2016-03-01"",""end_date"":""2017-02-28""},""name"":""2017"",""open"":true},""contributions"":{""media_type"":""application/vnd.net.lautus.gls.common.UnpaginatedList+json"",""total"":1,""elements"":[{""media_type"":""application/vnd.net.lautus.gls.instruction.common.contribution.Contribution+json"",""instruction"":{""media_type"":""application/vnd.net.lautus.gls.common.Reference+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/instructions/lump_sum_contributions/urn:tau:persistent:209417382849710543:0""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""last_closed_request"",""href"":""https://tau-gfa-production.lautus.net/rest/requests/urn:tau:persistent:209698857826421200:0""}],""id"":""urn:tau:persistent:209417382849710543:0"",""all_ids"":[""urn:tau:persistent:209417382849710543:0"",""urn:tau:natural:instruction:270039""],""text"":""Single Investment (270039)""},""instruction_type"":""Premium Instruction"",""instruction_sub_type"":""Single Investment"",""instruction_state"":""Done"",""premium_date"":""2016-11-04"",""cash_in_date"":""2016-11-12"",""premium"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""30000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}}}],""links"":null},""lifetime_total"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""30000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}},""year_total"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""30000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}}}],""links"":null}"
    json = "{""media_type"":""application/vnd.net.lautus.gls.common.UnpaginatedList+json"",""total"":0,""elements"":[],""links"":null}"
    json = "{""media_type"":""application/vnd.net.lautus.gls.common.UnpaginatedList+json"",""total"":1,""elements"":[{""media_type"":""application/vnd.net.lautus.gls.instruction.common.contribution.TaxYearContributions+json"",""tax_year"":{""media_type"":""application/vnd.net.lautus.gls.taxyear.TaxYear+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/tax_years/""}],""id"":""urn:tau:persistent:327355397930684535:0"",""all_ids"":[""urn:tau:persistent:327355397930684535:0""],""period"":{""media_type"":""application/vnd.net.lautus.gls.common.Period+json"",""start_date"":""2016-03-01"",""end_date"":""2017-02-28""},""name"":""2017"",""open"":true},""contributions"":{""media_type"":""application/vnd.net.lautus.gls.common.UnpaginatedList+json"",""total"":1,""elements"":[{""media_type"":""application/vnd.net.lautus.gls.instruction.common.contribution.Contribution+json"",""instruction"":{""media_type"":""application/vnd.net.lautus.gls.common.Reference+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/instructions/lump_sum_contributions/urn:tau:persistent:209417382849710543:0""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""last_closed_request"",""href"":""https://tau-gfa-production.lautus.net/rest/requests/urn:tau:persistent:209698857826421200:0""}],""id"":""urn:tau:persistent:209417382849710543:0"",""all_ids"":[""urn:tau:persistent:209417382849710543:0"",""urn:tau:natural:instruction:270039""],""text"":""Single Investment (270039)""},""instruction_type"":""Premium Instruction"",""instruction_sub_type"":""Single Investment"",""instruction_state"":""Done"",""premium_date"":""2016-11-04"",""cash_in_date"":""2016-11-12"",""premium"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""30000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}}}],""links"":null},""lifetime_total"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""30000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}},""year_total"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""30000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}}},{""media_type"":""application/vnd.net.lautus.gls.instruction.common.contribution.TaxYearContributions+json"",""tax_year"":{""media_type"":""application/vnd.net.lautus.gls.taxyear.TaxYear+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/tax_years/""}],""id"":""urn:tau:persistent:327355397930684535:0"",""all_ids"":[""urn:tau:persistent:327355397930684535:0""],""period"":{""media_type"":""application/vnd.net.lautus.gls.common.Period+json"",""start_date"":""2017-03-01"",""end_date"":""2018-02-28""},""name"":""2018"",""open"":true},""contributions"":{""media_type"":""application/vnd.net.lautus.gls.common.UnpaginatedList+json"",""total"":1,""elements"":[{""media_type"":""application/vnd.net.lautus.gls.instruction.common.contribution.Contribution+json"",""instruction"":{""media_type"":""application/vnd.net.lautus.gls.common.Reference+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/instructions/lump_sum_contributions/urn:tau:persistent:209417382849710543:0""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""last_closed_request"",""href"":""https://tau-gfa-production.lautus.net/rest/requests/urn:tau:persistent:209698857826421200:0""}],""id"":""urn:tau:persistent:209417382849710543:0"",""all_ids"":[""urn:tau:persistent:209417382849710543:0"",""urn:tau:natural:instruction:270039""],""text"":""Single Investment (270039)""},""instruction_type"":""Premium Instruction"",""instruction_sub_type"":""Single Investment"",""instruction_state"":""Done"",""premium_date"":""2017-11-04"",""cash_in_date"":""2017-11-12"",""premium"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""30000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}}}],""links"":null},""lifetime_total"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""60000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}},""year_total"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""30000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}}}],""links"":null}"
    Dim tax_free_contributions = CSLib.API.GlobalAPI.Models.tax_free_contributions.ReadJSON(json)
    Dim AnnualTotal As Decimal = 0
    Dim LifetimeTotal As Decimal = 0
    If tax_free_contributions IsNot Nothing Then
      tax_free_contributions.GetTotals(AnnualTotal, LifetimeTotal, DateTime.Now.Date)
    End If



    Dim str = New CSLib.Scheduler.SchedulerTradeRequest()
    'str.ProcessBankAccountChanges()
    'str.SubmitRecurringContributions()

    Dim i = CSLib.Investors.Investor.GetInvestor(554)
    Dim c = CSLib.API.GlobalAPI.Contract.GetContract(i.IDNo, False)

    Dim rec = c.links("recurring_contributions")

    Dim Bank_OID = CSLib.API.GlobalAPI.Banks.GetBankAccountOID(c, i.InvestorBankDetailList.Where(Function(f) Not f.OldInd).FirstOrDefault, i, True)

    Dim irr = CSLib.API.GlobalAPI.Contract.GetContractXIRR(i.IDNo, False, New DateTime(2017, 12, 21))

    Dim sasda As New CoreShares.Service.GlobalScheduleProgram
    sasda.TestTimeUp()



    'Dim BankAccNo As String = "62638068595"
    'Dim c = CSLib.API.GlobalAPI.Contract.GetContract("8604255864086", False)
    'Dim i = CSLib.Investors.Investor.GetInvestor(523)
    'Dim x = CSLib.API.GlobalAPI.Banks.GetBankAccountOID(c, i.InvestorBankDetailList(0), i, True)

    'Dim result = CSLib.API.GlobalAPI.Contract.GetContractOptions(c.id)
    'Dim obj = System.Web.Helpers.Json.Decode(result)
    'Dim query = (From a In DirectCast(obj.payment_method_bank_accounts.elements, System.Web.Helpers.DynamicJsonArray)
    '           From b In DirectCast(a.bank_accounts.elements, System.Web.Helpers.DynamicJsonArray)
    '           Where DirectCast(b.text, String).Contains(BankAccNo)
    '           Select id = b.all_ids(0).ToString.Split(":")(3)).FirstOrDefault


    '62638068595
    'Dim i = CSLib.Investors.Investor.GetInvestor(528)
    'Dim bd = i.InvestorBankDetailList
    'Dim x = CSLib.API.GlobalAPI.Banks.GetBankAccount(bd(0), i, True)

  End Sub

  Private Sub TestCallBack()

    Dim str = InputBox("Callback string")

    Dim cmd As Singular.CommandProc = New Singular.CommandProc("CmdProcs.cmdStoreHTTPResponse", "@Response", str)
    Dim obj As CSLib.API.ThisIsMe.CallBacks.VerificationStatusChange() = Nothing
    Try
      obj = Newtonsoft.Json.JsonConvert.DeserializeObject(Of CSLib.API.ThisIsMe.CallBacks.VerificationStatusChange())(str)
    Catch ex As Exception

    End Try
    Dim InvestorFICAStatusIDIdentity As Integer? = Nothing
    Dim InvestorFICAStatusIDAddress As Integer? = Nothing

    If obj IsNot Nothing AndAlso obj.Count > 0 AndAlso obj(0).triggered_alert = CSLib.API.ThisIsMeAPI.AlertType.WHEN_USER_UPDATES_SPECIFIED_MODULE_IN_PROFILE AndAlso
      obj(0).info IsNot Nothing AndAlso obj(0).info.update_type.StartsWith(CSLib.API.ThisIsMeAPI.AlertType.USER_MODULE_STATUS_CHANGE) Then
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
    'cmd.Execute()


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