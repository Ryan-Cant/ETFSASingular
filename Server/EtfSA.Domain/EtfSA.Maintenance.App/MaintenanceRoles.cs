namespace EtfSA.Maintenance.App;

using System.ComponentModel;
using EtfSA.Core.Models.Infrastructure;

/// <summary>
/// Role definitions for Maintenance bounded context.
/// </summary>
public class MaintenanceRoles : IRoles
{
  /// <inheritdoc/>
  public string ResourceName => "Maintenance";

  /// <inheritdoc/>
  public string DisplayName => "Maintenance";

  /// <summary>
  /// Roles for Bank management.
  /// </summary>
  public enum Banks
  {
    [Description("View Banks.")]
    View,
    [Description("Edit Banks.")]
    Edit,
    [Description("Delete Banks.")]
    Delete,
  }

  /// <summary>
  /// Roles for Bank Account Type management.
  /// </summary>
  public enum BankAccountTypes
  {
    [Description("View Bank Account Types.")]
    View,
    [Description("Edit Bank Account Types.")]
    Edit,
    [Description("Delete Bank Account Types.")]
    Delete,
  }

  /// <summary>
  /// Roles for Bank Branch management.
  /// </summary>
  public enum BankBranches
  {
    [Description("View Bank Branches.")]
    View,
    [Description("Edit Bank Branches.")]
    Edit,
    [Description("Delete Bank Branches.")]
    Delete,
  }

  /// <summary>
  /// Roles for Instrument management.
  /// </summary>
  public enum Instruments
  {
    [Description("View Instruments.")]
    View,
    [Description("Edit Instruments.")]
    Edit,
    [Description("Delete Instruments.")]
    Delete,
  }

  /// <summary>
  /// Roles for Asset Class management.
  /// </summary>
  public enum AssetClasses
  {
    [Description("View Asset Classes.")]
    View,
    [Description("Edit Asset Classes.")]
    Edit,
    [Description("Delete Asset Classes.")]
    Delete,
  }

  /// <summary>
  /// Roles for Instrument Type management.
  /// </summary>
  public enum InstrumentTypes
  {
    [Description("View Instrument Types.")]
    View,
    [Description("Edit Instrument Types.")]
    Edit,
    [Description("Delete Instrument Types.")]
    Delete,
  }

  /// <summary>
  /// Roles for Instrument Provider management.
  /// </summary>
  public enum InstrumentProviders
  {
    [Description("View Instrument Providers.")]
    View,
    [Description("Edit Instrument Providers.")]
    Edit,
    [Description("Delete Instrument Providers.")]
    Delete,
  }

  /// <summary>
  /// Roles for Instrument Risk Rating management.
  /// </summary>
  public enum InstrumentRiskRatings
  {
    [Description("View Instrument Risk Ratings.")]
    View,
    [Description("Edit Instrument Risk Ratings.")]
    Edit,
    [Description("Delete Instrument Risk Ratings.")]
    Delete,
  }

  /// <summary>
  /// Roles for Instrument Portfolio Type management.
  /// </summary>
  public enum InstrumentPortfolioTypes
  {
    [Description("View Instrument Portfolio Types.")]
    View,
    [Description("Edit Instrument Portfolio Types.")]
    Edit,
    [Description("Delete Instrument Portfolio Types.")]
    Delete,
  }

  /// <summary>
  /// Roles for Model Portfolio Instrument management.
  /// </summary>
  public enum ModelPortfolioInstruments
  {
    [Description("View Model Portfolio Instruments.")]
    View,
    [Description("Edit Model Portfolio Instruments.")]
    Edit,
    [Description("Delete Model Portfolio Instruments.")]
    Delete,
  }

  /// <summary>
  /// Roles for Market Price management.
  /// </summary>
  public enum MarketPrices
  {
    [Description("View Market Prices.")]
    View,
    [Description("Edit Market Prices.")]
    Edit,
    [Description("Delete Market Prices.")]
    Delete,
  }

  /// <summary>
  /// Roles for Investor Type management.
  /// </summary>
  public enum InvestorTypes
  {
    [Description("View Investor Types.")]
    View,
    [Description("Edit Investor Types.")]
    Edit,
    [Description("Delete Investor Types.")]
    Delete,
  }

