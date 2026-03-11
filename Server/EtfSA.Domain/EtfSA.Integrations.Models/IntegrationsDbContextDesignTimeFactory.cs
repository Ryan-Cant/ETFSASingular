namespace EtfSA.Integrations.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

/// <summary>
/// Design-time factory for <see cref="IntegrationsDbContext"/>.
/// Used by EF Core tooling when generating migrations.
/// </summary>
public class IntegrationsDbContextDesignTimeFactory : IDesignTimeDbContextFactory<IntegrationsDbContext>
{
  /// <inheritdoc />
  public IntegrationsDbContext CreateDbContext(string[] args)
  {
    var optionsBuilder = new DbContextOptionsBuilder<IntegrationsDbContext>();
    optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS01;Database=etfsa-piped;Trusted_Connection=True;TrustServerCertificate=True;");

    return new IntegrationsDbContext(optionsBuilder.Options);
  }
}
