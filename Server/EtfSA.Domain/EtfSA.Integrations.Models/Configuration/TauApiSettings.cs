namespace EtfSA.Integrations.Models.Configuration;

/// <summary>
/// Configuration settings for the TAU Global API.
/// Binds to the "TauApi" section in appsettings.json.
/// </summary>
public class TauApiSettings
{
  /// <summary>Gets or sets the TAU API base URL.</summary>
  public string BaseUrl { get; set; } = string.Empty;

  /// <summary>Gets or sets the TAU API username for basic authentication.</summary>
  public string Username { get; set; } = string.Empty;

  /// <summary>Gets or sets the TAU API password for basic authentication.</summary>
  public string Password { get; set; } = string.Empty;

  /// <summary>Gets or sets the IFA name used in TAU API calls.</summary>
  public string IFAName { get; set; } = string.Empty;

  /// <summary>Gets or sets the agency name configured in TAU.</summary>
  public string AgencyName { get; set; } = string.Empty;

  /// <summary>Gets or sets the brand name configured in TAU.</summary>
  public string BrandName { get; set; } = string.Empty;

  /// <summary>Gets or sets the fee split name configured in TAU.</summary>
  public string FeeSplitName { get; set; } = string.Empty;

  /// <summary>Gets or sets the fee structure name configured in TAU.</summary>
  public string FeeStructureName { get; set; } = string.Empty;

  /// <summary>Gets or sets the product name for normal (discretionary) investment plans in TAU.</summary>
  public string NormalInvestmentPlanName { get; set; } = string.Empty;

  /// <summary>Gets or sets the product name for tax-free savings plans in TAU.</summary>
  public string TaxFreeSavingsPlanName { get; set; } = string.Empty;

  /// <summary>Gets or sets the product name for retirement annuity plans in TAU.</summary>
  public string RetirementAnnuityPlanName { get; set; } = string.Empty;

  /// <summary>Gets or sets a value indicating whether person records are auto-approved in TAU.</summary>
  public bool AutoApprovePerson { get; set; }

  /// <summary>Gets or sets a value indicating whether contracts are auto-approved in TAU.</summary>
  public bool AutoApproveContract { get; set; }

  /// <summary>Gets or sets the maximum number of instruments allowed per contract.</summary>
  public int InstrumentLimit { get; set; }

  /// <summary>Gets or sets a value indicating whether investor documents should be password-protected.</summary>
  public bool PasswordProtectInvestorDocuments { get; set; }

  /// <summary>Gets or sets the TAU OID for the "Instruments" portfolio, used as the portfolio reference in withdrawal and switch fund-raising items.</summary>
  public string InstrumentsPortfolioOid { get; set; } = string.Empty;

  /// <summary>Gets or sets a value indicating whether TAU API calls should be logged to GlobalApiLog.</summary>
  public bool EnableLogging { get; set; }
}
