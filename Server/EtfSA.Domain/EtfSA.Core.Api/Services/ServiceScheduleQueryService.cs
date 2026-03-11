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
  /// <inheritdoc/>
  public async Task<List<ServerProgramDto>> GetAllProgramsAsync()
  {
    var programs = await dbContext.ServerPrograms
      .OrderBy(p => p.ServerProgramName)
      .Select(p => new
      {
        p.ServerProgramId,
        p.ServerProgramName,
        p.Info,
        p.IntervalMs,
        p.ActiveInd,
        LastRunDate = dbContext.ServerProgramLogs
          .Where(l => l.ServerProgramId == p.ServerProgramId)
          .OrderByDescending(l => l.LogDateTime)
          .Select(l => (DateTime?)l.LogDateTime)
          .FirstOrDefault(),
      })
      .ToListAsync()
      .ConfigureAwait(false);

    return programs.Select(p => new ServerProgramDto
    {
      ServerProgramId = p.ServerProgramId,
      ProgramName = p.ServerProgramName,
      Info = p.Info,
      IntervalMs = p.IntervalMs,
      ActiveInd = p.ActiveInd,
      LastRunDate = p.LastRunDate,
      NextRunDate = p.ActiveInd && p.LastRunDate.HasValue
        ? p.LastRunDate.Value.AddMilliseconds(p.IntervalMs)
        : null,
    }).ToList();
  }

  /// <inheritdoc/>
  public async Task<ServerProgramDto?> GetProgramAsync(int id)
  {
    var program = await dbContext.ServerPrograms
      .FirstOrDefaultAsync(p => p.ServerProgramId == id)
      .ConfigureAwait(false);

    if (program == null)
      return null;

    var lastRunDate = await dbContext.ServerProgramLogs
      .Where(l => l.ServerProgramId == id)
      .OrderByDescending(l => l.LogDateTime)
      .Select(l => (DateTime?)l.LogDateTime)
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
      NextRunDate = program.ActiveInd && lastRunDate.HasValue
        ? lastRunDate.Value.AddMilliseconds(program.IntervalMs)
        : null,
    };
  }

  /// <inheritdoc/>
  public async Task<List<ServerProgramLogDto>> GetProgramLogsAsync(int id)
  {
    return await dbContext.ServerProgramLogs
      .Where(l => l.ServerProgramId == id)
      .OrderByDescending(l => l.LogDateTime)
      .Take(50)
      .Select(l => new ServerProgramLogDto
      {
        ServerProgramLogId = l.ServerProgramLogId,
        ServerProgramId = l.ServerProgramId,
        Message = l.LogMessage,
        RunDate = l.LogDateTime,
      })
      .ToListAsync()
      .ConfigureAwait(false);
  }
}
