namespace EtfSA.Investors.Contracts.Services;

using System.Threading.Tasks;

/// <summary>
/// Service interface for FICA (Financial Intelligence Centre Act) operations.
/// </summary>
public interface IFicaService
{
  /// <summary>
  /// Updates the FICA status fields for an investor.
  /// Migrated from cmdUpdateFicaStatus stored procedure.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <param name="ficaStatusIdIdentity">The FICA status ID for identity verification.</param>
  /// <param name="ficaStatusIdAddress">The FICA status ID for address verification.</param>
  /// <param name="ficaStatusIdTaxNumber">The FICA status ID for tax number verification.</param>
  /// <returns>A task representing the asynchronous operation.</returns>
  Task UpdateFicaStatusAsync(
    int investorId,
    int ficaStatusIdIdentity,
    int ficaStatusIdAddress,
    int ficaStatusIdTaxNumber);
}
