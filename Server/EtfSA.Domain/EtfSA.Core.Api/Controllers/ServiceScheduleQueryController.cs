namespace EtfSA.Core.Api.Controllers;

using System.Collections.Generic;
using System.Threading.Tasks;
using EtfSA.Core.App;
using EtfSA.Core.Contracts.Dtos;
using EtfSA.Core.Contracts.Services;
using Neo.Model.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Handles background service schedule read operations.
/// </summary>
[Route("api/service-schedule")]
[ApiController]
[Authorize]
public class ServiceScheduleQueryController(
  IServiceScheduleQueryService queryService) : ControllerBase
{
  /// <summary>Returns all server programs ordered by name.</summary>
  [HttpGet]
  [RequireRole(CoreRoles.ServiceSchedule.View)]
  public async Task<ActionResult<List<ServerProgramDto>>> GetAll()
  {
    var programs = await queryService.GetAllProgramsAsync().ConfigureAwait(false);
    return Ok(programs);
  }

  /// <summary>Returns a single server program by ID.</summary>
  [HttpGet("{id:int}")]
  [RequireRole(CoreRoles.ServiceSchedule.View)]
  public async Task<ActionResult<ServerProgramDto>> GetProgram([FromRoute] int id)
  {
    var program = await queryService.GetProgramAsync(id).ConfigureAwait(false);
    if (program == null)
      return NotFound();

    return Ok(program);
  }

  /// <summary>Returns the most recent log entries for a server program.</summary>
  [HttpGet("{id:int}/logs")]
  [RequireRole(CoreRoles.ServiceSchedule.View)]
  public async Task<ActionResult<List<ServerProgramLogDto>>> GetLogs([FromRoute] int id)
  {
    var logs = await queryService.GetProgramLogsAsync(id).ConfigureAwait(false);
    return Ok(logs);
  }
}
