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
      .OrderBy(program => program.ServerProgramName)
      .Select(program => new
      {
        program.ServerProgramId,
        program.ServerProgramName,
        program.Info,
        program.IntervalMs,
        program.ActiveInd,
        LastRunDate = dbContext.ServerProgramLogs
          .Where(log => log.ServerProgramId == program.ServerProgramId)
          .OrderByDescending(log => log.LogDateTime)
          .Select(log => (DateTime?)log.LogDateTime)
          .FirstOrDefault(),
      })
      .ToListAsync()
      .ConfigureAwait(false);

    return programs.Select(program => new ServerProgramDto
    {
      ServerProgramId = program.ServerProgramId,
      ProgramName = program.ServerProgramName,
      Info = program.Info,
      IntervalMs = program.IntervalMs,
      ActiveInd = program.ActiveInd,
      LastRunDate = program.LastRunDate,
      NextRunDate = program.ActiveInd && program.LastRunDate.HasValue
        ? program.LastRunDate.Value.AddMilliseconds(program.IntervalMs)
        : null,
    }).ToList();
  }

  /// <inheritdoc/>
  public async Task<ServerProgramDto?> GetProgramAsync(int id)
  {
    var program = await dbContext.ServerPrograms
      .FirstOrDefaultAsync(serverProgram => serverProgram.ServerProgramId == id)
      .ConfigureAwait(false);

    if (program == null)
      return null;

    var lastRunDate = await dbContext.ServerProgramLogs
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
      NextRunDate = program.ActiveInd && lastRunDate.HasValue
        ? lastRunDate.Value.AddMilliseconds(program.IntervalMs)
        : null,
    };
  }

  /// <inheritdoc/>
  public Task<List<ServerProgramLogDto>> GetProgramLogsAsync(int id)
  {
    return dbContext.ServerProgramLogs
      .Where(log => log.ServerProgramId == id)
      .OrderByDescending(log => log.LogDateTime)
      .Take(50)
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
