namespace EtfSA.Integrations.Api.Controllers;

using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using EtfSA.Integrations.Contracts.Dtos.Kycdd;
using EtfSA.Integrations.Contracts.Services;

/// <summary>
/// KYCDD webhook endpoints for investor registration callbacks.
/// Both endpoints are anonymous (webhooks from external KYCDD system).
/// HMAC-SHA256 signature validation is performed on the request body.
/// </summary>
[Route("api/kycdd")]
[ApiController]
[AllowAnonymous]
public class KycddWebhookController(
  IKycddWebhookOrchestrationService orchestrationService,
  IConfiguration configuration,
  ILogger<KycddWebhookController> logger) : ControllerBase
{
  /// <summary>
  /// Processes a KYCDD individual investor webhook.
  /// </summary>
  [HttpPost("update-investor")]
  public async Task<IActionResult> UpdateInvestorIndividual()
  {
    // Step 1: Read raw body and validate HMAC.
    byte[] bodyBytes = await ReadRequestBodyAsync().ConfigureAwait(false);
    ValidateHmac(bodyBytes);

    // Step 2: Deserialize the payload.
    var payload = JsonSerializer.Deserialize<KycddInvestorPayload>(bodyBytes)
      ?? throw new InvalidOperationException("Failed to deserialize KYCDD investor payload.");

    if (string.IsNullOrEmpty(payload.ClientId))
    {
      return BadRequest("ClientID is required.");
    }

    try
    {
      await orchestrationService.ProcessInvestorIndividualAsync(payload).ConfigureAwait(false);
      return Ok(new { Success = true });
    }
    catch (InvalidOperationException ex)
    {
      logger.LogWarning(ex, "KYCDD individual webhook failed for ClientID {ClientId}", payload.ClientId);
      return BadRequest(ex.Message);
    }
    catch (Exception ex)
    {
      logger.LogError(ex, "KYCDD individual webhook error for ClientID {ClientId}", payload.ClientId);
      return StatusCode(StatusCodes.Status500InternalServerError, "Internal processing error.");
    }
  }

  /// <summary>
  /// Processes a KYCDD legal entity webhook.
  /// </summary>
  [HttpPost("update-investor-legal-entity")]
  public async Task<IActionResult> UpdateInvestorLegalEntity()
  {
    byte[] bodyBytes = await ReadRequestBodyAsync().ConfigureAwait(false);
    ValidateHmac(bodyBytes);

    var payload = JsonSerializer.Deserialize<KycddLegalEntityPayload>(bodyBytes)
      ?? throw new InvalidOperationException("Failed to deserialize KYCDD legal entity payload.");

    if (string.IsNullOrEmpty(payload.ClientId))
    {
      return BadRequest("ClientID is required.");
    }

    try
    {
      await orchestrationService.ProcessLegalEntityAsync(payload).ConfigureAwait(false);
      return Ok(new { Success = true });
    }
    catch (InvalidOperationException ex)
    {
      logger.LogWarning(ex, "KYCDD legal entity webhook failed for ClientID {ClientId}", payload.ClientId);
      return BadRequest(ex.Message);
    }
    catch (Exception ex)
    {
      logger.LogError(ex, "KYCDD legal entity webhook error for ClientID {ClientId}", payload.ClientId);
      return StatusCode(StatusCodes.Status500InternalServerError, "Internal processing error.");
    }
  }

  private async Task<byte[]> ReadRequestBodyAsync()
  {
    Request.EnableBuffering();
    using var ms = new MemoryStream();
    await Request.Body.CopyToAsync(ms).ConfigureAwait(false);
    Request.Body.Position = 0;
    return ms.ToArray();
  }

  private void ValidateHmac(byte[] bodyBytes)
  {
    string? signatureHeader = Request.Headers["X-Signature-SHA256"];
    if (string.IsNullOrEmpty(signatureHeader))
    {
      throw new UnauthorizedAccessException("Missing X-Signature-SHA256 header.");
    }

    string? secret = configuration["KYCDDWebhookSigningKey"];
    if (string.IsNullOrEmpty(secret))
    {
      logger.LogError("KYCDDWebhookSigningKey configuration is missing.");
      throw new InvalidOperationException("Webhook signing key not configured.");
    }

    string computed = ComputeHmacSha256(bodyBytes, secret);
    if (!string.Equals(computed, signatureHeader, StringComparison.OrdinalIgnoreCase))
    {
      throw new UnauthorizedAccessException("HMAC signature validation failed.");
    }
  }

  private static string ComputeHmacSha256(byte[] data, string secret)
  {
    byte[] keyBytes = Encoding.UTF8.GetBytes(secret);
    using var hmac = new HMACSHA256(keyBytes);
    byte[] hash = hmac.ComputeHash(data);
    return Convert.ToBase64String(hash);
  }
}
