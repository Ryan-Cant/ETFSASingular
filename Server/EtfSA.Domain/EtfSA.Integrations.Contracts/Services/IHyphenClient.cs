namespace EtfSA.Integrations.Contracts.Services;

using System.Threading.Tasks;
using EtfSA.Integrations.Models.Dtos.Hyphen;

/// <summary>
/// HTTP client interface for the Hyphen bank account verification API.
/// </summary>
public interface IHyphenClient
{
  /// <summary>
  /// Submits a new bank account verification request to Hyphen.
  /// </summary>
  /// <param name="request">The verification request data.</param>
  Task<HyphenVerificationResult> SubmitVerificationAsync(HyphenVerificationRequest request);

  /// <summary>
  /// Queries an existing Hyphen verification by transaction reference.
  /// </summary>
  /// <param name="transactionReference">The Hyphen transaction reference to query.</param>
  Task<HyphenVerificationResult?> QueryVerificationAsync(string transactionReference);
}
