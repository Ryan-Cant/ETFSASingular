namespace EtfSA.BackgroundServices.Programs;

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EtfSA.Integrations.Contracts.Services;
using EtfSA.Trades.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

/// <summary>
/// Scheduled program that polls the Global (TAU) API for the status of pending
/// direct debit trades and updates their state accordingly.
/// Corresponds to ServerProgramId = 8.
/// </summary>
public class TradeRequestScheduleProgram : Infrastructure.ScheduledProgramBase
{
  /// <summary>
  /// Initializes a new instance of the <see cref="TradeRequestScheduleProgram"/> class.
  /// </summary>
  /// <param name="serviceScopeFactory">The service scope factory.</param>
  /// <param name="logger">The logger.</param>
  public TradeRequestScheduleProgram(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<TradeRequestScheduleProgram> logger)
    : base(serviceScopeFactory, logger)
  {
  }

  /// <inheritdoc/>
  protected override int ServerProgramId => 8;

  /// <inheritdoc/>
  protected override string ProgramName => "Trade Request Schedule Program";

  /// <inheritdoc/>
  protected override int DefaultIntervalMs => 480_000; // 8 minutes

  /// <inheritdoc/>
  protected override async Task ExecuteScheduledWorkAsync(
    IServiceProvider serviceProvider,
    CancellationToken cancellationToken)
  {
    var dbContext = serviceProvider.GetRequiredService<TradesDbContext>();
    var tauClient = serviceProvider.GetRequiredService<ITauApiClient>();

    var pending = await dbContext.TradeRequests
      .Where(tradeRequest => tradeRequest.SelfLink != null && tradeRequest.CancelledDateTime == null && tradeRequest.SubmittedDateTime != null)
      .ToListAsync(cancellationToken)
      .ConfigureAwait(false);

    if (pending.Count == 0)
    {
      return;
    }

    int done = 0;
    int failed = 0;
    int notFound = 0;

    foreach (var trade in pending)
    {
      try
      {
        // GET the self_link URL (absolute TAU URL stored at submission time).
        // TAU response: { base: { instruction_state: "Done|Failed|Cancelled|Raising funds", id: "..." } }
        var response = await tauClient.GetAsync<LumpSumContributionResponse>(trade.SelfLink!, cancellationToken).ConfigureAwait(false);
        var state = response?.Base?.InstructionState;

        if (state == null)
        {
          notFound++;
          continue;
        }

        switch (state)
        {
          case "Done":
            trade.SelfLink = null; // stop polling this trade
            done++;
            break;

          case "Failed":
            trade.CancelledDateTime = DateTime.UtcNow;
            trade.CancelledReason = "Failed";
            failed++;
            break;

          case "Cancelled":
            trade.CancelledDateTime = DateTime.UtcNow;
            trade.CancelledReason = "Cancelled";
            failed++;
            break;

          case "Raising funds":
            // Still in progress — do nothing this cycle
            break;

          default:
            notFound++;
            break;
        }
      }
      catch (Exception ex)
      {
        await WriteLogAsync($"Failed to poll TradeRequestId={trade.TradeRequestId}: {ex.Message}").ConfigureAwait(false);
      }
    }

    await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    await WriteLogAsync($"Trade poll complete: {done} done, {failed} failed/cancelled, {notFound} not found.").ConfigureAwait(false);
  }

  /// <summary>
  /// TAU lump sum contribution response wrapper.
  /// </summary>
  private sealed class LumpSumContributionResponse
  {
    /// <summary>
    /// Gets or sets the base instruction data returned by TAU.
    /// </summary>
    [System.Text.Json.Serialization.JsonPropertyName("base")]
    public ContributionBase? Base { get; set; }
  }

  /// <summary>
  /// TAU contribution base fields.
  /// </summary>
  private sealed class ContributionBase
  {
    /// <summary>
    /// Gets or sets the instruction state (Done, Failed, Cancelled, "Raising funds").
    /// </summary>
    [System.Text.Json.Serialization.JsonPropertyName("instruction_state")]
    public string? InstructionState { get; set; }

    /// <summary>
    /// Gets or sets the TAU instruction ID (used for withdrawal request lookup).
    /// </summary>
    [System.Text.Json.Serialization.JsonPropertyName("id")]
    public string? Id { get; set; }
  }
}