  /// <summary>
  /// Roles for Investor Status management.
  /// </summary>
  public enum InvestorStatuses
  {
    [Description("View Investor Statuses.")]
    View,
    [Description("Edit Investor Statuses.")]
    Edit,
    [Description("Delete Investor Statuses.")]
    Delete,
  }

  /// <summary>
  /// Roles for Investor Source management.
  /// </summary>
  public enum InvestorSources
  {
    [Description("View Investor Sources.")]
    View,
    [Description("Edit Investor Sources.")]
    Edit,
    [Description("Delete Investor Sources.")]
    Delete,
  }

  /// <summary>
  /// Roles for Investor FICA Status management.
  /// </summary>
  public enum InvestorFicaStatuses
  {
    [Description("View Investor FICA Statuses.")]
    View,
    [Description("Edit Investor FICA Statuses.")]
    Edit,
    [Description("Delete Investor FICA Statuses.")]
    Delete,
  }

  /// <summary>
  /// Roles for Investor History Status management.
  /// </summary>
  public enum InvestorHistoryStatuses
  {
    [Description("View Investor History Statuses.")]
    View,
    [Description("Edit Investor History Statuses.")]
    Edit,
    [Description("Delete Investor History Statuses.")]
    Delete,
  }

  /// <summary>
  /// Roles for Investable Type management.
  /// </summary>
  public enum InvestableTypes
  {
    [Description("View Investable Types.")]
    View,
    [Description("Edit Investable Types.")]
    Edit,
    [Description("Delete Investable Types.")]
    Delete,
  }

  /// <summary>
  /// Roles for Portfolio Type management.
  /// </summary>
  public enum PortfolioTypes
  {
    [Description("View Portfolio Types.")]
    View,
    [Description("Edit Portfolio Types.")]
    Edit,
    [Description("Delete Portfolio Types.")]
    Delete,
  }

  /// <summary>
  /// Roles for Trade Type management.
  /// </summary>
  public enum TradeTypes
  {
    [Description("View Trade Types.")]
    View,
    [Description("Edit Trade Types.")]
    Edit,
    [Description("Delete Trade Types.")]
    Delete,
  }

  /// <summary>
  /// Roles for Payment Method management.
  /// </summary>
  public enum PaymentMethods
  {
    [Description("View Payment Methods.")]
    View,
    [Description("Edit Payment Methods.")]
    Edit,
    [Description("Delete Payment Methods.")]
    Delete,
  }

  /// <summary>
  /// Roles for Source of Funds management.
  /// </summary>
  public enum SourceOfFunds
  {
    [Description("View Source of Funds.")]
    View,
    [Description("Edit Source of Funds.")]
    Edit,
    [Description("Delete Source of Funds.")]
    Delete,
  }

  /// <summary>
  /// Roles for Income Treatment management.
  /// </summary>
  public enum IncomeTreatments
  {
    [Description("View Income Treatments.")]
    View,
    [Description("Edit Income Treatments.")]
    Edit,
    [Description("Delete Income Treatments.")]
    Delete,
  }

  /// <summary>
  /// Roles for Country management.
  /// </summary>
  public enum Countries
  {
    [Description("View Countries.")]
    View,
    [Description("Edit Countries.")]
    Edit,
    [Description("Delete Countries.")]
    Delete,
  }

  /// <summary>
  /// Roles for Province management.
  /// </summary>
  public enum Provinces
  {
    [Description("View Provinces.")]
    View,
    [Description("Edit Provinces.")]
    Edit,
    [Description("Delete Provinces.")]
    Delete,
  }

  /// <summary>
  /// Roles for Region management.
  /// </summary>
  public enum Regions
  {
    [Description("View Regions.")]
    View,
    [Description("Edit Regions.")]
    Edit,
    [Description("Delete Regions.")]
    Delete,
  }

  /// <summary>
  /// Roles for Language management.
  /// </summary>
  public enum Languages
  {
    [Description("View Languages.")]
    View,
    [Description("Edit Languages.")]
    Edit,
    [Description("Delete Languages.")]
    Delete,
  }

