namespace EtfSA.Trades.Models;

using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Neo.Model.MultiTenancy;
using Neo.Model.Processing;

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

    var processingOptions = new DbContextProcessingOptions<TradesDbContext>();
    var tenantService = new DesignTimeTenantService();

    return new TradesDbContext(optionsBuilder.Options, processingOptions, tenantService);
  }

  private class DesignTimeTenantService : ITenantService
  {
    public int TenantId => 0;

    public bool IsMultiTenancy => false;

    public int GetCurrentTenantId() => 0;

    public Task RunWithOverrideTenantIdAsync(int tenantId, Func<Task> action) => action();

    public Task<T> RunWithOverrideTenantIdAsync<T>(int tenantId, Func<Task<T>> action) => action();
  }
}
