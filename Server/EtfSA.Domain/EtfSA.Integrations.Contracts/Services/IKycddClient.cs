namespace EtfSA.Integrations.Contracts.Services;

using System.Threading.Tasks;
using EtfSA.Integrations.Models.Dtos.Kycdd;

/// <summary>
/// HTTP client interface for the KYCDD identity verification API.
/// </summary>
public interface IKycddClient
{
  /// <summary>
  /// Inserts a new client record into the KYCDD verification workflow.
  /// </summary>
  /// <param name="request">The client details to register.</param>
  /// <param name="workflowId">The KYCDD workflow identifier.</param>
  Task<InsertClientResponse> InsertClientAsync(InsertClientRequest request, string workflowId);

  /// <summary>
  /// Retrieves the KYCDD verification URL for an existing client.
  /// </summary>
  /// <param name="request">The request containing the client identifier.</param>
  /// <param name="workflowId">The KYCDD workflow identifier.</param>
  Task<ClientUrlResponse> GetClientUrlAsync(ClientUrlRequest request, string workflowId);

  /// <summary>
  /// Retrieves all collected KYCDD documents for an existing client.
  /// </summary>
  /// <param name="request">The request containing the client identifier.</param>
  Task<ClientDocumentsResponse> GetClientDocumentsAsync(ClientDocumentRequest request);
}
