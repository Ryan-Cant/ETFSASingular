namespace EtfSA.Reporting.App.Services;

using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using EtfSA.Reporting.Contracts.Dtos;
using EtfSA.Reporting.Contracts.Services;

/// <summary>
/// Queries distribution data from the TAU database using the getRODistributionList stored procedure.
/// Matches the VB RODistributionList data portal fetch pattern.
/// </summary>
public class DistributionQueryService(
  IConfiguration configuration,
  ILogger<DistributionQueryService> logger) : IDistributionQueryService
{
  public async Task<List<DistributionDto>> GetDistributionsAsync(int portfolioTypeId, int investorId)
  {
    string? connectionString = configuration.GetConnectionString("TauConnection");
    if (string.IsNullOrWhiteSpace(connectionString))
    {
      logger.LogWarning("TauConnection connection string is not configured. Returning empty distribution list.");
      return [];
    }

    var results = new List<DistributionDto>();

    await using var connection = new SqlConnection(connectionString);
    await connection.OpenAsync().ConfigureAwait(false);

    await using var command = connection.CreateCommand();
    command.CommandText = "getRODistributionList";
    command.CommandType = CommandType.StoredProcedure;
    command.Parameters.AddWithValue("@PortfolioTypeId", portfolioTypeId);
    command.Parameters.AddWithValue("@InvestorId", investorId);

    await using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
    while (await reader.ReadAsync().ConfigureAwait(false))
    {
      results.Add(new DistributionDto
      {
        PolicyNo = reader.GetString(reader.GetOrdinal("PolicyNo")),
        TransactionType = reader.GetString(reader.GetOrdinal("TransactionType")),
        SettlementDate = reader.GetDateTime(reader.GetOrdinal("SettlementDate")),
        InstrumentName = reader.GetString(reader.GetOrdinal("InstrumentName")),
        InstrumentCode = reader.GetString(reader.GetOrdinal("InstrumentCode")),
        Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
        WithholdingTax = reader.GetDecimal(reader.GetOrdinal("WithholdingTax")),
      });
    }

    return results;
  }
}
