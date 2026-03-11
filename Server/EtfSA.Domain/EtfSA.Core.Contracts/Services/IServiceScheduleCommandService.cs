namespace EtfSA.Core.Contracts.Services;

using System.Threading.Tasks;
using EtfSA.Core.Contracts.Dtos;
using EtfSA.Core.Models.Dtos;

/// <summary>
/// Command service for background service schedule write operations.
/// </summary>
public interface IServiceScheduleCommandService
{
  /// <summary>Updates a server program's schedule settings. Returns the updated program DTO.</summary>
  Task<ServerProgramDto?> UpdateProgramAsync(int id, UpdateServerProgramRequest request);
}
