namespace EtfSA.Investors.App.Services;

using System.Linq;
using System.Threading.Tasks;
using EtfSA.Investors.Contracts.Dtos;
using EtfSA.Investors.Contracts.Services;

/// <summary>
/// Validates South African ID numbers using the Luhn mod-10 algorithm.
/// Matches VB IDChecker.CheckIDNo logic.
/// </summary>
public class IdValidationService(IInvestorQueryService investorQueryService) : IIdValidationService
{
  private const int ResultOk = 1;
  private const int ResultInvalidId = 2;
  private const int ResultIdAlreadyExists = 3;

  /// <inheritdoc/>
  public async Task<IdCheckResultResponse> ValidateIdNumberAsync(int investorId, string idNo)
  {
    if (string.IsNullOrWhiteSpace(idNo) || idNo.Length != 13 || !idNo.All(char.IsDigit))
    {
      return new IdCheckResultResponse { Result = ResultInvalidId, Message = "ID number must be exactly 13 digits." };
    }

    if (!IsValidLuhn(idNo))
    {
      return new IdCheckResultResponse { Result = ResultInvalidId, Message = "Invalid ID number (checksum failed)." };
    }

    // Check for duplicates
    var existing = await investorQueryService.GetInvestorByIdNumberAsync(idNo).ConfigureAwait(false);
    if (existing != null && existing.InvestorId != investorId)
    {
      return new IdCheckResultResponse { Result = ResultIdAlreadyExists, Message = "This ID number is already registered." };
    }

    return new IdCheckResultResponse { Result = ResultOk, Message = "Valid" };
  }

  /// <summary>
  /// SA ID number Luhn mod-10 check.
  /// </summary>
  private static bool IsValidLuhn(string idNumber)
  {
    int sum = 0;
    bool alternate = false;

    for (int i = idNumber.Length - 1; i >= 0; i--)
    {
      int digit = idNumber[i] - '0';

      if (alternate)
      {
        digit *= 2;
        if (digit > 9)
        {
          digit -= 9;
        }
      }

      sum += digit;
      alternate = !alternate;
    }

    return sum % 10 == 0;
  }
}
