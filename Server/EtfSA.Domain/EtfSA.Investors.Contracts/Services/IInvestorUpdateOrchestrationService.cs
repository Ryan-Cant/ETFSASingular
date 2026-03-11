namespace EtfSA.Investors.Contracts.Services;

using System.Threading.Tasks;
using EtfSA.Investors.Contracts.Dtos;

/// <summary>
/// Orchestrates investor profile update workflows with optional FICA verification.
/// </summary>
public interface IInvestorUpdateOrchestrationService
{
  /// <summary>
  /// Updates investor address details and optionally triggers FICA verification.
  /// </summary>
  Task UpdateAddressDetailsAsync(UpdateAddressCommand command);

  /// <summary>
  /// Updates investor tax details (tax number + foreign taxes) and optionally triggers FICA verification.
  /// </summary>
  Task UpdateTaxDetailsAsync(InvestorTaxDetailCommand command);

  /// <summary>
  /// Updates investor identity document and optionally triggers FICA verification.
  /// </summary>
  Task UpdateIdentityAsync(UpdateIdentityCommand command);

  /// <summary>
  /// Marks investor as ready to invest (status transition).
  /// </summary>
  Task<bool> MarkReadyToInvestAsync(int investorId);
}
