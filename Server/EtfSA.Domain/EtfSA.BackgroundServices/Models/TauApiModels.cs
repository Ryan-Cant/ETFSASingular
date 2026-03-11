namespace EtfSA.BackgroundServices.Models;

using System.Collections.Generic;
using System.Text.Json.Serialization;

// ──────────────────────────────────────────────────────────
// TAU API data-transfer objects
//
// Shared JSON data contracts used by GlobalScheduleProgram and
// related scheduled programs to communicate with the TAU Global API.
// ──────────────────────────────────────────────────────────

// ── Common ───────────────────────────────────────────────

internal sealed class TauRef
{
  [JsonPropertyName("media_type")]
  public string MediaType { get; set; } = "application/vnd.net.lautus.gls.common.Reference+json";

  [JsonPropertyName("id")]
  public string Id { get; set; } = string.Empty;
}

internal sealed class TauUnit
{
  [JsonPropertyName("media_type")]
  public string MediaType { get; set; } = "application/vnd.net.lautus.gls.common.Unit+json";

  [JsonPropertyName("code")]
  public string Code { get; set; } = string.Empty;
}

internal sealed class TauAmount
{
  [JsonPropertyName("media_type")]
  public string MediaType { get; set; } = "application/vnd.net.lautus.gls.common.Amount+json";

  [JsonPropertyName("number")]
  public string Number { get; set; } = string.Empty;

  [JsonPropertyName("unit")]
  public TauUnit Unit { get; set; } = new();
}

internal sealed class TauLink
{
  [JsonPropertyName("rel")]
  public string? Rel { get; set; }

  [JsonPropertyName("href")]
  public string? Href { get; set; }
}

internal sealed class TauLinksResponse
{
  [JsonPropertyName("links")]
  public List<TauLink> Links { get; set; } = [];
}

// ── Investable ───────────────────────────────────────────

internal sealed class TauInvestableSelections
{
  [JsonPropertyName("media_type")]
  public string MediaType { get; set; } = "application/vnd.net.lautus.gls.common.UnpaginatedList+json";

  [JsonPropertyName("elements")]
  public List<TauInvestableElement> Elements { get; set; } = [];
}

internal sealed class TauInvestableElement
{
  [JsonPropertyName("media_type")]
  public string MediaType { get; set; } = "application/vnd.net.lautus.gls.instrument.InvestableSelection+json";

  [JsonPropertyName("investable")]
  public TauRef Investable { get; set; } = new();

  [JsonPropertyName("percentage_allocation")]
  public TauAmount PercentageAllocation { get; set; } = new();
}

internal sealed class TauInvestableChoice
{
  [JsonPropertyName("media_type")]
  public string MediaType { get; set; } = "application/vnd.net.lautus.gls.investmentchoice.InvestableChoice+json";

  [JsonPropertyName("investable_selections")]
  public TauInvestableSelections InvestableSelections { get; set; } = new();
}

// ── Lump-sum ─────────────────────────────────────────────

internal sealed class TauLumpSumRequest
{
  [JsonPropertyName("media_type")]
  public string MediaType { get; set; } = "application/vnd.net.lautus.gls.instruction.lumpsum.LumpSumContribution+json";

  [JsonPropertyName("instruction_owner")]
  public TauRef InstructionOwner { get; set; } = new();

  [JsonPropertyName("investable_choice")]
  public TauInvestableChoice InvestableChoice { get; set; } = new();

  [JsonPropertyName("contribution_date")]
  public string ContributionDate { get; set; } = string.Empty;

  [JsonPropertyName("contribution_type")]
  public TauRef ContributionType { get; set; } = new();

  [JsonPropertyName("instruction_type")]
  public string InstructionType { get; set; } = "Premium Instruction";

  [JsonPropertyName("lump_sum_amount")]
  public TauAmount LumpSumAmount { get; set; } = new();

  [JsonPropertyName("method_of_payment")]
  public TauRef MethodOfPayment { get; set; } = new();

