namespace EtfSA.Integrations.Contracts.Services;

using System.Threading.Tasks;
using EtfSA.Integrations.Contracts.Dtos.Kycdd;

/// <summary>
/// Orchestration service for KYCDD webhook processing.
/// </summary>
public interface IKycddWebhookOrchestrationService
{
  /// <summary>
  /// Processes a KYCDD individual investor webhook (11-step orchestration).
  /// </summary>
  /// <param name="payload">The KYCDD investor payload.</param>
  /// <returns>A task representing the asynchronous operation.</returns>
  Task ProcessInvestorIndividualAsync(KycddInvestorPayload payload);

  /// <summary>
  /// Processes a KYCDD legal entity webhook (partial — matches VB implementation).
  /// </summary>
  /// <param name="payload">The KYCDD legal entity payload.</param>
  /// <returns>A task representing the asynchronous operation.</returns>
  Task ProcessLegalEntityAsync(KycddLegalEntityPayload payload);
}
