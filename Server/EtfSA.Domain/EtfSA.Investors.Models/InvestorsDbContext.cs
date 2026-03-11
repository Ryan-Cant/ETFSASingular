namespace EtfSA.Investors.Models;

using System.Linq;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Core.Models.Models;
using EtfSA.Investors.Models.Models;
using EtfSA.Maintenance.Models.Models;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Database context for Investors bounded context.
/// </summary>
public class InvestorsDbContext : BaseDbContext
{
  /// <summary>
  /// Initializes a new instance of the <see cref="InvestorsDbContext"/> class.
  /// </summary>
  /// <param name="options">The database context options.</param>
  /// <param name="currentUserService">The current user service.</param>
  public InvestorsDbContext(
    DbContextOptions<InvestorsDbContext> options,
    ICurrentUserService? currentUserService = null) : base(options, currentUserService)
  {
  }

  /// <summary>
  /// Gets or sets the Investors DbSet.
  /// </summary>
  public DbSet<Investor> Investors { get; set; } = null!;

  /// <summary>
  /// Gets or sets the Portfolios DbSet.
  /// </summary>
  public DbSet<Portfolio> Portfolios { get; set; } = null!;

  /// <summary>
  /// Gets or sets the InvestorBankDetails DbSet.
  /// </summary>
  public DbSet<InvestorBankDetail> InvestorBankDetails { get; set; } = null!;

  /// <summary>
  /// Gets or sets the InvestorBankDetailDocuments DbSet.
  /// </summary>
  public DbSet<InvestorBankDetailDocument> InvestorBankDetailDocuments { get; set; } = null!;

  /// <summary>
  /// Gets or sets the InvestorDocuments DbSet.
  /// </summary>
  public DbSet<InvestorDocument> InvestorDocuments { get; set; } = null!;

  /// <summary>
  /// Gets or sets the InvestorForeignTaxes DbSet.
  /// </summary>
  public DbSet<InvestorForeignTax> InvestorForeignTaxes { get; set; } = null!;

  /// <summary>
  /// Gets or sets the InvestorHistories DbSet.
  /// </summary>
  public DbSet<InvestorHistory> InvestorHistories { get; set; } = null!;

  /// <summary>
  /// Gets or sets the InvestorLinks DbSet.
  /// </summary>
  public DbSet<InvestorLink> InvestorLinks { get; set; } = null!;

  /// <summary>
  /// Gets or sets the InvestorStatusHistories DbSet.
  /// </summary>
  public DbSet<InvestorStatusHistory> InvestorStatusHistories { get; set; } = null!;

  /// <summary>
  /// Gets or sets the InvestorChangeLogs DbSet.
  /// </summary>
  public DbSet<InvestorChangeLog> InvestorChangeLogs { get; set; } = null!;

  /// <summary>
  /// Gets or sets the InvestorOriginalLogs DbSet.
  /// </summary>
  public DbSet<InvestorOriginalLog> InvestorOriginalLogs { get; set; } = null!;

  /// <summary>
  /// Gets or sets the PoliticalSensitivities DbSet.
  /// </summary>
  public DbSet<PoliticalSensitivity> PoliticalSensitivities { get; set; } = null!;

  /// <summary>
  /// Gets or sets the UserComments DbSet.
  /// </summary>
  public DbSet<UserComment> UserComments { get; set; } = null!;

  /// <inheritdoc/>
  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    // Configure table names
    modelBuilder.Entity<Investor>().ToTable("Investors");
    modelBuilder.Entity<Portfolio>().ToTable("Portfolios");
    modelBuilder.Entity<InvestorBankDetail>().ToTable("InvestorBankDetails");
    modelBuilder.Entity<InvestorBankDetailDocument>().ToTable("InvestorBankDetailDocuments");
    modelBuilder.Entity<InvestorDocument>().ToTable("InvestorDocuments");
    modelBuilder.Entity<InvestorForeignTax>().ToTable("InvestorForeignTaxes");
    modelBuilder.Entity<InvestorHistory>().ToTable("InvestorHistories");
    modelBuilder.Entity<InvestorLink>().ToTable("InvestorLinks");
    modelBuilder.Entity<InvestorStatusHistory>().ToTable("InvestorStatusHistories");
    modelBuilder.Entity<InvestorChangeLog>().ToTable("InvestorChangeLogs");
    modelBuilder.Entity<InvestorOriginalLog>().ToTable("InvestorOriginalLogs");
    modelBuilder.Entity<PoliticalSensitivity>().ToTable("PoliticalSensitivities");
    modelBuilder.Entity<UserComment>().ToTable("UserComments");

    // Cross-context entities owned by Security
    modelBuilder.Entity<User>().ToTable("Users", t => t.ExcludeFromMigrations());