  [JsonPropertyName("bank_account")]
  [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
  public TauRef? BankAccount { get; set; }

  [JsonPropertyName("deposit_date")]
  public string DepositDate { get; set; } = string.Empty;
}

// ── Withdrawal ───────────────────────────────────────────

internal sealed class TauWithdrawalRequest
{
  [JsonPropertyName("media_type")]
  public string MediaType { get; set; } = "application/vnd.net.lautus.gls.instruction.withdrawal.WithdrawalInstruction+json";

  [JsonPropertyName("instruction_owner")]
  public TauRef InstructionOwner { get; set; } = new();

  [JsonPropertyName("instruction_type")]
  public string InstructionType { get; set; } = "Withdrawal Instruction";

  [JsonPropertyName("type")]
  public TauRef Type { get; set; } = new();

  [JsonPropertyName("description")]
  public string Description { get; set; } = "Withdrawal";

  [JsonPropertyName("raise_funds")]
  public TauRaiseFunds RaiseFunds { get; set; } = new();

  [JsonPropertyName("payments")]
  public TauPayments Payments { get; set; } = new();

  [JsonPropertyName("straight_through_process")]
  public string StraightThroughProcess { get; set; } = "true";
}

internal sealed class TauRaiseFunds
{
  [JsonPropertyName("media_type")]
  public string MediaType { get; set; } = "application/vnd.net.lautus.gls.instruction.withdrawal.RaiseFunds+json";

  [JsonPropertyName("cash")]
  public TauAmount Cash { get; set; } = new() { Number = "0.00", Unit = new TauUnit { Code = "ZAR" } };

  [JsonPropertyName("fund_raising_items")]
  public TauFundRaisingItems FundRaisingItems { get; set; } = new();
}

internal sealed class TauFundRaisingItems
{
  [JsonPropertyName("media_type")]
  public string MediaType { get; set; } = "application/vnd.net.lautus.gls.common.UnpaginatedList+json";

  [JsonPropertyName("elements")]
  public List<TauFundRaisingItem> Elements { get; set; } = [];
}

internal sealed class TauFundRaisingItem
{
  [JsonPropertyName("media_type")]
  public string MediaType { get; set; } = "application/vnd.net.lautus.gls.common.FundRaisingAmount+json";

  [JsonPropertyName("amount")]
  public TauAmount Amount { get; set; } = new();

  [JsonPropertyName("instrument")]
  public TauRef Instrument { get; set; } = new();

  [JsonPropertyName("portfolio")]
  public TauRef Portfolio { get; set; } = new();
}

internal sealed class TauPayments
{
  [JsonPropertyName("media_type")]
  public string MediaType { get; set; } = "application/vnd.net.lautus.gls.instruction.withdrawal.Payments+json";

  [JsonPropertyName("percentage_items")]
  public TauPercentageItems PercentageItems { get; set; } = new();
}

internal sealed class TauPercentageItems
{
  [JsonPropertyName("media_type")]
  public string MediaType { get; set; } = "application/vnd.net.lautus.gls.common.UnpaginatedList+json";

  [JsonPropertyName("elements")]
  public List<TauPercentagePaymentItem> Elements { get; set; } = [];
}

internal sealed class TauPercentagePaymentItem
{
  [JsonPropertyName("media_type")]
  public string MediaType { get; set; } = "application/vnd.net.lautus.gls.instruction.withdrawal.PercentagePaymentItem+json";

  [JsonPropertyName("bank_account")]
  public TauRef BankAccount { get; set; } = new();

  [JsonPropertyName("percentage")]
  public TauAmount Percentage { get; set; } = new() { Number = "100.00", Unit = new TauUnit { Code = "Percent" } };

  [JsonPropertyName("requested_payment_date")]
  public string RequestedPaymentDate { get; set; } = string.Empty;

  [JsonPropertyName("description")]
  public string Description { get; set; } = "Withdrawal";
}

// ── Switch ───────────────────────────────────────────────

internal sealed class TauSwitchRequest
{
  [JsonPropertyName("media_type")]
  public string MediaType { get; set; } = "application/vnd.net.lautus.gls.instruction.switche.SwitchInstruction+json";

  [JsonPropertyName("instruction_owner")]
  public TauRef InstructionOwner { get; set; } = new();

