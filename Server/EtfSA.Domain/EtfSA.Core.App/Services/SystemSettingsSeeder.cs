namespace EtfSA.Core.App.Services;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EtfSA.Core.Models;
using EtfSA.Core.Models.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

/// <summary>
/// Seeds default system setting categories and values from VB legacy defaults.
/// Called at startup to ensure settings exist for admin editing.
/// </summary>
public static class SystemSettingsSeeder
{
  /// <summary>
  /// Seeds default system settings if they don't already exist.
  /// </summary>
  public static async Task SeedAsync(CoreDbContext context, ILogger? logger = null)
  {
    var defaults = GetDefaults();

    foreach (var (key, description, values) in defaults)
    {
      bool exists = await context.SystemSettings
        .AnyAsync(setting => setting.SettingKey == key)
        .ConfigureAwait(false);

      if (exists)
      {
        continue;
      }

      var setting = new SystemSetting
      {
        SettingKey = key,
        Description = description,
        SystemSettingValues = values.Select(settingValue => new SystemSettingValue
        {
          Key = settingValue.Key,
          Value = settingValue.Value,
        }).ToList(),
      };

      context.SystemSettings.Add(setting);
      logger?.LogInformation("Seeded system setting category: {Key}", key);
    }

    await context.SaveChangesAsync().ConfigureAwait(false);
  }

  private static List<(string Key, string Description, Dictionary<string, string?> Values)> GetDefaults()
  {
    return
    [
      ("General", "General application settings", new Dictionary<string, string?>
      {
        ["InvestorDocumentsLocalLocation"] = null,
        ["AttachStatementsToStatementProgram"] = "true",
      }),

      ("ThirdPartyBanking", "Third-party banking alert settings", new Dictionary<string, string?>
      {
        ["AlertEmailAddresses"] = null,
      }),

      ("TradeCosts", "Trade cost parameters", new Dictionary<string, string?>
      {
        ["StrateCostPercentage"] = "0",
        ["StrateCostMin"] = "0",
        ["StrateCostMax"] = "0",
        ["InvestorProtectionLevy"] = "0",
        ["Vat"] = "15",
        ["STT"] = "0",
        ["CSDPCost"] = "0",
        ["Brokerage"] = "0",
        ["MoneyMarketRate"] = "0",
        ["MinLumpSumAmount"] = "500",
        ["AnnualContributionLimit"] = "36000",
        ["FinancialAdviseFeePercentage"] = "0",
        ["MaximumTradeValue"] = "0",
      }),

      ("Correspondence.Email", "Outgoing email settings", new Dictionary<string, string?>
      {
        ["OutgoingMailServer"] = null,
        ["OutgoingMailAddress"] = null,
        ["OutgoingMailUsername"] = null,
        ["OutgoingMailPassword"] = null,
        ["EnableSSL"] = "true",
      }),

      ("Correspondence.SMS", "SMS gateway settings", new Dictionary<string, string?>
      {
        ["SenderID"] = null,
        ["UserName"] = null,
        ["Password"] = null,
        ["SMSGateway"] = "CellFind",
        ["SMSClientReference"] = null,
        ["SMSFrom"] = null,
        ["SMSCallbackURL"] = null,
        ["SMSReportMask"] = "0",
      }),

      ("Correspondence.SystemChecks", "System check notification settings", new Dictionary<string, string?>
      {
        ["EmailAddress"] = null,
      }),

      ("CodeFunc", "Investor-facing web/mobile API settings", new Dictionary<string, string?>
      {
        ["WebsiteBaseURL"] = null,
        ["RegistrationVerificationURL"] = null,
        ["ForgotPasswordURL"] = null,
        ["RegistrationVerificationOTP"] = null,
        ["BypassFicaSubmit"] = "true",
        ["ProcessBalanceCheck"] = "true",
      }),

      ("Tau", "TAU database and integration settings", new Dictionary<string, string?>
      {
        ["TauDatabaseConnectionString"] = null,
        ["SellFeeFundingStrategy"] = null,
        ["SellFeeNominatedInstrument"] = null,
      }),
    ];
  }
}
