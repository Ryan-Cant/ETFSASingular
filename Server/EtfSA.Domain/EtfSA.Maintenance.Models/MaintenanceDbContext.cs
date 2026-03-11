namespace EtfSA.Maintenance.Models;

using EtfSA.Core.Models.Infrastructure;
using EtfSA.Maintenance.Models.Models;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Database context for Maintenance bounded context.
/// </summary>
public class MaintenanceDbContext : BaseDbContext
{
  /// <summary>
  /// Initializes a new instance of the <see cref="MaintenanceDbContext"/> class.
  /// </summary>
  /// <param name="options">The database context options.</param>
  /// <param name="currentUserService">The current user service.</param>
  public MaintenanceDbContext(
    DbContextOptions<MaintenanceDbContext> options,
    ICurrentUserService? currentUserService = null) : base(options, currentUserService)
  {
  }

  /// <summary>
  /// Gets or sets the Banks DbSet.
  /// </summary>
  public DbSet<Bank> Banks { get; set; } = null!;

  /// <summary>
  /// Gets or sets the BankAccountTypes DbSet.
  /// </summary>
  public DbSet<BankAccountType> BankAccountTypes { get; set; } = null!;

  /// <summary>
  /// Gets or sets the AssetClasses DbSet.
  /// </summary>
  public DbSet<AssetClass> AssetClasses { get; set; } = null!;

  /// <summary>
  /// Gets or sets the Instruments DbSet.
  /// </summary>
  public DbSet<Instrument> Instruments { get; set; } = null!;

  /// <summary>
  /// Gets or sets the InvestorTypes DbSet.
  /// </summary>
  public DbSet<InvestorType> InvestorTypes { get; set; } = null!;

  /// <summary>
  /// Gets or sets the InvestorStatuses DbSet.
  /// </summary>
  public DbSet<InvestorStatus> InvestorStatuses { get; set; } = null!;

  /// <summary>
  /// Gets or sets the InvestorSources DbSet.
  /// </summary>
  public DbSet<InvestorSource> InvestorSources { get; set; } = null!;

  /// <summary>
  /// Gets or sets the PortfolioTypes DbSet.
  /// </summary>
  public DbSet<PortfolioType> PortfolioTypes { get; set; } = null!;

  /// <summary>
  /// Gets or sets the InstrumentPortfolioTypes DbSet.
  /// </summary>
  public DbSet<InstrumentPortfolioType> InstrumentPortfolioTypes { get; set; } = null!;

  /// <summary>
  /// Gets or sets the DocumentTypes DbSet.
  /// </summary>
  public DbSet<DocumentType> DocumentTypes { get; set; } = null!;

  /// <summary>
  /// Gets or sets the Countries DbSet.
  /// </summary>
  public DbSet<Country> Countries { get; set; } = null!;

  /// <summary>
  /// Gets or sets the Provinces DbSet.
  /// </summary>
  public DbSet<Province> Provinces { get; set; } = null!;

  /// <summary>
  /// Gets or sets the TradeTypes DbSet.
  /// </summary>
  public DbSet<TradeType> TradeTypes { get; set; } = null!;

  /// <summary>
  /// Gets or sets the PaymentMethods DbSet.
  /// </summary>
  public DbSet<PaymentMethod> PaymentMethods { get; set; } = null!;

  /// <summary>
  /// Gets or sets the SourceOfFunds DbSet.
  /// </summary>
  public DbSet<SourceOfFunds> SourceOfFunds { get; set; } = null!;

  /// <summary>
  /// Gets or sets the CommunicationTypes DbSet.
  /// </summary>
  public DbSet<CommunicationType> CommunicationTypes { get; set; } = null!;

  /// <summary>
  /// Gets or sets the CommunicationPreferenceTypes DbSet.
  /// </summary>
  public DbSet<CommunicationPreferenceType> CommunicationPreferenceTypes { get; set; } = null!;

  /// <summary>
  /// Gets or sets the DocumentRejectionReasons DbSet.
  /// </summary>
  public DbSet<DocumentRejectionReason> DocumentRejectionReasons { get; set; } = null!;

  /// <summary>
  /// Gets or sets the FAQs DbSet.
  /// </summary>
  public DbSet<FAQ> FAQs { get; set; } = null!;

  /// <summary>
  /// Gets or sets the IncomeTreatments DbSet.
  /// </summary>
  public DbSet<IncomeTreatment> IncomeTreatments { get; set; } = null!;

  /// <summary>
  /// Gets or sets the InstrumentProviders DbSet.
  /// </summary>
  public DbSet<InstrumentProvider> InstrumentProviders { get; set; } = null!;

