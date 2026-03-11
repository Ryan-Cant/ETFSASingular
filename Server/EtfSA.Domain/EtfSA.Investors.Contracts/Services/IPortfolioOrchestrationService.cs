namespace EtfSA.Investors.Contracts.Services;

using System.Threading;
using System.Threading.Tasks;
using EtfSA.Investors.Contracts.Dtos;

/// <summary>
/// Orchestrates portfolio operations involving the TAU Global API.
/// </summary>
public interface IPortfolioOrchestrationService
{
  /// <summary>
  /// Gets the full portfolio balance including TAU data and merged pending trades.
  /// </summary>
  Task<PortfolioBalanceResponse?> GetPortfolioBalanceAsync(
    int investorId,
    int portfolioTypeId,
    CancellationToken cancellationToken = default);

  /// <summary>
  /// Gets graph data (historical values) from TAU for a portfolio.
  /// </summary>
  Task<GraphDataResponse?> GetGraphDataAsync(
    int investorId,
    int portfolioTypeId,
    GraphDataCriteria criteria,
    CancellationToken cancellationToken = default);

  /// <summary>
  /// Creates and signs a portfolio on TAU.
  /// </summary>
  Task CreateAndSignPortfolioAsync(
    int investorId,
    int portfolioTypeId,
    CancellationToken cancellationToken = default);
}
