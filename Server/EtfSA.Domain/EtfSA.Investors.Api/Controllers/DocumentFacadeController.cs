namespace EtfSA.Investors.Api.Controllers;

using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Investors.Contracts.Services;
using EtfSA.Investors.Models.Models;
using EtfSA.Maintenance.Contracts.Services;
using EtfSA.Maintenance.Models.Models;
using EtfSA.Reporting.Contracts.Services;

/// <summary>
/// Investor-facing document endpoints matching the React DocumentApiClient routes.
/// </summary>
[Route("api/Document")]
[ApiController]
[Authorize]
public class DocumentFacadeController(
  IInvestorQueryService investorQueryService,
  IInvestorCommandService investorCommandService,
  IMaintenanceQueryService maintenanceQueryService,
  IMaintenanceCommandService maintenanceCommandService,
  IDebitOrderMandateService debitOrderMandateService) : ControllerBase
{
  /// <summary>Cache duration for instrument provider images (180 days in seconds).</summary>
  private const int ProviderImageCacheDurationSeconds = 15552000;
  /// <summary>
  /// Gets an investor document by document type (latest).
  /// </summary>
  [HttpGet("investor-document")]
  public async Task<IActionResult> GetInvestorDocument(
    [FromQuery] int? documentType,
    [FromQuery] int? documentID,
    [FromQuery] string? ContractNo,
    [FromQuery] string? SelfLink,
    [FromQuery] int investorId)
  {
    // Debit order mandate PDF — generated via IronPdf with password protection.
    if (!string.IsNullOrEmpty(ContractNo) && !string.IsNullOrEmpty(SelfLink))
    {
      var (pdfBytes, _) = await debitOrderMandateService
        .GenerateMandatePdfAsync(ContractNo, SelfLink, investorId)
        .ConfigureAwait(false);

      return File(pdfBytes, "application/pdf", "DebitOrderMandate.pdf");
    }

    // By specific document ID
    if (documentID.HasValue)
    {
      return await this.GetDocumentByIdAsync(investorId, documentID.Value)
        .ConfigureAwait(false);
    }

    // By document type (latest)
    if (documentType.HasValue)
    {
      return await this.GetLatestDocumentByTypeAsync(investorId, documentType.Value)
        .ConfigureAwait(false);
    }

    return BadRequest("Either documentType or documentID must be provided.");
  }

  /// <summary>
  /// Uploads an investor document (multipart file upload).
  /// </summary>
  [HttpPost("investor-document")]
  public async Task<ActionResult<int>> UploadInvestorDocument([FromQuery] int investorId)
  {
    if (Request.Form.Files.Count == 0)
    {
      return BadRequest("No file uploaded.");
    }

    IFormFile file = Request.Form.Files[0];

    byte[] fileContent;
    using (var ms = new MemoryStream())
    {
      await file.CopyToAsync(ms).ConfigureAwait(false);
      fileContent = ms.ToArray();
    }

    // Create the Document blob in the Maintenance context.
    var document = new Document
    {
      DocumentName = file.FileName,
      ContentType = file.ContentType,
      FileContent = fileContent,
      FileSize = fileContent.Length,
    };

    var savedDoc = await maintenanceCommandService.SaveDocumentAsync(document)
      .ConfigureAwait(false);

    if (savedDoc == null)
    {
      return StatusCode(StatusCodes.Status500InternalServerError, "Failed to save document.");
    }

    // Create the InvestorDocument metadata in the Investors context.
    var investorDocument = new InvestorDocument
    {
      InvestorId = investorId,
      DocumentId = savedDoc.DocumentId,
      DocumentName = file.FileName,
    };

    await investorCommandService.SaveDocumentAsync(investorDocument)
      .ConfigureAwait(false);

    return Ok(savedDoc.DocumentId);
  }

  /// <summary>
  /// Gets a maintenance document by type ID (requires authentication).
  /// </summary>
  [HttpGet("maintenance-document")]
  public async Task<IActionResult> GetMaintenanceDocument(
    [FromQuery] int MaintenanceDocTypeID)
  {
    if (MaintenanceDocTypeID == 0)
    {
      return BadRequest("Missing maintenance doc type.");
    }

    return await this.GetMaintenanceDocumentFileAsync(MaintenanceDocTypeID)
      .ConfigureAwait(false);
  }

  /// <summary>
  /// Gets a public maintenance document by type ID (anonymous access).
  /// </summary>
  [HttpGet("public-maintenance-document")]
  [AllowAnonymous]
  public async Task<IActionResult> GetPublicMaintenanceDocument(
    [FromQuery] int MaintenanceDocTypeID)
  {
    if (MaintenanceDocTypeID == 0)
    {
      return BadRequest("Missing maintenance doc type.");
    }

    bool isPublic = await maintenanceQueryService
      .IsMaintenanceDocTypePublicAsync(MaintenanceDocTypeID)
      .ConfigureAwait(false);

    if (!isPublic)
    {
      return BadRequest("Invalid maintenance document type.");
    }

    return await this.GetMaintenanceDocumentFileAsync(MaintenanceDocTypeID)
      .ConfigureAwait(false);
  }

  /// <summary>
  /// Gets an instrument provider image (anonymous access, cached).
  /// </summary>
  [HttpGet("instrument-provider-image")]
  [AllowAnonymous]
  [ResponseCache(Duration = ProviderImageCacheDurationSeconds)]
  public async Task<IActionResult> GetInstrumentProviderImage(
    [FromQuery] int instrumentProviderId)
  {
    int? imageId = await maintenanceQueryService
      .GetInstrumentProviderImageIdAsync(instrumentProviderId)
      .ConfigureAwait(false);

    if (!imageId.HasValue)
    {
      return BadRequest("Instrument provider not found.");
    }

    var document = await maintenanceQueryService
      .GetDocumentByIdAsync(imageId.Value)
      .ConfigureAwait(false);

    if (document?.FileContent == null)
    {
      return NotFound("Provider image not found.");
    }

    string contentType = document.ContentType ?? "application/octet-stream";
    return File(document.FileContent, contentType);
  }

  private async Task<IActionResult> GetLatestDocumentByTypeAsync(int investorId, int documentTypeId)
  {
    var investorDoc = await investorQueryService
      .GetLatestInvestorDocumentByTypeAsync(investorId, documentTypeId)
      .ConfigureAwait(false);

    if (investorDoc?.DocumentId == null)
    {
      return NotFound("No document found for the specified type.");
    }

    return await this.ReturnDocumentFileAsync(investorDoc.DocumentId.Value, investorDoc.DocumentName)
      .ConfigureAwait(false);
  }

  private async Task<IActionResult> GetDocumentByIdAsync(int investorId, int documentId)
  {
    var investorDoc = await investorQueryService
      .GetInvestorDocumentByDocumentIdAsync(investorId, documentId)
      .ConfigureAwait(false);

    if (investorDoc?.DocumentId == null)
    {
      return NotFound("Document not found.");
    }

    return await this.ReturnDocumentFileAsync(investorDoc.DocumentId.Value, investorDoc.DocumentName)
      .ConfigureAwait(false);
  }

  private async Task<IActionResult> ReturnDocumentFileAsync(int documentId, string? documentName)
  {
    var document = await maintenanceQueryService
      .GetDocumentByIdAsync(documentId)
      .ConfigureAwait(false);

    if (document?.FileContent == null)
    {
      return NotFound("Document file content not found.");
    }

    string contentType = document.ContentType ?? "application/octet-stream";
    string fileName = documentName ?? document.DocumentName ?? "document";

    return File(document.FileContent, contentType, fileName);
  }

  private async Task<IActionResult> GetMaintenanceDocumentFileAsync(int maintenanceDocTypeId)
  {
    var maintDoc = await maintenanceQueryService
      .GetMaintenanceDocumentByTypeIdAsync(maintenanceDocTypeId)
      .ConfigureAwait(false);

    if (maintDoc?.DocumentId == null)
    {
      return NotFound($"Maintenance document not found for type {maintenanceDocTypeId}.");
    }

    var document = await maintenanceQueryService
      .GetDocumentByIdAsync(maintDoc.DocumentId.Value)
      .ConfigureAwait(false);

    if (document?.FileContent == null)
    {
      return NotFound($"Document file content not found for maintenance document type {maintenanceDocTypeId}.");
    }

    string contentType = document.ContentType ?? "application/octet-stream";
    string fileName = maintDoc.DocumentName ?? document.DocumentName ?? "document";

    return File(document.FileContent, contentType, fileName);
  }
}
