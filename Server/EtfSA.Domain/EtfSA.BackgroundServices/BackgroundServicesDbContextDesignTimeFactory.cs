namespace EtfSA.BackgroundServices;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

/// <summary>
/// Design-time factory for <see cref="BackgroundServicesDbContext"/>.
/// Used by EF Core tooling when generating migrations.
/// </summary>
public class BackgroundServicesDbContextDesignTimeFactory : IDesignTimeDbContextFactory<BackgroundServicesDbContext>
{
  /// <inheritdoc />
  public BackgroundServicesDbContext CreateDbContext(string[] args)
  {
    var optionsBuilder = new DbContextOptionsBuilder<BackgroundServicesDbContext>();
    optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS01;Database=etfsa-piped;Trusted_Connection=True;TrustServerCertificate=True;");

    return new BackgroundServicesDbContext(optionsBuilder.Options);
  }
}
