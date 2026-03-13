namespace EtfSA.Investors.App.Services;

using System;
using System.Threading.Tasks;
using Neo.Model.Exceptions;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Investors.Contracts.Services;
using EtfSA.Investors.Models;
using EtfSA.Investors.Models.Models;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Service implementation for FICA operations.
/// </summary>
/// <param name="investorsDbContext">The investors database context.</param>
public class FicaService(
  InvestorsDbContext investorsDbContext
) : IFicaService
{
  private readonly InvestorsDbContext investorsDbContext = investorsDbContext;

  /// <inheritdoc/>
  public async Task UpdateFicaStatusAsync(
    int investorId,
    int ficaStatusIdIdentity,
    int ficaStatusIdAddress,
    int ficaStatusIdTaxNumber)
  {
    Investor investor = await this.investorsDbContext.Investors
      .FirstOrDefaultAsync(i => i.InvestorId == investorId)
      .ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException($"Investor with ID {investorId} not found.");

    int previousStatusId = investor.InvestorStatusId;

    // Update FICA status fields
    investor.FicaStatusIdIdentity = ficaStatusIdIdentity;
    investor.FicaStatusIdAddress = ficaStatusIdAddress;
    investor.FicaStatusIdTaxNumber = ficaStatusIdTaxNumber;

    await this.investorsDbContext.SaveChangesAsync().ConfigureAwait(false);

    // Insert status history record if status changed
    if (investor.InvestorStatusId != previousStatusId)
    {
      InvestorStatusHistory statusHistory = new()
      {
        InvestorId = investorId,
        InvestorStatusId = investor.InvestorStatusId,
        CreatedDate = DateTime.UtcNow
      };

      this.investorsDbContext.InvestorStatusHistories.Add(statusHistory);
      await this.investorsDbContext.SaveChangesAsync().ConfigureAwait(false);
    }
  }
}
