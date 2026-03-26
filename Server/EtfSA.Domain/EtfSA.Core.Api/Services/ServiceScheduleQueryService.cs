namespace EtfSA.Core.Api.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EtfSA.BackgroundServices;
using EtfSA.Core.Contracts.Dtos;
using EtfSA.Core.Contracts.Services;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Query service for background service schedule information.
/// </summary>
public class ServiceScheduleQueryService(
  BackgroundServicesDbContext dbContext) : IServiceScheduleQueryService
{
  private readonly BackgroundServicesDbContext dbContext = dbContext;

  /// <inheritdoc/>
  public async Task<List<ServerProgramDto>> GetAllProgramsAsync()
  {
    return await this.dbContext.ServerPrograms
      .OrderBy(program => program.ServerProgramName)
      .Select(program => new ServerProgramDto
      {
        ServerProgramId = program.ServerProgramId,
        ProgramName = program.ServerProgramName,
        Info = program.Info,
        IntervalMs = program.IntervalMs,
        ActiveInd = program.ActiveInd,
        LastRunDate = this.dbContext.ServerProgramLogs
          .Where(log => log.ServerProgramId == program.ServerProgramId)
          .OrderByDescending(log => log.LogDateTime)
          .Select(log => (DateTime?)log.LogDateTime)
          .FirstOrDefault(),
        NextRunDate = program.ActiveInd
          ? this.dbContext.ServerProgramLogs
              .Where(log => log.ServerProgramId == program.ServerProgramId)
              .OrderByDescending(log => log.LogDateTime)
              .Select(log => (DateTime?)log.LogDateTime.AddMilliseconds(program.IntervalMs))
              .FirstOrDefault()
          : null,
      })
      .ToListAsync()
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<ServerProgramDto?> GetProgramAsync(int id)
  {
    var program = await this.dbContext.ServerPrograms
      .FindAsync(id)
      .ConfigureAwait(false);

    if (program == null)
    {
      return null;
    }

    var lastRunDate = await this.dbContext.ServerProgramLogs
      .Where(log => log.ServerProgramId == id)
      .OrderByDescending(log => log.LogDateTime)
      .Select(log => (DateTime?)log.LogDateTime)
      .FirstOrDefaultAsync()
      .ConfigureAwait(false);

    return new ServerProgramDto
    {
      ServerProgramId = program.ServerProgramId,
      ProgramName = program.ServerProgramName,
      Info = program.Info,
      IntervalMs = program.IntervalMs,
      ActiveInd = program.ActiveInd,
      LastRunDate = lastRunDate,
      NextRunDate = program.ActiveInd && lastRunDate != null
        ? lastRunDate.Value.AddMilliseconds(program.IntervalMs)
        : null,
    };
  }

  /// <inheritdoc/>
  public Task<List<ServerProgramLogDto>> GetProgramLogsAsync(int id, int maxResults = 50)
  {
    return this.dbContext.ServerProgramLogs
      .Where(log => log.ServerProgramId == id)
      .OrderByDescending(log => log.LogDateTime)
      .Take(maxResults)
      .Select(log => new ServerProgramLogDto
      {
        ServerProgramLogId = log.ServerProgramLogId,
        ServerProgramId = log.ServerProgramId,
        Message = log.LogMessage,
        RunDate = log.LogDateTime,
      })
      .ToListAsync();
  }
}
