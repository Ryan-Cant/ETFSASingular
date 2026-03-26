namespace EtfSA.Core.Contracts.Services;

using System.Collections.Generic;
using System.Threading.Tasks;
using EtfSA.Core.Contracts.Dtos;

/// <summary>
/// Query service for background service schedule information.
/// </summary>
public interface IServiceScheduleQueryService
{
  /// <summary>Returns all server programs ordered by name.</summary>
  Task<List<ServerProgramDto>> GetAllProgramsAsync();

  /// <summary>Returns a single server program by ID, or <c>null</c> if not found.</summary>
  Task<ServerProgramDto?> GetProgramAsync(int id);

  /// <summary>Returns the most recent log entries for a server program.</summary>
  /// <param name="id">The server program ID.</param>
  /// <param name="maxResults">Maximum number of log entries to return.</param>
  Task<List<ServerProgramLogDto>> GetProgramLogsAsync(int id, int maxResults = 50);
}