  [JsonPropertyName("buys")]
  public TauInvestableChoice Buys { get; set; } = new();

  [JsonPropertyName("sells")]
  public TauSellItems Sells { get; set; } = new();
}

internal sealed class TauSellItems
{
  [JsonPropertyName("media_type")]
  public string MediaType { get; set; } = "application/vnd.net.lautus.gls.common.UnpaginatedList+json";

  [JsonPropertyName("elements")]
  public List<TauSellItem> Elements { get; set; } = [];
}

internal sealed class TauSellItem
{
  [JsonPropertyName("media_type")]
  public string MediaType { get; set; } = "application/vnd.net.lautus.gls.common.FundRaisingAmount+json";

  [JsonPropertyName("amount")]
  public TauAmount Amount { get; set; } = new();

  [JsonPropertyName("instrument")]
  public TauRef Instrument { get; set; } = new();

  [JsonPropertyName("portfolio")]
  public TauRef Portfolio { get; set; } = new();
}

// ── Recurring ────────────────────────────────────────────

internal sealed class TauRecurringRequest
{
  [JsonPropertyName("media_type")]
  public string MediaType { get; set; } = "application/vnd.net.lautus.gls.instruction.recurring.RecurringContribution+json";

  [JsonPropertyName("start_date")]
  public string StartDate { get; set; } = string.Empty;

  [JsonPropertyName("force_termination_of_open")]
  public string ForceTerminationOfOpen { get; set; } = "true";

  [JsonPropertyName("escalation_percentage")]
  public TauAmount EscalationPercentage { get; set; } = new() { Number = "0.00", Unit = new TauUnit { Code = "Percent" } };

  [JsonPropertyName("initial_contribution")]
  public TauAmount InitialContribution { get; set; } = new();

  [JsonPropertyName("frequency")]
  public TauRef Frequency { get; set; } = new();

  [JsonPropertyName("investable_choice")]
  public TauInvestableChoice InvestableChoice { get; set; } = new();

  [JsonPropertyName("bank_account")]
  public TauRef BankAccount { get; set; } = new();
}

internal sealed class TauTerminationRequest
{
  [JsonPropertyName("termination_date")]
  [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
  public string? TerminationDate { get; set; }
}

internal sealed class TauRecurringContributionList
{
  [JsonPropertyName("elements")]
  public List<TauRecurringContributionItem>? Elements { get; set; }
}

internal sealed class TauRecurringContributionItem
{
  [JsonPropertyName("id")]
  public string? Id { get; set; }

  [JsonPropertyName("start_date")]
  public string? StartDate { get; set; }

  [JsonPropertyName("end_date")]
  public string? EndDate { get; set; }

  [JsonPropertyName("last_processed_date")]
  public string? LastProcessedDate { get; set; }

  [JsonPropertyName("next_collection_date")]
  public string? NextCollectionDate { get; set; }

  [JsonPropertyName("next_collection_amount")]
  public TauDecimalAmount? NextCollectionAmount { get; set; }

  [JsonPropertyName("investable_choice")]
  public TauContribInvestableChoice? InvestableChoice { get; set; }

  [JsonPropertyName("bank_account")]
  public TauContribBankAccountRef? BankAccount { get; set; }

  [JsonPropertyName("links")]
  public List<TauLink>? Links { get; set; }
}

internal sealed class TauContribInvestableChoice
{
  [JsonPropertyName("investable_selections")]
  public TauContribInvestableSelections? InvestableSelections { get; set; }
}

internal sealed class TauContribInvestableSelections
{
  [JsonPropertyName("elements")]
  public List<TauContribInvestableSelection> Elements { get; set; } = [];
}

internal sealed class TauContribInvestableSelection
{
  [JsonPropertyName("investable")]
  public TauContribTextValue? Investable { get; set; }
}

internal sealed class TauContribTextValue
{
  [JsonPropertyName("text")]
  public string? Text { get; set; }
}

internal sealed class TauContribBankAccountRef
{
  [JsonPropertyName("links")]
  public List<TauLink> Links { get; set; } = [];
}

internal sealed class TauBankAccountDetailResponse
{
  [JsonPropertyName("account_number")]
  public string? AccountNumber { get; set; }

