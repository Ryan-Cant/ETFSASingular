namespace EtfSA.Trades.Models;

using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Core.Models.Models;
using EtfSA.Investors.Models.Models;
using EtfSA.Maintenance.Models.Models;
using EtfSA.Trades.Models.Models;

/// <summary>
/// Database context for Trades bounded context.
/// </summary>
public class TradesDbContext : BaseDbContext
{
  /// <summary>
  /// Initializes a new instance of the <see cref="TradesDbContext"/> class.
  /// </summary>
  /// <param name="options">The database context options.</param>
  /// <param name="currentUserService">The current user service.</param>
  public TradesDbContext(
    DbContextOptions<TradesDbContext> options,
    ICurrentUserService? currentUserService = null) : base(options, currentUserService)
  {
  }

  /// <summary>
  /// Gets or sets the TradeBatches DbSet.
  /// </summary>
  public DbSet<TradeBatch> TradeBatches { get; set; } = null!;

  /// <summary>
  /// Gets or sets the TradeRequests DbSet.
  /// </summary>
  public DbSet<TradeRequest> TradeRequests { get; set; } = null!;

  /// <summary>
  /// Gets or sets the RecurringTradeRequests DbSet.
  /// </summary>
  public DbSet<RecurringTradeRequest> RecurringTradeRequests { get; set; } = null!;

  /// <summary>
  /// Gets or sets the RecurringTradeRequestDetails DbSet.
  /// </summary>
  public DbSet<RecurringTradeRequestDetail> RecurringTradeRequestDetails { get; set; } = null!;

  /// <summary>
  /// Gets or sets the Carts DbSet.
  /// </summary>
  public DbSet<Cart> Carts { get; set; } = null!;

  /// <summary>
  /// Gets or sets the CartDetails DbSet.
  /// </summary>
  public DbSet<CartDetail> CartDetails { get; set; } = null!;

  /// <inheritdoc/>
  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    // Configure table names
    modelBuilder.Entity<TradeBatch>().ToTable("TradeBatches");
    modelBuilder.Entity<TradeRequest>().ToTable("TradeRequests");
    modelBuilder.Entity<RecurringTradeRequest>().ToTable("RecurringTradeRequests");
    modelBuilder.Entity<RecurringTradeRequestDetail>().ToTable("RecurringTradeRequestDetails");
    modelBuilder.Entity<Cart>().ToTable("Carts");
    modelBuilder.Entity<CartDetail>().ToTable("CartDetails");

    // Configure TradeBatch relationships
    modelBuilder.Entity<TradeBatch>()
      .HasMany(b => b.TradeRequests)
      .WithOne(r => r.TradeBatch)
      .HasForeignKey(r => r.TradeBatchId)
      .OnDelete(DeleteBehavior.Cascade);

    // Configure RecurringTradeRequest relationships
    modelBuilder.Entity<RecurringTradeRequest>()
      .HasMany(r => r.RecurringTradeRequestDetails)
      .WithOne(d => d.RecurringTradeRequest)
      .HasForeignKey(d => d.RecurringTradeRequestId)
      .OnDelete(DeleteBehavior.Cascade);

    // Configure Cart relationships
    modelBuilder.Entity<Cart>()
      .HasMany(c => c.CartDetails)
      .WithOne(d => d.Cart)
      .HasForeignKey(d => d.CartId)
      .OnDelete(DeleteBehavior.Cascade);

    // Ignore cross-context navigation properties to prevent FK constraints to other bounded contexts
    modelBuilder.Entity<Cart>().Ignore(e => e.Portfolio);
    modelBuilder.Entity<Cart>().Ignore(e => e.SourceOfFunds);
    modelBuilder.Entity<CartDetail>().Ignore(e => e.Instrument);
    modelBuilder.Entity<TradeBatch>().Ignore(e => e.Portfolio);
    modelBuilder.Entity<TradeBatch>().Ignore(e => e.TradeType);
    modelBuilder.Entity<TradeBatch>().Ignore(e => e.PaymentMethod);
    modelBuilder.Entity<TradeRequest>().Ignore(e => e.Instrument);
    modelBuilder.Entity<TradeRequest>().Ignore(e => e.SourceOfFunds);
    modelBuilder.Entity<RecurringTradeRequest>().Ignore(e => e.Portfolio);
    modelBuilder.Entity<RecurringTradeRequest>().Ignore(e => e.DebitOrderFrequency);
    modelBuilder.Entity<RecurringTradeRequestDetail>().Ignore(e => e.Instrument);

    // Exclude cross-context entities from migrations (owned by Investors context)
    modelBuilder.Entity<Investor>().ToTable("Investors", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<Portfolio>().ToTable("Portfolios", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<InvestorBankDetail>().ToTable("InvestorBankDetails", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<InvestorBankDetailDocument>().ToTable("InvestorBankDetailDocuments", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<InvestorDocument>().ToTable("InvestorDocuments", t => t.ExcludeFromMigrations());

    // Exclude cross-context entities from migrations (owned by Security context)
    modelBuilder.Entity<User>().ToTable("Users", t => t.ExcludeFromMigrations());

    // Exclude cross-context entities from migrations (owned by Maintenance context)
    modelBuilder.Entity<InvestorSource>().ToTable("InvestorSources", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<InvestorStatus>().ToTable("InvestorStatuses", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<InvestorType>().ToTable("InvestorTypes", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<AssetClass>().ToTable("AssetClasses", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<Bank>().ToTable("Banks", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<BankAccountType>().ToTable("BankAccountTypes", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<Country>().ToTable("Countries", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<DebitOrderFrequency>().ToTable("DebitOrderFrequencies", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<DocumentType>().ToTable("DocumentTypes", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<Instrument>().ToTable("Instruments", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<InstrumentPortfolioType>().ToTable("InstrumentPortfolioTypes", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<InvestableType>().ToTable("InvestableTypes", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<PaymentMethod>().ToTable("PaymentMethods", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<PortfolioType>().ToTable("PortfolioTypes", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<Province>().ToTable("Provinces", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<SourceOfFunds>().ToTable("SourceOfFunds", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<TradeType>().ToTable("TradeTypes", t => t.ExcludeFromMigrations());
  }
}
