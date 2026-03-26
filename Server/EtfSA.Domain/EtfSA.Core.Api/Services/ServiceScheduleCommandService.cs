namespace EtfSA.Core.Api.Services;

using System.Threading.Tasks;
using EtfSA.BackgroundServices;
using EtfSA.Core.Contracts.Dtos;
using EtfSA.Core.Contracts.Services;
using EtfSA.Core.Models.Dtos;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Command service for background service schedule write operations.
/// </summary>
public class ServiceScheduleCommandService(
  BackgroundServicesDbContext dbContext,
  IServiceScheduleQueryService queryService) : IServiceScheduleCommandService
{
  private readonly BackgroundServicesDbContext dbContext = dbContext;
  private readonly IServiceScheduleQueryService queryService = queryService;

  /// <inheritdoc/>
  public async Task<ServerProgramDto?> UpdateProgramAsync(int id, UpdateServerProgramRequest request)
  {
    var program = await this.dbContext.ServerPrograms
      .FindAsync(id)
      .ConfigureAwait(false);

    if (program == null)
    {
      return null;
    }

    program.IntervalMs = request.IntervalMs;
    program.ActiveInd = request.ActiveInd;
    program.Info = request.Info;

    await this.dbContext.SaveChangesAsync().ConfigureAwait(false);

    return await this.queryService.GetProgramAsync(id).ConfigureAwait(false);
  }
}
