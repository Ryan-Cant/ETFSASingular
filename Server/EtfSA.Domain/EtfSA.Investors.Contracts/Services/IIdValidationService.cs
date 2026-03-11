namespace EtfSA.Investors.Contracts.Services;

using System.Threading.Tasks;
using EtfSA.Investors.Contracts.Dtos;

/// <summary>
/// Validates South African ID numbers using the Luhn mod-10 algorithm.
/// </summary>
public interface IIdValidationService
{
  /// <summary>
  /// Validates an SA ID number and checks for duplicates.
  /// </summary>
  Task<IdCheckResultResponse> ValidateIdNumberAsync(int investorId, string idNo);
}
