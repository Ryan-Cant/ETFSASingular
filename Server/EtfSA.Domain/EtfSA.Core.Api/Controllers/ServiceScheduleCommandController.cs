namespace EtfSA.Core.Api.Controllers;

using System.Threading.Tasks;
using EtfSA.Core.App;
using EtfSA.Core.Contracts.Dtos;
using EtfSA.Core.Contracts.Services;
using EtfSA.Core.Models.Dtos;
using EtfSA.Core.Models.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Handles background service schedule write operations.
/// </summary>
[Route("api/service-schedule")]
[ApiController]
[Authorize]
public class ServiceScheduleCommandController(
  IServiceScheduleCommandService commandService) : ControllerBase
{
  /// <summary>Updates a server program's schedule settings.</summary>
  [HttpPut("{id:int}")]
  [RequireRole(CoreRoles.ServiceSchedule.Edit)]
  public async Task<ActionResult<ServerProgramDto>> UpdateProgram(int id, [FromBody] UpdateServerProgramRequest request)
  {
    var updated = await commandService.UpdateProgramAsync(id, request).ConfigureAwait(false);
    if (updated == null)
      return NotFound();

    return Ok(updated);
  }
}
