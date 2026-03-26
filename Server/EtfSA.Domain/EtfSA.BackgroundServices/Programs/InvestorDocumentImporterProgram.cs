namespace EtfSA.BackgroundServices.Programs;

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EtfSA.BackgroundServices.Configuration;
using EtfSA.Investors.Models;
using EtfSA.Investors.Models.Models;
using EtfSA.Maintenance.Models;
using EtfSA.Maintenance.Models.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

/// <summary>
/// Scheduled program that imports PDF tax certificates from a configured folder,
/// matches them to investors via the TAU contract list, and stores them as
/// <see cref="InvestorDocument"/> records.
/// Corresponds to ServerProgramId = 10.
/// </summary>
public class InvestorDocumentImporterProgram : Infrastructure.ScheduledProgramBase
{
  /// <summary>
  /// The document type name used for tax certificates.
  /// </summary>
  private const string TaxCertificateDocTypeName = "Tax Certificate";

  /// <summary>
  /// Initializes a new instance of the <see cref="InvestorDocumentImporterProgram"/> class.
  /// </summary>
  /// <param name="serviceScopeFactory">The service scope factory.</param>
  /// <param name="logger">The logger.</param>
  public InvestorDocumentImporterProgram(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<InvestorDocumentImporterProgram> logger)
    : base(serviceScopeFactory, logger)
  {
  }

  /// <inheritdoc/>
  protected override int ServerProgramId => 10;

  /// <inheritdoc/>
  protected override string ProgramName => "Investor Document Importer";

  /// <inheritdoc/>
  protected override int DefaultIntervalMs => 1_800_000; // 30 minutes

  /// <inheritdoc/>
  protected override async Task ExecuteScheduledWorkAsync(
    IServiceProvider serviceProvider,
    CancellationToken cancellationToken)
  {
    var settings = serviceProvider.GetRequiredService<IOptions<DocumentImportSettings>>().Value;

    if (string.IsNullOrWhiteSpace(settings.ImportFolderPath) || !Directory.Exists(settings.ImportFolderPath))
    {
      await WriteLogAsync($"Import folder not found: '{settings.ImportFolderPath}'. Skipping run.").ConfigureAwait(false);
      return;
    }

    var archivePath = settings.ImportFolderPath.Replace("Incoming", "Archive", StringComparison.OrdinalIgnoreCase);

    if (!Directory.Exists(archivePath))
    {
      Directory.CreateDirectory(archivePath);
    }

    var pdfFiles = Directory.GetFiles(settings.ImportFolderPath, "*.pdf");

    if (pdfFiles.Length == 0)
    {
      return;
    }

    var configuration = serviceProvider.GetRequiredService<IConfiguration>();
    var tauConnectionString = configuration.GetConnectionString("TauConnection");

    if (string.IsNullOrWhiteSpace(tauConnectionString))
    {
      await WriteLogAsync("TauConnection connection string is not configured. Skipping run.").ConfigureAwait(false);
      return;
    }

    var contractList = await GetTauContractListAsync(tauConnectionString).ConfigureAwait(false);

    var maintenanceDbContext = serviceProvider.GetRequiredService<MaintenanceDbContext>();
    var investorsDbContext = serviceProvider.GetRequiredService<InvestorsDbContext>();

    var docType = await maintenanceDbContext.DocumentTypes
      .FirstOrDefaultAsync(documentType => documentType.DocumentTypeName == TaxCertificateDocTypeName, cancellationToken)
      .ConfigureAwait(false);

    if (docType == null)
    {
      await WriteLogAsync($"DocumentType '{TaxCertificateDocTypeName}' not found in database. Skipping run.").ConfigureAwait(false);
      return;
    }

    int imported = 0;
    int skipped = 0;

    foreach (var file in pdfFiles)
    {
      try
      {
        var contractNo = ExtractContractNumber(Path.GetFileNameWithoutExtension(file));

        if (contractNo == null)
        {
          skipped++;
          continue;
        }

        var contract = contractList.FirstOrDefault(tauContract => tauContract.ContractNo == contractNo);

        if (contract == null)
        {
          await WriteLogAsync($"No TAU contract match for file '{Path.GetFileName(file)}' (contract={contractNo}).").ConfigureAwait(false);
          skipped++;
          continue;
        }

        var investor = await investorsDbContext.Investors
          .FirstOrDefaultAsync(inv => inv.IDNumber == contract.IdNo, cancellationToken)
          .ConfigureAwait(false);

        if (investor == null)
        {
          await WriteLogAsync($"Investor not found for IDNo={contract.IdNo} (file={Path.GetFileName(file)}).").ConfigureAwait(false);
          skipped++;
          continue;
        }

        var fileBytes = await File.ReadAllBytesAsync(file, cancellationToken).ConfigureAwait(false);
        var fileName = Path.GetFileName(file);

        var document = new Document
        {
          DocumentName = fileName,
          ContentType = System.Net.Mime.MediaTypeNames.Application.Pdf,
          FileContent = fileBytes,
          FileSize = fileBytes.Length,
        };

        maintenanceDbContext.Documents.Add(document);
        await maintenanceDbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var investorDocument = new InvestorDocument
        {
          InvestorId = investor.InvestorId,
          DocumentId = document.DocumentId,
          DocumentTypeId = docType.DocumentTypeId,
          DocumentName = fileName,
          PortfolioTypeId = contract.PortfolioTypeId,
        };

        investorsDbContext.InvestorDocuments.Add(investorDocument);
        await investorsDbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        File.Move(file, Path.Combine(archivePath, fileName), overwrite: true);
        imported++;
      }
      catch (Exception ex)
      {
        await WriteLogAsync($"Error importing '{Path.GetFileName(file)}': {ex.Message}").ConfigureAwait(false);
        skipped++;
      }
    }

    await WriteLogAsync($"Import complete: {imported} imported, {skipped} skipped.").ConfigureAwait(false);
  }

  private static string? ExtractContractNumber(string fileNameWithoutExtension)
  {
    var parts = fileNameWithoutExtension.Split('_');
    return parts.Length >= 2 ? parts[1] : null;
  }

  private static async Task<List<TauContractRecord>> GetTauContractListAsync(string connectionString)
  {
    var results = new List<TauContractRecord>();

    using var connection = new SqlConnection(connectionString);
    await connection.OpenAsync().ConfigureAwait(false);

    using var command = new SqlCommand("GetProcs.getInvestorContractList", connection)
    {
      CommandType = CommandType.StoredProcedure,
      CommandTimeout = 120,
    };

    using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);

    while (await reader.ReadAsync().ConfigureAwait(false))
    {
      results.Add(new TauContractRecord
      {
        IdNo = reader["IDNo"]?.ToString(),
        ContractNo = reader["ContractNo"]?.ToString(),
        PortfolioTypeId = reader["PortfolioTypeID"] is int pid ? pid : null,
      });
    }

    return results;
  }

  /// <summary>Represents a row from the TAU contract list stored procedure.</summary>
  private sealed class TauContractRecord
  {
    /// <summary>Gets or sets the investor ID number.</summary>
    public string? IdNo { get; set; }

    /// <summary>Gets or sets the contract number.</summary>
    public string? ContractNo { get; set; }

    /// <summary>Gets or sets the portfolio type ID.</summary>
    public int? PortfolioTypeId { get; set; }
  }
}
