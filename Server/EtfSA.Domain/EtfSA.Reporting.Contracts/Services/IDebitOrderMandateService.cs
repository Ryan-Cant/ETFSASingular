namespace EtfSA.Reporting.Contracts.Services;

using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Service for generating debit order mandate PDF documents.
/// </summary>
public interface IDebitOrderMandateService
{
  /// <summary>
  /// Generates a password-protected PDF for a debit order mandate.
  /// </summary>
  /// <param name="contractNo">The TAU contract number.</param>
  /// <param name="selfLink">The TAU HATEOAS self-link URL for the contribution.</param>
  /// <param name="investorId">The investor ID.</param>
  /// <param name="cancellationToken">Optional cancellation token.</param>
  /// <returns>The PDF bytes and the investor's ID number used as the password.</returns>
  Task<(byte[] PdfBytes, string Password)> GenerateMandatePdfAsync(
    string contractNo,
    string selfLink,
    int investorId,
    CancellationToken cancellationToken = default);
}
