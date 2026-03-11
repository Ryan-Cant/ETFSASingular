namespace EtfSA.Reporting.Contracts.Services;

using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Service interface for retrieving investor statements from TAU.
/// </summary>
public interface IStatementService
{
  /// <summary>
  /// Gets a detailed statement PDF for the given investor and portfolio type within the date range.
  /// Returns the raw PDF bytes and a suggested file name.
  /// </summary>
  Task<(byte[] PdfBytes, string FileName)> GetDetailedStatementAsync(
    int investorId,
    int portfolioTypeId,
    System.DateTime startDate,
    System.DateTime endDate,
    CancellationToken cancellationToken = default);
}