  /// <summary>
  /// Gets or sets the InstrumentRiskRatings DbSet.
  /// </summary>
  public DbSet<InstrumentRiskRating> InstrumentRiskRatings { get; set; } = null!;

  /// <summary>
  /// Gets or sets the InstrumentTypes DbSet.
  /// </summary>
  public DbSet<InstrumentType> InstrumentTypes { get; set; } = null!;

  /// <summary>
  /// Gets or sets the InvestableTypes DbSet.
  /// </summary>
  public DbSet<InvestableType> InvestableTypes { get; set; } = null!;

  /// <summary>
  /// Gets or sets the Languages DbSet.
  /// </summary>
  public DbSet<Language> Languages { get; set; } = null!;

  /// <summary>
  /// Gets or sets the Regions DbSet.
  /// </summary>
  public DbSet<Region> Regions { get; set; } = null!;

  /// <summary>
  /// Gets or sets the Strategies DbSet.
  /// </summary>
  public DbSet<Strategy> Strategies { get; set; } = null!;

  /// <summary>
  /// Gets or sets the MaintenanceDocTypes DbSet.
  /// </summary>
  public DbSet<MaintenanceDocType> MaintenanceDocTypes { get; set; } = null!;

  /// <summary>
  /// Gets or sets the MaintenanceDocuments DbSet.
  /// </summary>
  public DbSet<MaintenanceDocument> MaintenanceDocuments { get; set; } = null!;

  /// <summary>
  /// Gets or sets the ModelPortfolioInstruments DbSet.
  /// </summary>
  public DbSet<ModelPortfolioInstrument> ModelPortfolioInstruments { get; set; } = null!;

  /// <summary>
  /// Gets or sets the InvestorFicaStatuses DbSet.
  /// </summary>
  public DbSet<InvestorFicaStatus> InvestorFicaStatuses { get; set; } = null!;

  /// <summary>
  /// Gets or sets the InvestorHistoryStatuses DbSet.
  /// </summary>
  public DbSet<InvestorHistoryStatus> InvestorHistoryStatuses { get; set; } = null!;

  /// <summary>
  /// Gets or sets the BankBranches DbSet.
  /// </summary>
  public DbSet<BankBranch> BankBranches { get; set; } = null!;

  /// <summary>
  /// Gets or sets the CallTypes DbSet.
  /// </summary>
  public DbSet<CallType> CallTypes { get; set; } = null!;

  /// <summary>
  /// Gets or sets the DebitOrderFrequencies DbSet.
  /// </summary>
  public DbSet<DebitOrderFrequency> DebitOrderFrequencies { get; set; } = null!;

  /// <summary>
  /// Gets or sets the AllowedCommunicationPreferenceTypes DbSet.
  /// </summary>
  public DbSet<AllowedCommunicationPreferenceType> AllowedCommunicationPreferenceTypes { get; set; } = null!;

  /// <summary>
  /// Gets or sets the Documents DbSet.
  /// </summary>
  public DbSet<Document> Documents { get; set; } = null!;

  /// <summary>
  /// Gets or sets the DocumentLocks DbSet.
  /// </summary>
  public DbSet<DocumentLock> DocumentLocks { get; set; } = null!;

  /// <summary>
  /// Gets or sets the MarketPrices DbSet.
  /// </summary>
  public DbSet<MarketPrice> MarketPrices { get; set; } = null!;

  /// <inheritdoc/>
  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    // Configure table names
    modelBuilder.Entity<Bank>().ToTable("Banks");
    modelBuilder.Entity<BankAccountType>().ToTable("BankAccountTypes");
    modelBuilder.Entity<AssetClass>().ToTable("AssetClasses");
    modelBuilder.Entity<Instrument>().ToTable("Instruments");
    modelBuilder.Entity<InvestorType>().ToTable("InvestorTypes");
    modelBuilder.Entity<InvestorStatus>().ToTable("InvestorStatuses");
    modelBuilder.Entity<InvestorSource>().ToTable("InvestorSources");
    modelBuilder.Entity<PortfolioType>().ToTable("PortfolioTypes");
    modelBuilder.Entity<InstrumentPortfolioType>().ToTable("InstrumentPortfolioTypes");
    modelBuilder.Entity<DocumentType>().ToTable("DocumentTypes");
    modelBuilder.Entity<Country>().ToTable("Countries");
    modelBuilder.Entity<Province>().ToTable("Provinces");
    modelBuilder.Entity<TradeType>().ToTable("TradeTypes");
    modelBuilder.Entity<PaymentMethod>().ToTable("PaymentMethods");
    modelBuilder.Entity<SourceOfFunds>().ToTable("SourceOfFunds");

