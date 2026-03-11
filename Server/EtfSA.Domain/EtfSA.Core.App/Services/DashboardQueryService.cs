namespace EtfSA.Core.App.Services;

using System;
using System.Threading.Tasks;
using EtfSA.Core.Contracts.Dtos;
using EtfSA.Core.Contracts.Services;
using EtfSA.Security.Models;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Query service for dashboard statistics.
/// </summary>
public class DashboardQueryService(SecurityDbContext securityDb) : IDashboardQueryService
{
  private const int RecentRegistrationsDays = 30;

  private readonly SecurityDbContext securityDb = securityDb;

  /// <inheritdoc/>
  public async Task<DashboardStatsDto> GetDashboardStatsAsync()
  {
    int totalInvestors = await securityDb.Investors
      .CountAsync()
      .ConfigureAwait(false);

    int activeInvestors = await securityDb.Investors
      .CountAsync(i => !i.Inactive)
      .ConfigureAwait(false);

    var cutoff = DateTime.UtcNow.AddDays(-RecentRegistrationsDays);
    int recentRegistrations = await securityDb.Registrations
      .CountAsync(r => r.CreatedDate >= cutoff)
      .ConfigureAwait(false);

    // Pending counts will be populated when call-centre service is wired.
    // For now return zeros — the call centre endpoints themselves provide the real data.
    return new DashboardStatsDto
    {
      TotalInvestors = totalInvestors,
      ActiveInvestors = activeInvestors,
      RecentRegistrations = recentRegistrations,
      PendingDocuments = 0,
      PendingBankingAuth = 0,
      PendingChanges = 0,
    };
  }
}