  /// <summary>
  /// Roles for Strategy management.
  /// </summary>
  public enum Strategies
  {
    [Description("View Strategies.")]
    View,
    [Description("Edit Strategies.")]
    Edit,
    [Description("Delete Strategies.")]
    Delete,
  }

  /// <summary>
  /// Roles for Communication Type management.
  /// </summary>
  public enum CommunicationTypes
  {
    [Description("View Communication Types.")]
    View,
    [Description("Edit Communication Types.")]
    Edit,
    [Description("Delete Communication Types.")]
    Delete,
  }

  /// <summary>
  /// Roles for Communication Preference Type management.
  /// </summary>
  public enum CommunicationPreferenceTypes
  {
    [Description("View Communication Preference Types.")]
    View,
    [Description("Edit Communication Preference Types.")]
    Edit,
    [Description("Delete Communication Preference Types.")]
    Delete,
  }

  /// <summary>
  /// Roles for Allowed Communication Preference Type management.
  /// </summary>
  public enum AllowedCommunicationPreferenceTypes
  {
    [Description("View Allowed Communication Preference Types.")]
    View,
    [Description("Edit Allowed Communication Preference Types.")]
    Edit,
    [Description("Delete Allowed Communication Preference Types.")]
    Delete,
  }

  /// <summary>
  /// Roles for Document Type management.
  /// </summary>
  public enum DocumentTypes
  {
    [Description("View Document Types.")]
    View,
    [Description("Edit Document Types.")]
    Edit,
    [Description("Delete Document Types.")]
    Delete,
  }

  /// <summary>
  /// Roles for Document Rejection Reason management.
  /// </summary>
  public enum DocumentRejectionReasons
  {
    [Description("View Document Rejection Reasons.")]
    View,
    [Description("Edit Document Rejection Reasons.")]
    Edit,
    [Description("Delete Document Rejection Reasons.")]
    Delete,
  }

  /// <summary>
  /// Roles for Document management.
  /// </summary>
  public enum Documents
  {
    [Description("View Documents.")]
    View,
    [Description("Edit Documents.")]
    Edit,
    [Description("Delete Documents.")]
    Delete,
  }

  /// <summary>
  /// Roles for Document Lock management.
  /// </summary>
  public enum DocumentLocks
  {
    [Description("View Document Locks.")]
    View,
    [Description("Edit Document Locks.")]
    Edit,
    [Description("Delete Document Locks.")]
    Delete,
  }

  /// <summary>
  /// Roles for Maintenance Doc Type management.
  /// </summary>
  public enum MaintenanceDocTypes
  {
    [Description("View Maintenance Doc Types.")]
    View,
    [Description("Edit Maintenance Doc Types.")]
    Edit,
    [Description("Delete Maintenance Doc Types.")]
    Delete,
  }

  /// <summary>
  /// Roles for Maintenance Document management.
  /// </summary>
  public enum MaintenanceDocuments
  {
    [Description("View Maintenance Documents.")]
    View,
    [Description("Edit Maintenance Documents.")]
    Edit,
    [Description("Delete Maintenance Documents.")]
    Delete,
  }

  /// <summary>
  /// Roles for FAQ management.
  /// </summary>
  public enum FAQs
  {
    [Description("View FAQs.")]
    View,
    [Description("Edit FAQs.")]
    Edit,
    [Description("Delete FAQs.")]
    Delete,
  }

  /// <summary>
  /// Roles for Call Type management.
  /// </summary>
  public enum CallTypes
  {
    [Description("View Call Types.")]
    View,
    [Description("Edit Call Types.")]
    Edit,
    [Description("Delete Call Types.")]
    Delete,
  }

  /// <summary>
  /// Roles for Debit Order Frequency management.
  /// </summary>
  public enum DebitOrderFrequencies
  {
    [Description("View Debit Order Frequencies.")]
    View,
    [Description("Edit Debit Order Frequencies.")]
    Edit,
    [Description("Delete Debit Order Frequencies.")]
    Delete,
  }
}
