Public Class frmGlobalAPITest

  Public Sub New()

    ' This call is required by the designer.
    InitializeComponent()

    ' Add any initialization after the InitializeComponent() call.
    'Singular.Settings.SetConnectionString("server=singularjhbdev3\sql16;Integrated Security=true;database=CoreShares;uid=acronwright;password=cronwright")
    Singular.Settings.SetConnectionString("server=SINGULARJHBDEV3\SQL14;Integrated Security=true;database=CoreShares_Dev")

  End Sub

  Private Sub Button1_Click(sender As Object, e As EventArgs) Handles ubtGlobal.Click

    Dim json As String = "{""media_type"":""application/vnd.net.lautus.gls.common.UnpaginatedList+json"",""total"":1,""elements"":[{""media_type"":""application/vnd.net.lautus.gls.instruction.common.contribution.TaxYearContributions+json"",""tax_year"":{""media_type"":""application/vnd.net.lautus.gls.taxyear.TaxYear+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/tax_years/""}],""id"":""urn:tau:persistent:327355398189532694:0"",""all_ids"":[""urn:tau:persistent:327355398189532694:0""],""period"":{""media_type"":""application/vnd.net.lautus.gls.common.Period+json"",""start_date"":""2017-03-01"",""end_date"":""2018-02-28""},""name"":""2018"",""open"":true},""contributions"":{""media_type"":""application/vnd.net.lautus.gls.common.UnpaginatedList+json"",""total"":3,""elements"":[{""media_type"":""application/vnd.net.lautus.gls.instruction.common.contribution.Contribution+json"",""instruction"":{""media_type"":""application/vnd.net.lautus.gls.common.Reference+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/instructions/lump_sum_contributions/urn:tau:persistent:209417383246732807:0""}],""id"":""urn:tau:persistent:209417383246732807:0"",""all_ids"":[""urn:tau:persistent:209417383246732807:0"",""urn:tau:natural:instruction:571124""],""text"":""Recurring Investment (571124)""},""instruction_type"":""Premium Instruction"",""instruction_sub_type"":""Recurring Investment"",""instruction_state"":""Done"",""premium_date"":""2017-12-01"",""cash_in_date"":""2017-12-01"",""premium"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""1000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}}},{""media_type"":""application/vnd.net.lautus.gls.instruction.common.contribution.Contribution+json"",""instruction"":{""media_type"":""application/vnd.net.lautus.gls.common.Reference+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/instructions/lump_sum_contributions/urn:tau:persistent:209417383287019798:0""}],""id"":""urn:tau:persistent:209417383287019798:0"",""all_ids"":[""urn:tau:persistent:209417383287019798:0"",""urn:tau:natural:instruction:606356""],""text"":""Recurring Investment (606356)""},""instruction_type"":""Premium Instruction"",""instruction_sub_type"":""Recurring Investment"",""instruction_state"":""Done"",""premium_date"":""2018-01-01"",""cash_in_date"":""2018-01-02"",""premium"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""1000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}}},{""media_type"":""application/vnd.net.lautus.gls.instruction.common.contribution.Contribution+json"",""instruction"":{""media_type"":""application/vnd.net.lautus.gls.common.Reference+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/instructions/lump_sum_contributions/urn:tau:persistent:209417383325468889:0""}],""id"":""urn:tau:persistent:209417383325468889:0"",""all_ids"":[""urn:tau:persistent:209417383325468889:0"",""urn:tau:natural:instruction:636763""],""text"":""Recurring Investment (636763)""},""instruction_type"":""Premium Instruction"",""instruction_sub_type"":""Recurring Investment"",""instruction_state"":""Done"",""premium_date"":""2018-02-01"",""cash_in_date"":""2018-02-01"",""premium"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""1000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}}}],""links"":null},""lifetime_total"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""3000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}},""year_total"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""3000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}}}],""links"":null}"
    json = "{""media_type"":""application/vnd.net.lautus.gls.common.UnpaginatedList+json"",""total"":1,""elements"":[{""media_type"":""application/vnd.net.lautus.gls.instruction.common.contribution.TaxYearContributions+json"",""tax_year"":{""media_type"":""application/vnd.net.lautus.gls.taxyear.TaxYear+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/tax_years/""}],""id"":""urn:tau:persistent:327355397930684535:0"",""all_ids"":[""urn:tau:persistent:327355397930684535:0""],""period"":{""media_type"":""application/vnd.net.lautus.gls.common.Period+json"",""start_date"":""2016-03-01"",""end_date"":""2017-02-28""},""name"":""2017"",""open"":true},""contributions"":{""media_type"":""application/vnd.net.lautus.gls.common.UnpaginatedList+json"",""total"":1,""elements"":[{""media_type"":""application/vnd.net.lautus.gls.instruction.common.contribution.Contribution+json"",""instruction"":{""media_type"":""application/vnd.net.lautus.gls.common.Reference+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/instructions/lump_sum_contributions/urn:tau:persistent:209417382849710543:0""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""last_closed_request"",""href"":""https://tau-gfa-production.lautus.net/rest/requests/urn:tau:persistent:209698857826421200:0""}],""id"":""urn:tau:persistent:209417382849710543:0"",""all_ids"":[""urn:tau:persistent:209417382849710543:0"",""urn:tau:natural:instruction:270039""],""text"":""Single Investment (270039)""},""instruction_type"":""Premium Instruction"",""instruction_sub_type"":""Single Investment"",""instruction_state"":""Done"",""premium_date"":""2016-11-04"",""cash_in_date"":""2016-11-12"",""premium"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""30000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}}}],""links"":null},""lifetime_total"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""30000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}},""year_total"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""30000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}}}],""links"":null}"
    json = "{""media_type"":""application/vnd.net.lautus.gls.common.UnpaginatedList+json"",""total"":0,""elements"":[],""links"":null}"
    json = "{""media_type"":""application/vnd.net.lautus.gls.common.UnpaginatedList+json"",""total"":1,""elements"":[{""media_type"":""application/vnd.net.lautus.gls.instruction.common.contribution.TaxYearContributions+json"",""tax_year"":{""media_type"":""application/vnd.net.lautus.gls.taxyear.TaxYear+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/tax_years/""}],""id"":""urn:tau:persistent:327355397930684535:0"",""all_ids"":[""urn:tau:persistent:327355397930684535:0""],""period"":{""media_type"":""application/vnd.net.lautus.gls.common.Period+json"",""start_date"":""2016-03-01"",""end_date"":""2017-02-28""},""name"":""2017"",""open"":true},""contributions"":{""media_type"":""application/vnd.net.lautus.gls.common.UnpaginatedList+json"",""total"":1,""elements"":[{""media_type"":""application/vnd.net.lautus.gls.instruction.common.contribution.Contribution+json"",""instruction"":{""media_type"":""application/vnd.net.lautus.gls.common.Reference+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/instructions/lump_sum_contributions/urn:tau:persistent:209417382849710543:0""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""last_closed_request"",""href"":""https://tau-gfa-production.lautus.net/rest/requests/urn:tau:persistent:209698857826421200:0""}],""id"":""urn:tau:persistent:209417382849710543:0"",""all_ids"":[""urn:tau:persistent:209417382849710543:0"",""urn:tau:natural:instruction:270039""],""text"":""Single Investment (270039)""},""instruction_type"":""Premium Instruction"",""instruction_sub_type"":""Single Investment"",""instruction_state"":""Done"",""premium_date"":""2016-11-04"",""cash_in_date"":""2016-11-12"",""premium"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""30000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}}}],""links"":null},""lifetime_total"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""30000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}},""year_total"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""30000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}}},{""media_type"":""application/vnd.net.lautus.gls.instruction.common.contribution.TaxYearContributions+json"",""tax_year"":{""media_type"":""application/vnd.net.lautus.gls.taxyear.TaxYear+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/tax_years/""}],""id"":""urn:tau:persistent:327355397930684535:0"",""all_ids"":[""urn:tau:persistent:327355397930684535:0""],""period"":{""media_type"":""application/vnd.net.lautus.gls.common.Period+json"",""start_date"":""2017-03-01"",""end_date"":""2018-02-28""},""name"":""2018"",""open"":true},""contributions"":{""media_type"":""application/vnd.net.lautus.gls.common.UnpaginatedList+json"",""total"":1,""elements"":[{""media_type"":""application/vnd.net.lautus.gls.instruction.common.contribution.Contribution+json"",""instruction"":{""media_type"":""application/vnd.net.lautus.gls.common.Reference+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/instructions/lump_sum_contributions/urn:tau:persistent:209417382849710543:0""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""last_closed_request"",""href"":""https://tau-gfa-production.lautus.net/rest/requests/urn:tau:persistent:209698857826421200:0""}],""id"":""urn:tau:persistent:209417382849710543:0"",""all_ids"":[""urn:tau:persistent:209417382849710543:0"",""urn:tau:natural:instruction:270039""],""text"":""Single Investment (270039)""},""instruction_type"":""Premium Instruction"",""instruction_sub_type"":""Single Investment"",""instruction_state"":""Done"",""premium_date"":""2017-11-04"",""cash_in_date"":""2017-11-12"",""premium"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""30000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}}}],""links"":null},""lifetime_total"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""60000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}},""year_total"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""30000.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""ZAR"",""display_format"":""R %s"",""decimal_places"":2}}}],""links"":null}"
    json = "{""media_type"":""application/vnd.net.lautus.gls.contract.Contract+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""recurring_contributions"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/recurring_contributions?date=2018-10-30""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""all_recurring_contributions"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/recurring_contributions""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""recurring_contributions_options"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/recurring_contributions/options""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""add_recurring_contributions"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/recurring_contributions""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""recurring_withdrawals"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/recurring_withdrawals?date=2018-10-30""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""all_recurring_withdrawals"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/recurring_withdrawals""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""recurring_withdrawals_options"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/recurring_withdrawals/options""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""add_recurring_withdrawals"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/recurring_withdrawals""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""cessions"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/get_cessions""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""cession_options"",""href"":""https://tau-gfa-production.lautus.net/rest/cessions/options""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""add_partial_cession"",""href"":""https://tau-gfa-production.lautus.net/rest/cessions/urn:tau:persistent:356347320885685684:0/create_partial_cession""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""add_full_cession"",""href"":""https://tau-gfa-production.lautus.net/rest/cessions/urn:tau:persistent:356347320885685684:0/create_full_cession""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""add_phase_in"",""href"":""https://tau-gfa-production.lautus.net/rest/instructions/phase_ins/""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""phase_ins_options"",""href"":""https://tau-gfa-production.lautus.net/rest/instructions/phase_ins/options?contract_id=urn%3Atau%3Apersistent%3A356347320885685684%3A0""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""add_lump_sum_contribution"",""href"":""https://tau-gfa-production.lautus.net/rest/instructions/lump_sum_contributions/""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""lump_sum_contribution_options"",""href"":""https://tau-gfa-production.lautus.net/rest/instructions/lump_sum_contributions/options?contract_id=urn%3Atau%3Apersistent%3A356347320885685684%3A0""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""create_withdrawal"",""href"":""https://tau-gfa-production.lautus.net/rest/instructions/withdrawals/""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""withdrawal_options"",""href"":""https://tau-gfa-production.lautus.net/rest/instructions/withdrawals/options?contract_id=urn%3Atau%3Apersistent%3A356347320885685684%3A0""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""create_switch"",""href"":""https://tau-gfa-production.lautus.net/rest/instructions/switches/""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""switch_options"",""href"":""https://tau-gfa-production.lautus.net/rest/instructions/switches/options?contract_id=urn%3Atau%3Apersistent%3A356347320885685684%3A0""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""create_rebalance"",""href"":""https://tau-gfa-production.lautus.net/rest/instructions/rebalances/""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""rebalance_options"",""href"":""https://tau-gfa-production.lautus.net/rest/instructions/rebalances/options?contract_id=urn%3Atau%3Apersistent%3A356347320885685684%3A0""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""beneficiary_configuration"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/get_beneficiary_allocation""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""change_beneficiary_allocation"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/change_beneficiary_allocation""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""dependant_configuration"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/get_dependant_configuration""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""change_dependant_configuration"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/change_dependants""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""investment_name_options"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/investment_name/options""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""investment_name"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/investment_name""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""change_investment_name"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/change_investment_name""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""instructions"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/instructions""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""dependants"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/dependants""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""portfolio_available"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/portfolio/available/?date=2018-10-30&cash=No""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""portfolio_total"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/portfolio/total/?date=2018-10-30&cash=No""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""portfolio_available_including_cash"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/portfolio/available/?date=2018-10-30&cash=Yes""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""portfolio_total_including_cash"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/portfolio/total/?date=2018-10-30&cash=Yes""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""advisors"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/advisors?date=2018-10-30""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""agency"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/agency""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""premium_clearance"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/premium_clearance""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""account_breakdown"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/account_breakdown?start_date=2018-10-01&end_date=2018-10-30&start=0&limit=10""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""summary_statement_pdf"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/contract_summary_statement_pdf?contract_id=urn%3Atau%3Apersistent%3A356347320885685684%3A0&start_date=2018-10-01&end_date=2018-10-30""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""detailed_statement_pdf"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/contract_detailed_statement_pdf?contract_id=urn%3Atau%3Apersistent%3A356347320885685684%3A0&start_date=2018-10-01&end_date=2018-10-30""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""statement_data"",""href"":""https://tau-gfa-production.lautus.net/rest/statements/data/investor/urn:tau:persistent:356347320885685684:0?end_date=2018-10-30&start_date=2018-10-01""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""statement-data"",""href"":""https://tau-gfa-production.lautus.net/rest/statements-data/investor/urn:tau:persistent:356347320885685684:0?end_date=2018-10-30&start_date=2018-10-01""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""fund_raising_strategies"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/fund_raising_strategies""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""fee_configuration"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/fee_configuration""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""fee_change_set_options"",""href"":""https://tau-gfa-production.lautus.net/rest/fees/options?contract_id=urn%3Atau%3Apersistent%3A356347320885685684%3A0&effective_date=2018-10-30""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""add_fee_change_set"",""href"":""https://tau-gfa-production.lautus.net/rest/fees/""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""xirr"",""href"":""https://tau-gfa-production.lautus.net/rest/contracts/urn:tau:persistent:356347320885685684:0/xirr?end_date=2018-10-30&start_date=2017-06-05""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""last_closed_request"",""href"":""https://tau-gfa-production.lautus.net/rest/requests/urn:tau:persistent:119908340448734645:0""}],""id"":""urn:tau:persistent:356347320885685684:0"",""all_ids"":[""urn:tau:persistent:356347320885685684:0"",""urn:tau:natural:contract:COR201706050002""],""number"":""COR201706050002"",""product_name"":""Coreshares Investment Plan"",""structure_path"":{""media_type"":""application/vnd.net.lautus.gls.contract.IFAStructurePath+json"",""structure_path"":{""media_type"":""application/vnd.net.lautus.gls.common.UnpaginatedList+json"",""total"":2,""elements"":[{""media_type"":""application/vnd.net.lautus.gls.common.Reference+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/party/intermediaries/urn:tau:persistent:102738366573923593:0""}],""id"":""urn:tau:persistent:102738366573923593:0"",""all_ids"":[""urn:tau:persistent:102738366573923593:0"",""urn:tau:natural:agency:6336""],""text"":""CoreShares FSG (6336)""},{""media_type"":""application/vnd.net.lautus.gls.common.Reference+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/party/intermediaries/urn:tau:persistent:102738366573923626:0""}],""id"":""urn:tau:persistent:102738366573923626:0"",""all_ids"":[""urn:tau:persistent:102738366573923626:0"",""urn:tau:natural:agency:6337""],""text"":""CoreShares Asset Management (6337)""}],""links"":null}},""ifa_effective_rate"":{""media_type"":""application/vnd.net.lautus.gls.common.Amount+json"",""number"":""0.00"",""unit"":{""media_type"":""application/vnd.net.lautus.gls.common.Unit+json"",""code"":""Percent"",""display_format"":""%s%%"",""decimal_places"":2}},""maturity_date"":null,""status"":""Done"",""investor"":{""media_type"":""application/vnd.net.lautus.gls.common.Reference+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/role/investors/urn:tau:persistent:100205092078988703:0""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""contracts"",""href"":""https://tau-gfa-production.lautus.net/rest/role/investors/urn:tau:persistent:100205092078988703:0/contracts""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""contract_groups"",""href"":""https://tau-gfa-production.lautus.net/rest/role/investors/urn:tau:persistent:100205092078988703:0/contract_groups""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""tax_free_contributions"",""href"":""https://tau-gfa-production.lautus.net/rest/role/investors/urn:tau:persistent:100205092078988703:0/tax_free_contributions""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""update_delivery_preferences"",""href"":""https://tau-gfa-production.lautus.net/rest/role/investors/urn:tau:persistent:100205092078988703:0/update_delivery_preference""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""tax_residences"",""href"":""https://tau-gfa-production.lautus.net/rest/role/investors/urn:tau:persistent:100205092078988703:0/tax_residences/""}],""id"":""urn:tau:persistent:100205092078988703:0"",""all_ids"":[""urn:tau:persistent:100205092078988703:0""],""text"":""Bronwyn Lehmann""},""product"":{""media_type"":""application/vnd.net.lautus.gls.common.Reference+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/products/urn:tau:persistent:334110797419310906:0""}],""id"":""urn:tau:persistent:334110797419310906:0"",""all_ids"":[""urn:tau:persistent:334110797419310906:0"",""urn:tau:natural:product:Coreshares Investment Plan""],""text"":""Coreshares Investment Plan""},""fee_structure_name"":{""media_type"":""application/vnd.net.lautus.gls.common.Reference+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/test/importing/urn:tau:persistent:118219490293005453:0""}],""id"":""urn:tau:persistent:118219490293005453:0"",""all_ids"":[""urn:tau:persistent:118219490293005453:0"",""urn:tau:natural:fee_structure_name:Coreshares Retail""],""text"":""Coreshares Retail""},""fee_split"":{""media_type"":""application/vnd.net.lautus.gls.common.Reference+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/test/importing/urn:tau:persistent:119063915223141722:0""}],""id"":""urn:tau:persistent:119063915223141722:0"",""all_ids"":[""urn:tau:persistent:119063915223141722:0"",""urn:tau:natural:fee_split:6338:CoreShares Direct""],""text"":""CoreShares Direct""},""ifa"":{""media_type"":""application/vnd.net.lautus.gls.common.Reference+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/party/ifas/urn:tau:persistent:105553116341030030:0""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""agency"",""href"":""https://tau-gfa-production.lautus.net/rest/party/ifas/urn:tau:persistent:105553116341030030:0/agency""},{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""requests"",""href"":""https://tau-gfa-production.lautus.net/rest/party/ifas/urn:tau:persistent:105553116341030030:0/requests""}],""id"":""urn:tau:persistent:105553116341030030:0"",""all_ids"":[""urn:tau:persistent:105553116341030030:0"",""urn:tau:natural:ifa:6338""],""text"":""Direct CoreShares (6338)""},""ifa_consultant"":{""media_type"":""application/vnd.net.lautus.gls.common.Reference+json"",""links"":[],""id"":""urn:tau:persistent:104990166405841429:0"",""all_ids"":[""urn:tau:persistent:104990166405841429:0""],""text"":""Direct CoreShares""},""ifa_mandate"":{""media_type"":""application/vnd.net.lautus.gls.common.Reference+json"",""links"":[],""id"":""urn:tau:persistent:19140298416325374:0"",""all_ids"":[""urn:tau:persistent:19140298416325374:0"",""urn:tau:natural:ifa_mandate:NONE""],""text"":""NONE""},""agency"":{""media_type"":""application/vnd.net.lautus.gls.common.Reference+json"",""links"":[{""media_type"":""application/vnd.net.lautus.gls.common.Link+json"",""rel"":""self"",""href"":""https://tau-gfa-production.lautus.net/rest/party/intermediaries/urn:tau:persistent:102738366573923626:0""}],""id"":""urn:tau:persistent:102738366573923626:0"",""all_ids"":[""urn:tau:persistent:102738366573923626:0"",""urn:tau:natural:agency:6337""],""text"":""CoreShares Asset Management (6337)""},""commencement_date"":""2017-06-05"",""allows_recurring_withdrawal_configuration"":false,""has_recurring_withdrawal_configuration"":false,""allows_recurring_contribution_configuration"":false,""has_recurring_contribution_configuration"":false,""allows_annuity_payment_configuration"":false,""has_annuity_payment_configuration"":false,""contract_group_number"":null}"

    Singular.Web.Security.WebPrinciple(Of ETLib.Security.ETIdentity).Login("superu", "p", Singular.Web.Security.AuthType.WindowsAuth)

    Dim contSummary = ETLib.API.GlobalAPI.Contract.GetContractSummary("8301110291089", 1)
    Dim inv = ETLib.Investors.Investor.GetInvestor(1144)
    ETLib.API.GlobalAPI.Contract.CheckContract(inv, 1311, True)


    Dim tax_free_contributions As Object

    'Exit Sub

    Dim AnnualTotal As Decimal = 0
    Dim LifetimeTotal As Decimal = 0
    If tax_free_contributions IsNot Nothing Then
      tax_free_contributions.GetTotals(AnnualTotal, LifetimeTotal, DateTime.Now.Date)
    End If

hell:
    Try
      Dim str = New ETLib.Scheduler.SchedulerTradeRequest()
      'str.ProcessBankAccountChanges()
      'str.SubmitRecurringContributions()
      str.SubmitTradesToGlobal()
    Catch ex As Exception
      GoTo hell
    End Try


    Dim i = ETLib.Investors.Investor.GetInvestor(554)
    Dim c = ETLib.API.GlobalAPI.Contract.GetContractSummary(i.IDNo, 1)

    Dim rec = c.links("recurring_contributions")

    Dim Bank_OID = ETLib.API.GlobalAPI.Banks.GetBankAccountOID(c, i.InvestorBankDetailList.Where(Function(f) Not f.OldInd).FirstOrDefault, i, True)

    Dim irr = ETLib.API.GlobalAPI.Contract.GetContractXIRR(i.IDNo, False, New DateTime(2017, 12, 21))

    Dim sasda As New EtfSA.Service.GlobalScheduleProgram
    sasda.TestTimeUp()



    'Dim BankAccNo As String = "62638068595"
    'Dim c = ETLib.API.GlobalAPI.Contract.GetContract("8604255864086", False)
    'Dim i = ETLib.Investors.Investor.GetInvestor(523)
    'Dim x = ETLib.API.GlobalAPI.Banks.GetBankAccountOID(c, i.InvestorBankDetailList(0), i, True)

    'Dim result = ETLib.API.GlobalAPI.Contract.GetContractOptions(c.id)
    'Dim obj = System.Web.Helpers.Json.Decode(result)
    'Dim query = (From a In DirectCast(obj.payment_method_bank_accounts.elements, System.Web.Helpers.DynamicJsonArray)
    '           From b In DirectCast(a.bank_accounts.elements, System.Web.Helpers.DynamicJsonArray)
    '           Where DirectCast(b.text, String).Contains(BankAccNo)
    '           Select id = b.all_ids(0).ToString.Split(":")(3)).FirstOrDefault


    '62638068595
    'Dim i = ETLib.Investors.Investor.GetInvestor(528)
    'Dim bd = i.InvestorBankDetailList
    'Dim x = ETLib.API.GlobalAPI.Banks.GetBankAccount(bd(0), i, True)

  End Sub

  Private Sub TestCallBack()

    Dim str = InputBox("Callback string")

    Dim cmd As Singular.CommandProc = New Singular.CommandProc("CmdProcs.cmdStoreHTTPResponse", "@Response", str)
    Dim obj As ETLib.API.ThisIsMe.CallBacks.VerificationStatusChange() = Nothing
    Try
      obj = Newtonsoft.Json.JsonConvert.DeserializeObject(Of ETLib.API.ThisIsMe.CallBacks.VerificationStatusChange())(str)
    Catch ex As Exception

    End Try
    Dim InvestorFICAStatusIDIdentity As Integer? = Nothing
    Dim InvestorFICAStatusIDAddress As Integer? = Nothing
    Dim InvestorFICAStatusIDTaxNumber As Integer? = Nothing

    If obj IsNot Nothing AndAlso obj.Count > 0 AndAlso obj(0).triggered_alert = ETLib.API.ThisIsMeAPI.AlertType.WHEN_USER_UPDATES_SPECIFIED_MODULE_IN_PROFILE AndAlso
      obj(0).info IsNot Nothing AndAlso obj(0).info.update_type.StartsWith(ETLib.API.ThisIsMeAPI.AlertType.USER_MODULE_STATUS_CHANGE) Then
      If obj(0).info.update_to = ETLib.API.ThisIsMeAPI.VERIFIVATION_STATUS.VS1 Then
        If obj(0).info.module = ETLib.API.ThisIsMeAPI.ModuleTypeNames.identity Then InvestorFICAStatusIDIdentity = ETLib.CommonData.Enums.InvestorFICAStatus.Approved
        If obj(0).info.module = ETLib.API.ThisIsMeAPI.ModuleTypeNames.address Then InvestorFICAStatusIDAddress = ETLib.CommonData.Enums.InvestorFICAStatus.Approved
      Else
        If obj(0).info.module = ETLib.API.ThisIsMeAPI.ModuleTypeNames.identity Then InvestorFICAStatusIDIdentity = ETLib.CommonData.Enums.InvestorFICAStatus.Rejected
        If obj(0).info.module = ETLib.API.ThisIsMeAPI.ModuleTypeNames.address Then InvestorFICAStatusIDAddress = ETLib.CommonData.Enums.InvestorFICAStatus.Rejected
      End If
      Dim cProc As New Singular.CommandProc("[CmdProcs].[cmdUpdateFicaStatus]")
      cProc.Parameters.AddWithValue("@InvestorID", DBNull.Value)
      cProc.Parameters.AddWithValue("@InvestorFICAStatusIDIdentity", Singular.Misc.NothingDBNull(InvestorFICAStatusIDIdentity))
      cProc.Parameters.AddWithValue("@InvestorFICAStatusIDAddress", Singular.Misc.NothingDBNull(InvestorFICAStatusIDAddress))
      cProc.Parameters.AddWithValue("@InvestorFICAStatusIDTaxNumber", Singular.Misc.NothingDBNull(InvestorFICAStatusIDTaxNumber))

      cProc.Parameters.AddWithValue("@ErrorMessage", "")
      cProc.Parameters.AddWithValue("@tim_id", obj(0).tim_id)
      cProc = cProc.Execute()
    End If
    'cmd.Execute()


  End Sub

  Private Sub ubtThisIsMe_Click(sender As Object, e As EventArgs) Handles ubtThisIsMe.Click

    Dim i = ETLib.Investors.Investor.GetInvestor(CInt(InputBox("InvestorID")))

    ETLib.API.ThisIsMeAPI.DeleteAlert(i.EmailAddress, "")

    Dim InvDocs = ETLib.Investors.InvestorDocumentList.GetInvestorDocumentList(i.InvestorID)
    Dim id_doc = InvDocs.Where(Function(f) f.DocumentTypeID = ETLib.CommonData.Enums.DocumentType.Identity).FirstOrDefault
    Dim id_file As ETLib.API.ThisIsMeAPI.ThisIsMeFile = Nothing
    If id_doc IsNot Nothing Then
      Dim Document = Singular.Documents.Document.GetDocument(id_doc.DocumentID)
      IO.File.WriteAllBytes(Document.DocumentName, Document.Document)
      id_file = New ETLib.API.ThisIsMeAPI.ThisIsMeFile(ETLib.API.ThisIsMeAPI.module.identity, Document.Document, Document.DocumentName)
    End If
    Dim address_doc = InvDocs.Where(Function(f) f.DocumentTypeID = ETLib.CommonData.Enums.DocumentType.ProofOfAddress).FirstOrDefault
    Dim address_file As ETLib.API.ThisIsMeAPI.ThisIsMeFile = Nothing
    If address_doc IsNot Nothing Then
      Dim Document = Singular.Documents.Document.GetDocument(address_doc.DocumentID)
      IO.File.WriteAllBytes(Document.DocumentName, Document.Document)
      address_file = New ETLib.API.ThisIsMeAPI.ThisIsMeFile(ETLib.API.ThisIsMeAPI.module.address, Document.Document, Document.DocumentName)
    End If
    Dim Province = ""
    If i.ProvinceID <> 0 Then Province = ETLib.Maintenance.ROProvinceList.GetROProvinceList.GetItem(i.ProvinceID).Province

    Dim tax_doc = InvDocs.Where(Function(f) f.DocumentTypeID = ETLib.CommonData.Enums.DocumentType.TaxDocument).FirstOrDefault
    Dim tax_file As ETLib.API.ThisIsMeAPI.ThisIsMeFile = Nothing
    If tax_doc IsNot Nothing Then
      Dim Document = Singular.Documents.Document.GetDocument(tax_doc.DocumentID)
      IO.File.WriteAllBytes(Document.DocumentName, Document.Document)
      tax_file = New ETLib.API.ThisIsMeAPI.ThisIsMeFile(ETLib.API.ThisIsMeAPI.module.address, Document.Document, Document.DocumentName)
    End If
    'MsgBox(i.ToString)

    Dim check = ETLib.API.ThisIsMeAPI.IDCheck(i.IDNo)

    Dim ir As ETLib.API.ThisIsMeAPI.InviteResponse = ETLib.API.ThisIsMeAPI.Invite(i.FirstName, i.Surname, i.EmailAddress, i.Gender, i.Title, ETLib.API.ThisIsMeAPI.CallbackURL, "", "", "")
    If ir Is Nothing Then
      ir = New ETLib.API.ThisIsMeAPI.InviteResponse
      ir.response = New ETLib.API.ThisIsMeAPI.InviteResponse.ResponseObjectClass
      ir.response.tim_id = i.tim_id
    Else
      i.tim_id = ir.response.tim_id
      i = i.SaveDirectly
    End If

    Dim r = ETLib.API.ThisIsMeAPI.AppendAddressModule(ir.response.tim_id, i.EmailAddress, i.PostalCode, i.AddressLine1, i.AddressLine2, i.Suburb, i.City, Province, "South Africa", address_file)
    r = ETLib.API.ThisIsMeAPI.AppendIdentityModule(ir.response.tim_id, i.EmailAddress, i.IDNo, id_file)
    r = ETLib.API.ThisIsMeAPI.AppendTaxModule(ir.response.tim_id, i.EmailAddress, i.TaxNumber, tax_file)

    TestCallBack()

    'ETLib.API.ThisIsMeAPI.TokenConfirmation("TIM_75147024-53E709EE-347CBA8F", "87E4D994-28822EB8-9710DF53")
    ETLib.API.ThisIsMeAPI.AddAlert("acronwright@singular.co.za", ETLib.API.ThisIsMeAPI.AlertType.WHEN_A_USERS_VERIFICATION_STATUS_CHANGES, "TIM_1EB2863F-D6B107B1-98F5C1A0")
    ETLib.API.ThisIsMeAPI.AddAlert("acronwright@singular.co.za", ETLib.API.ThisIsMeAPI.AlertType.WHEN_USER_ADDS_SPECIFIED_MODULE_TO_PROFILE, "TIM_1EB2863F-D6B107B1-98F5C1A0", {"identity", "mobile_number", "email_address", "bank_account", "address"})
    ETLib.API.ThisIsMeAPI.AddAlert("acronwright@singular.co.za", ETLib.API.ThisIsMeAPI.AlertType.WHEN_USER_DELETES_SPECIFIED_MODULE_FROM_PROFILE, "TIM_1EB2863F-D6B107B1-98F5C1A0", {"identity", "mobile_number", "email_address", "bank_account", "address"})
    ETLib.API.ThisIsMeAPI.AddAlert("acronwright@singular.co.za", ETLib.API.ThisIsMeAPI.AlertType.WHEN_USER_UPDATES_SPECIFIED_MODULE_IN_PROFILE, "TIM_1EB2863F-D6B107B1-98F5C1A0", {"identity", "mobile_number", "email_address", "bank_account", "address"})

    Dim modules As New List(Of ETLib.API.ThisIsMeAPI.PersonRequestBase.c_modulebase)
    modules.Add(New ETLib.API.ThisIsMeAPI.PersonRequestBase.c_email_address() With {.email_address = "acronwright@gmail.com"})
    ETLib.API.ThisIsMeAPI.Update("TIM_1EB2863F-D6B107B1-98F5C1A0", modules.ToArray)

    'MsgBox(Singular.Settings.ConnectionString)
    ETLib.API.ThisIsMeAPI.GetAlertsList()
    ETLib.API.ThisIsMeAPI.VerificationStatus("TIM_1EB2863F-D6B107B1-98F5C1A0", "8303195068085")
    ETLib.API.ThisIsMeAPI.TokenConfirmation("TIM_1EB2863F-D6B107B1-98F5C1A0", "299153D7-12FB74A3-479F991D")
    Exit Sub

    ETLib.Integration.InvestorIntegration.CheckVerificationStatus(ETLib.Investors.Investor.GetInvestor(CInt(InputBox("InvestorID"))))



    Dim filename As String = "Andrew Cronwright ID.pdf"
    Dim files As New List(Of ETLib.API.ThisIsMeAPI.ThisIsMeFile)
    files.Add(New ETLib.API.ThisIsMeAPI.ThisIsMeFile(ETLib.API.ThisIsMeAPI.module.identity, IO.File.ReadAllBytes(filename), filename))

    ETLib.API.ThisIsMeAPI.Invite("8303195068085", "Andrew", "Cronwright", "acronwright@singular.co.za", "M", "Mr",
                                 "0836523379",
                                 "1682", "2911 Midmar Drive", "Maxwell Drive", "Waterfall Country Village", "Johannesburg", "Gauteng", "South Africa",
                                 "", "", "", "",
                                 files, "", "", "", "")
    ETLib.API.ThisIsMeAPI.Append("TIM_3519F31E-A923E44D-4D751F9C")
    ETLib.API.ThisIsMeAPI.GetPerson("TIM_3519F31E-A923E44D-4D751F9C")


    ETLib.API.ThisIsMeAPI.AddAlert("acronwright@singular.co.za", ETLib.API.ThisIsMeAPI.AlertType.ON_USER_LOGIN, "TIM_8279B571-EA7A3C35-4B5789F0")
    ETLib.API.ThisIsMeAPI.AddAlert("acronwright@singular.co.za", ETLib.API.ThisIsMeAPI.AlertType.ON_USER_INFORMATION_UPDATE, "TIM_8279B571-EA7A3C35-4B5789F0")
    ETLib.API.ThisIsMeAPI.GetAvailableModulesMethods()
    ETLib.API.ThisIsMeAPI.IDCheck("8407225013084")
    ETLib.API.ThisIsMeAPI.IDCheck("8303195068085")
  End Sub

  Private Sub btnTIMCallBack_Click(sender As Object, e As EventArgs) Handles btnTIMCallBack.Click

    Dim str As String = InputBox("TIM Call back")
    str = System.Web.HttpUtility.UrlDecode(str)
    Debug.Print(str)

  End Sub

  Private Sub btnTIMCallbackData_Click(sender As Object, e As EventArgs) Handles btnTIMCallbackData.Click

    Dim str As String = InputBox("TIM Call back")
    Dim obj1 As ETLib.API.ThisIsMe.CallBacks.VerificationStatusChange() = Newtonsoft.Json.JsonConvert.DeserializeObject(Of ETLib.API.ThisIsMe.CallBacks.VerificationStatusChange())(str)
    If obj1.Count > 0 Then
      Dim FICAVerified As Boolean = False
      If obj1(0).info.update_to = ETLib.API.ThisIsMeAPI.VERIFIVATION_STATUS.VS1 Then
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

    Dim TRL As ETLib.Trades.ROTradeRequestList = ETLib.Trades.ROTradeRequestList.GetROTradeRequestList()


  End Sub

  Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
    'CreateMdsClient("")
    'TimeUp()
    Dim x As New EtfSA.Service.GlobalScheduleProgram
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

    Dim s As New EtfSA.Service.HyphenScheduleProgram
    s.TestTimeUp()

    Dim list As ETLib.HyphenVerification.HyphenVerificationList = ETLib.HyphenVerification.HyphenVerificationList.GetHyphenVerificationList(False, Nothing)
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

    list = ETLib.HyphenVerification.HyphenVerificationList.GetHyphenVerificationList(Nothing, False)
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