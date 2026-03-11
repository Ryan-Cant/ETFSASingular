namespace EtfSA.Trades.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

/// <summary>
/// Design-time factory for <see cref="TradesDbContext"/>.
/// Used by EF Core tooling when generating migrations.
/// </summary>
public class TradesDbContextDesignTimeFactory : IDesignTimeDbContextFactory<TradesDbContext>
{
  /// <inheritdoc />
  public TradesDbContext CreateDbContext(string[] args)
  {
    var optionsBuilder = new DbContextOptionsBuilder<TradesDbContext>();
    optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS01;Database=etfsa-piped;Trusted_Connection=True;TrustServerCertificate=True;");

    return new TradesDbContext(optionsBuilder.Options);
  }
}