    // Configure relationships
    modelBuilder.Entity<Instrument>()
      .HasOne(i => i.AssetClass)
      .WithMany(a => a.Instruments)
      .HasForeignKey(i => i.AssetClassId)
      .OnDelete(DeleteBehavior.SetNull);

    modelBuilder.Entity<Province>()
      .HasOne(p => p.Country)
      .WithMany(c => c.Provinces)
      .HasForeignKey(p => p.CountryId)
      .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<InstrumentPortfolioType>()
      .HasOne(ipt => ipt.Instrument)
      .WithMany()
      .HasForeignKey(ipt => ipt.InstrumentId)
      .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<InstrumentPortfolioType>()
      .HasOne(ipt => ipt.PortfolioType)
      .WithMany(pt => pt.InstrumentPortfolioTypes)
      .HasForeignKey(ipt => ipt.PortfolioTypeId)
      .OnDelete(DeleteBehavior.Cascade);

    // Configure new entity table names
    modelBuilder.Entity<CommunicationType>().ToTable("CommunicationTypes");
    modelBuilder.Entity<CommunicationPreferenceType>().ToTable("CommunicationPreferenceTypes");
    modelBuilder.Entity<DocumentRejectionReason>().ToTable("DocumentRejectionReasons");
    modelBuilder.Entity<FAQ>().ToTable("FAQs");
    modelBuilder.Entity<IncomeTreatment>().ToTable("IncomeTreatments");
    modelBuilder.Entity<InstrumentProvider>().ToTable("InstrumentProviders");
    modelBuilder.Entity<InstrumentRiskRating>().ToTable("InstrumentRiskRatings");
    modelBuilder.Entity<InstrumentType>().ToTable("InstrumentTypes");
    modelBuilder.Entity<InvestableType>().ToTable("InvestableTypes");
    modelBuilder.Entity<Language>().ToTable("Languages");
    modelBuilder.Entity<Region>().ToTable("Regions");
    modelBuilder.Entity<Strategy>().ToTable("Strategies");
    modelBuilder.Entity<MaintenanceDocType>().ToTable("MaintenanceDocTypes");
    modelBuilder.Entity<MaintenanceDocument>().ToTable("MaintenanceDocuments");
    modelBuilder.Entity<ModelPortfolioInstrument>().ToTable("ModelPortfolioInstruments");
    modelBuilder.Entity<InvestorFicaStatus>().ToTable("InvestorFicaStatuses");
    modelBuilder.Entity<InvestorHistoryStatus>().ToTable("InvestorHistoryStatuses");

    // Configure new relationships
    modelBuilder.Entity<MaintenanceDocument>()
      .HasOne(md => md.MaintenanceDocType)
      .WithMany(mdt => mdt.MaintenanceDocuments)
      .HasForeignKey(md => md.MaintenanceDocTypeId)
      .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<ModelPortfolioInstrument>()
      .HasOne(mpi => mpi.Instrument)
      .WithMany()
      .HasForeignKey(mpi => mpi.InstrumentId)
      .OnDelete(DeleteBehavior.SetNull);

    // Configure new entity table names
    modelBuilder.Entity<BankBranch>().ToTable("BankBranches");
    modelBuilder.Entity<CallType>().ToTable("CallTypes");
    modelBuilder.Entity<DebitOrderFrequency>().ToTable("DebitOrderFrequencies");
    modelBuilder.Entity<AllowedCommunicationPreferenceType>().ToTable("AllowedCommunicationPreferenceTypes");
    modelBuilder.Entity<Document>().ToTable("Documents");
    modelBuilder.Entity<DocumentLock>().ToTable("DocumentLocks");
    modelBuilder.Entity<MarketPrice>().ToTable("MarketPrices");

    // Configure new relationships
    modelBuilder.Entity<BankBranch>()
      .HasOne(bb => bb.Bank)
      .WithMany()
      .HasForeignKey(bb => bb.BankId)
      .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<AllowedCommunicationPreferenceType>()
      .HasOne(a => a.CommunicationType)
      .WithMany()
      .HasForeignKey(a => a.CommunicationTypeId)
      .OnDelete(DeleteBehavior.SetNull);

    modelBuilder.Entity<AllowedCommunicationPreferenceType>()
      .HasOne(a => a.CommunicationPreferenceType)
      .WithMany()
      .HasForeignKey(a => a.CommunicationPreferenceTypeId)
      .OnDelete(DeleteBehavior.SetNull);

    modelBuilder.Entity<MarketPrice>()
      .HasOne(mp => mp.Instrument)
      .WithMany()
      .HasForeignKey(mp => mp.InstrumentId)
      .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<Instrument>()
      .HasOne(i => i.InvestableType)
      .WithMany()
      .HasForeignKey(i => i.InvestableTypeId)
      .OnDelete(DeleteBehavior.SetNull);
  }
}
