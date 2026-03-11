namespace EtfSA.Reporting.App.Reports.Investors;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Neo.Reporting;

/// <summary>
/// Builds the Investors report model by calling the RptProcs.rptInvestorReport stored procedure.
/// </summary>
public class InvestorReportBuilder(
  IConfiguration configuration) : IReportModelBuilder<InvestorReportCriteria, InvestorReportModel>
{
  /// <inheritdoc />
  public async Task<InvestorReportModel> BuildModelAsync(
    InvestorReportCriteria criteria,
    ReportOptions reportOptions)
  {
    string? connectionString = configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrEmpty(connectionString))
    {
      return new InvestorReportModel();
    }

    var investors = new List<InvestorReportRow>();

    await using var connection = new SqlConnection(connectionString);
    await connection.OpenAsync().ConfigureAwait(false);

    await using var command = connection.CreateCommand();
    command.CommandText = "RptProcs.rptInvestorReport";
    command.CommandType = System.Data.CommandType.StoredProcedure;

    if (criteria.InvestorStatusId.HasValue)
    {
      command.Parameters.AddWithValue("@InvestorStatusID", criteria.InvestorStatusId.Value);
    }
    else
    {
      command.Parameters.AddWithValue("@InvestorStatusID", DBNull.Value);
    }

    await using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);

    while (await reader.ReadAsync().ConfigureAwait(false))
    {
      investors.Add(MapRow(reader));
    }

    return new InvestorReportModel { Investors = investors };
  }

  private static InvestorReportRow MapRow(SqlDataReader reader)
  {
    var row = new InvestorReportRow();

    for (int i = 0; i < reader.FieldCount; i++)
    {
      if (reader.IsDBNull(i))
      {
        continue;
      }

      string name = reader.GetName(i);

      switch (name)
      {
        case "InvestorId":
        case "InvestorID":
          row.InvestorId = reader.GetInt32(i);
          break;
        case "FirstName":
        case "Firstname":
          row.FirstName = reader.GetString(i);
          break;
        case "Surname":
        case "LastName":
          row.Surname = reader.GetString(i);
          break;
        case "IDNumber":
        case "IdNumber":
          row.IDNumber = reader.GetString(i);
          break;
        case "Email":
        case "EmailAddress":
          row.Email = reader.GetString(i);
          break;
        case "CellNo":
        case "CellNumber":
          row.CellNo = reader.GetString(i);
          break;
        case "Status":
        case "InvestorStatus":
          row.Status = reader.GetString(i);
          break;
        case "RegistrationDate":
        case "CreatedDate":
          row.RegistrationDate = reader.GetDateTime(i);
          break;
        case "PortfolioTypes":
          row.PortfolioTypes = reader.GetString(i);
          break;
      }
    }

    return row;
  }
}
