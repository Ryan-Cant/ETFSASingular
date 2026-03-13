namespace EtfSA.Security.Models;

using Microsoft.EntityFrameworkCore;
using Neo.Model;
using Neo.Model.MultiTenancy;
using Neo.Model.Processing;
using EtfSA.Core.Models.Models;
using EtfSA.Investors.Models.Models;
using EtfSA.Maintenance.Models.Models;
using EtfSA.Security.Models.Models;

public class SecurityDbContext(
  DbContextOptions<SecurityDbContext> options,
  DbContextProcessingOptions<SecurityDbContext> processingOptions,
  ITenantService tenantService)
  : DbContextBase<SecurityDbContext>(options, processingOptions, tenantService)
{

  public DbSet<Registration> Registrations { get; set; } = null!;

  public DbSet<EmailVerification> EmailVerifications { get; set; } = null!;

  public DbSet<LoginAudit> LoginAudits { get; set; } = null!;

  public DbSet<Email> Emails { get; set; } = null!;

  public DbSet<SecurityRole> SecurityRoles { get; set; } = null!;

  public DbSet<SecurityGroup> SecurityGroups { get; set; } = null!;

  public DbSet<SecurityGroupRole> SecurityGroupRoles { get; set; } = null!;

  public DbSet<SecurityGroupUser> SecurityGroupUsers { get; set; } = null!;

  public DbSet<InvestorCommunicationPreference> InvestorCommunicationPreferences { get; set; } = null!;

  // Cross-context entity access for activation + login
  public DbSet<User> Users { get; set; } = null!;

  public DbSet<Investor> Investors { get; set; } = null!;

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Registration>().ToTable("Registrations");
    modelBuilder.Entity<EmailVerification>().ToTable("EmailVerifications");
    modelBuilder.Entity<LoginAudit>().ToTable("LoginAudits");
    modelBuilder.Entity<Email>().ToTable("Emails");
    modelBuilder.Entity<SecurityRole>().ToTable("SecurityRoles");
    modelBuilder.Entity<SecurityGroup>().ToTable("SecurityGroups");
    modelBuilder.Entity<SecurityGroupRole>().ToTable("SecurityGroupRoles");
    modelBuilder.Entity<SecurityGroupUser>().ToTable("SecurityGroupUsers");
    modelBuilder.Entity<InvestorCommunicationPreference>().ToTable("InvestorCommunicationPreferences");
    modelBuilder.Entity<User>().ToTable("Users");
    modelBuilder.Entity<Investor>().ToTable("Investors", t => t.ExcludeFromMigrations());

    // SecurityGroup relationships
    modelBuilder.Entity<SecurityGroup>()
      .HasMany(g => g.SecurityGroupRoles)
      .WithOne(gr => gr.SecurityGroup)
      .HasForeignKey(gr => gr.SecurityGroupId);

    modelBuilder.Entity<SecurityGroup>()
      .HasMany(g => g.SecurityGroupUsers)
      .WithOne(gu => gu.SecurityGroup)
      .HasForeignKey(gu => gu.SecurityGroupId);

    // Ignore navigation properties from other contexts that we don't manage
    modelBuilder.Entity<User>().Ignore(u => u.ModifiedByUser);
    modelBuilder.Entity<Investor>().Ignore(i => i.Portfolios);
    modelBuilder.Entity<Investor>().Ignore(i => i.BankDetails);
    modelBuilder.Entity<Investor>().Ignore(i => i.Documents);
    modelBuilder.Entity<Investor>().Ignore(i => i.InvestorType);
    modelBuilder.Entity<Investor>().Ignore(i => i.InvestorStatus);
    modelBuilder.Entity<Investor>().Ignore(i => i.Province);
    modelBuilder.Entity<Investor>().Ignore(i => i.Country);
    modelBuilder.Entity<Investor>().Ignore(i => i.InvestorSource);
    modelBuilder.Entity<InvestorCommunicationPreference>().Ignore(e => e.Investor);

    // Exclude cross-context entities from migrations (owned by Investors context)
    modelBuilder.Entity<Portfolio>().ToTable("Portfolios", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<InvestorBankDetail>().ToTable("InvestorBankDetails", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<InvestorBankDetailDocument>().ToTable("InvestorBankDetailDocuments", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<InvestorDocument>().ToTable("InvestorDocuments", t => t.ExcludeFromMigrations());

    // Exclude cross-context entities from migrations (owned by Maintenance context)
    modelBuilder.Entity<InvestorSource>().ToTable("InvestorSources", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<InvestorStatus>().ToTable("InvestorStatuses", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<InvestorType>().ToTable("InvestorTypes", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<AssetClass>().ToTable("AssetClasses", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<Bank>().ToTable("Banks", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<BankAccountType>().ToTable("BankAccountTypes", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<Country>().ToTable("Countries", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<DocumentType>().ToTable("DocumentTypes", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<InvestableType>().ToTable("InvestableTypes", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<Instrument>().ToTable("Instruments", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<InstrumentPortfolioType>().ToTable("InstrumentPortfolioTypes", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<PortfolioType>().ToTable("PortfolioTypes", t => t.ExcludeFromMigrations());
    modelBuilder.Entity<Province>().ToTable("Provinces", t => t.ExcludeFromMigrations());
  }
}