    // Cross-context entities owned by Maintenance
    modelBuilder.Entity<AssetClass>().ToTable("AssetClasses", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<Bank>().ToTable("Banks", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<BankAccountType>().ToTable("BankAccountTypes", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<Country>().ToTable("Countries", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<DocumentType>().ToTable("DocumentTypes", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<InvestableType>().ToTable("InvestableTypes", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<InvestorSource>().ToTable("InvestorSources", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<InvestorStatus>().ToTable("InvestorStatuses", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<InvestorType>().ToTable("InvestorTypes", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<PortfolioType>().ToTable("PortfolioTypes", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<Province>().ToTable("Provinces", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<Instrument>().ToTable("Instruments", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<InstrumentPortfolioType>().ToTable("InstrumentPortfolioTypes", t => t.ExcludeFromMigrations());

    // Ignore cross-context navigation properties to prevent FK constraints to Users table (Security-owned)
    modelBuilder.Entity<InvestorChangeLog>().Ignore(e => e.ChangedByUser);
    modelBuilder.Entity<InvestorChangeLog>().Ignore(e => e.AuthorisedByUser);
    modelBuilder.Entity<InvestorHistory>().Ignore(e => e.ChangedByUser);
    modelBuilder.Entity<InvestorHistory>().Ignore(e => e.AuthorisedByUser);
    modelBuilder.Entity<UserComment>().Ignore(e => e.User);

    // Configure Investor relationships
    modelBuilder.Entity<Investor>()
      .HasMany(i => i.Portfolios)
      .WithOne(p => p.Investor)
      .HasForeignKey(p => p.InvestorId)
      .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<Investor>()
      .HasMany(i => i.BankDetails)
      .WithOne(bd => bd.Investor)
      .HasForeignKey(bd => bd.InvestorId)
      .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<Investor>()
      .HasMany(i => i.Documents)
      .WithOne(d => d.Investor)
      .HasForeignKey(d => d.InvestorId)
      .OnDelete(DeleteBehavior.Cascade);

    // Configure InvestorBankDetail relationships
    modelBuilder.Entity<InvestorBankDetail>()
      .HasMany(bd => bd.Documents)
      .WithOne(d => d.InvestorBankDetail)
      .HasForeignKey(d => d.InvestorBankDetailId)
      .OnDelete(DeleteBehavior.Cascade);

    // Configure new child entity relationships
    modelBuilder.Entity<Investor>()
      .HasMany<InvestorForeignTax>()
      .WithOne(ft => ft.Investor)
      .HasForeignKey(ft => ft.InvestorId)
      .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<Investor>()
      .HasMany<InvestorHistory>()
      .WithOne(h => h.Investor)
      .HasForeignKey(h => h.InvestorId)
      .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<Investor>()
      .HasMany<InvestorStatusHistory>()
      .WithOne(sh => sh.Investor)
      .HasForeignKey(sh => sh.InvestorId)
      .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<Investor>()
      .HasMany<InvestorChangeLog>()
      .WithOne(cl => cl.Investor)
      .HasForeignKey(cl => cl.InvestorId)
      .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<Investor>()
      .HasMany<InvestorOriginalLog>()
      .WithOne(ol => ol.Investor)
      .HasForeignKey(ol => ol.InvestorId)
      .OnDelete(DeleteBehavior.Cascade);

    // Configure InvestorLink with dual FK to Investor
    // Use Restrict on LinkedInvestor to avoid multiple cascade paths
    modelBuilder.Entity<InvestorLink>()
      .HasOne(il => il.Investor)
      .WithMany()
      .HasForeignKey(il => il.InvestorId)
      .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<InvestorLink>()
      .HasOne(il => il.LinkedInvestor)
      .WithMany()
      .HasForeignKey(il => il.LinkedInvestorId)
      .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<Investor>()
      .HasMany<PoliticalSensitivity>()
      .WithOne(ps => ps.Investor)
      .HasForeignKey(ps => ps.InvestorId)
      .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<Investor>()
      .HasMany<UserComment>()
      .WithOne(uc => uc.Investor)
      .HasForeignKey(uc => uc.InvestorId)
      .OnDelete(DeleteBehavior.Cascade);

    // Foreign keys to Maintenance context entities are not configured here
    // as they are in a separate bounded context

    // Fix self-referencing cascade on User.ModifiedBy (SQL Server disallows cascading self-refs)
    modelBuilder.Entity<User>()
      .HasOne(u => u.ModifiedByUser)
      .WithMany()
      .HasForeignKey(u => u.ModifiedBy)
      .OnDelete(DeleteBehavior.NoAction);

    // Disable cascade delete globally to avoid SQL Server multi-cascade-path errors.
    // Only parent-child relationships explicitly configured above retain Cascade.
    foreach (var fk in modelBuilder.Model.GetEntityTypes()
      .SelectMany(e => e.GetForeignKeys())
      .Where(f => f.DeleteBehavior == DeleteBehavior.Cascade
                   && f.DeclaringEntityType != f.PrincipalEntityType))
    {
      var principalType = fk.PrincipalEntityType.ClrType;
      if (principalType != typeof(Investor))
      {
        fk.DeleteBehavior = DeleteBehavior.NoAction;
      }
    }
  }
}
