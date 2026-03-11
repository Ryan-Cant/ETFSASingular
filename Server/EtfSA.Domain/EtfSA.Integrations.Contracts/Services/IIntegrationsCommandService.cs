namespace EtfSA.Integrations.Contracts.Services;

using System.Threading.Tasks;
using EtfSA.Integrations.Models.Models;
using EtfSA.Integrations.Models.Queries;

/// <summary>
/// Service interface for Integrations command operations.
/// </summary>
public interface IIntegrationsCommandService
{
  /// <summary>
  /// Saves a Hyphen verification record (insert or update).
  /// </summary>
  /// <param name="hyphenVerification">The Hyphen verification record to save.</param>
  /// <returns>The saved Hyphen verification lookup, or null if deleted.</returns>
  Task<HyphenVerificationLookup?> SaveHyphenVerificationAsync(HyphenVerification hyphenVerification);

  /// <summary>
  /// Deletes a Hyphen verification record by ID.
  /// </summary>
  /// <param name="hyphenVerificationId">The Hyphen verification ID.</param>
  Task DeleteHyphenVerificationAsync(int hyphenVerificationId);

  /// <summary>
  /// Logs an outbound Global API call with request and response data.
  /// </summary>
  /// <param name="address">The API endpoint address.</param>
  /// <param name="inputJson">The JSON payload sent.</param>
  /// <param name="outputJson">The JSON response received.</param>
  Task LogGlobalApiCallAsync(string address, string inputJson, string outputJson);
}