  [JsonPropertyName("bank")]
  public TauContribTextValue? Bank { get; set; }

  [JsonPropertyName("branch")]
  public TauContribTextValue? Branch { get; set; }
}

// ── Bank account ─────────────────────────────────────────

internal sealed class TauBankAccountRequest
{
  [JsonPropertyName("media_type")]
  public string MediaType { get; set; } = "application/vnd.net.lautus.gls.party.bankaccount.BankAccount+json";

  [JsonPropertyName("account_holder_name")]
  public string AccountHolderName { get; set; } = string.Empty;

  [JsonPropertyName("account_number")]
  public string AccountNumber { get; set; } = string.Empty;

  [JsonPropertyName("account_type")]
  public TauRef AccountType { get; set; } = new();

  [JsonPropertyName("bank")]
  public TauRef Bank { get; set; } = new();

  [JsonPropertyName("branch")]
  public TauRef Branch { get; set; } = new();

  [JsonPropertyName("description")]
  public string Description { get; set; } = string.Empty;

  [JsonPropertyName("owner")]
  public TauRef Owner { get; set; } = new();
}

internal sealed class TauBankAccountSubmitResponse
{
  [JsonPropertyName("subject")]
  public TauRef? Subject { get; set; }
}

internal sealed class TauContractOptionsResponse
{
  [JsonPropertyName("payment_method_bank_accounts")]
  public TauPaymentMethodBankAccounts? PaymentMethodBankAccounts { get; set; }
}

internal sealed class TauPaymentMethodBankAccounts
{
  [JsonPropertyName("elements")]
  public List<TauPaymentMethodEntry>? Elements { get; set; }
}

internal sealed class TauPaymentMethodEntry
{
  [JsonPropertyName("bank_accounts")]
  public TauBankAccountList? BankAccounts { get; set; }
}

internal sealed class TauBankAccountList
{
  [JsonPropertyName("elements")]
  public List<TauBankAccountEntry>? Elements { get; set; }
}

internal sealed class TauBankAccountEntry
{
  [JsonPropertyName("all_ids")]
  public List<string>? AllIds { get; set; }

  [JsonPropertyName("text")]
  public string? Text { get; set; }
}

// ── Portfolio ────────────────────────────────────────────

internal sealed class TauPortfolioAvailableResponse
{
  [JsonPropertyName("portfolio_values")]
  public TauPortfolioValuesList? PortfolioValues { get; set; }
}

internal sealed class TauPortfolioValuesList
{
  [JsonPropertyName("elements")]
  public List<TauPortfolioEntry>? Elements { get; set; }
}

internal sealed class TauPortfolioEntry
{
  [JsonPropertyName("portfolio_name")]
  public string? PortfolioName { get; set; }

  [JsonPropertyName("portfolio_ideal")]
  public TauPortfolioIdeal? PortfolioIdeal { get; set; }

  [JsonPropertyName("unit_values")]
  public TauUnitValuesList? UnitValues { get; set; }
}

internal sealed class TauPortfolioIdeal
{
  [JsonPropertyName("id")]
  public string? Id { get; set; }
}

internal sealed class TauUnitValuesList
{
  [JsonPropertyName("elements")]
  public List<TauUnitValueEntry>? Elements { get; set; }
}

internal sealed class TauUnitValueEntry
{
  [JsonPropertyName("instrument")]
  public TauInstrumentRef? Instrument { get; set; }

  [JsonPropertyName("percentage_of_portfolio")]
  public TauDecimalAmount? PercentageOfPortfolio { get; set; }
}

internal sealed class TauInstrumentRef
{
  [JsonPropertyName("code")]
  public string? Code { get; set; }

  [JsonPropertyName("id")]
  public string? Id { get; set; }
}

internal sealed class TauDecimalAmount
{
  [JsonPropertyName("number")]
  public decimal Number { get; set; }
}

// ── Contract ─────────────────────────────────────────────

internal sealed class TauContractModelResponse
{
  [JsonPropertyName("links")]
  public List<TauLink>? Links { get; set; }
}
