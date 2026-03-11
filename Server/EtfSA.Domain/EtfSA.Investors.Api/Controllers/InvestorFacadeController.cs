namespace EtfSA.Investors.Api.Controllers;

using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Core.Models.Dtos;
using EtfSA.Investors.Contracts.Dtos;
using EtfSA.Investors.Contracts.Services;
using EtfSA.Investors.Models.Models;

/// <summary>
/// Investor-facing endpoints matching the React InvestorApiClient routes.
/// </summary>
[Route("api/investor")]
[ApiController]
[Authorize]
public class InvestorFacadeController(
  IInvestorQueryService investorQueryService,
  IInvestorCommandService investorCommandService,
  IInvestorUpdateOrchestrationService updateOrchestrationService,
  IOtpWorkflowService otpWorkflowService,
  IIdValidationService idValidationService) : ControllerBase
{
  /// <summary>
  /// Gets an investor by ID with all related data.
  /// </summary>
  [HttpGet("GetInvestor/{investorId}")]
  public async Task<IActionResult> GetInvestor(int investorId)
  {
    var investor = await investorQueryService.GetInvestorAsync(investorId).ConfigureAwait(false);
    if (investor == null)
    {
      return NotFound();
    }

    return Ok(investor);
  }

  /// <summary>
  /// Updates an investor.
  /// </summary>
  [HttpPut("PutInvestor")]
  public async Task<ActionResult<ApiResponse>> PutInvestor([FromBody] Investor model)
  {
    var result = await investorCommandService.SaveInvestorAsync(model).ConfigureAwait(false);
    return Ok(result != null ? ApiResponse.Ok() : ApiResponse.Fail("Failed to save investor."));
  }

  /// <summary>
  /// Gets investor address details.
  /// </summary>
  [HttpGet("get-investor-address-details")]
  public async Task<IActionResult> GetInvestorAddressDetails([FromQuery] int investorId)
  {
    var investor = await investorQueryService.GetInvestorAsync(investorId).ConfigureAwait(false);
    if (investor == null)
    {
      return NotFound();
    }

    var result = new InvestorAddressDetailDto
    {
      CountryId = investor.CountryId,
      ProvinceId = investor.ProvinceId,
      AddressLine1 = investor.AddressLine1,
      AddressLine2 = investor.AddressLine2,
      City = investor.City,
      PostalCode = investor.PostalCode,
    };

    return Ok(result);
  }

  /// <summary>
  /// Updates investor address details with optional proof of address document.
  /// </summary>
  [HttpPut("address-details")]
  public async Task<IActionResult> UpdateAddressDetails([FromBody] UpdateAddressCommand command)
  {
    await updateOrchestrationService.UpdateAddressDetailsAsync(command).ConfigureAwait(false);
    return Ok();
  }

  /// <summary>
  /// Updates investor bank details.
  /// </summary>
  [HttpPut("bank-details")]
  public async Task<IActionResult> UpdateBankDetails([FromBody] List<InvestorBankDetail> bankDetails)
  {
    foreach (var bankDetail in bankDetails)
    {
      await investorCommandService.SaveBankDetailAsync(bankDetail).ConfigureAwait(false);
    }

    return Ok();
  }

  /// <summary>
  /// Updates investor tax details with optional tax document and foreign taxes.
  /// </summary>
  [HttpPut("tax-details")]
  public async Task<IActionResult> UpdateTaxDetails([FromBody] InvestorTaxDetailCommand command)
  {
    await updateOrchestrationService.UpdateTaxDetailsAsync(command).ConfigureAwait(false);
    return Ok();
  }

  /// <summary>
  /// Updates investor identity document.
  /// </summary>
  [HttpPost("investor-identity")]
  public async Task<IActionResult> UpdateIdentity([FromBody] UpdateIdentityCommand command)
  {
    await updateOrchestrationService.UpdateIdentityAsync(command).ConfigureAwait(false);
    return Ok();
  }

  /// <summary>
  /// Sends a split OTP for cell number change.
  /// </summary>
  [HttpPost("ChangeCellNo")]
  public async Task<ActionResult<ApiResponse>> ChangeCellNo(
    [FromQuery] string CellNo,
    [FromQuery] int investorId)
  {
    var result = await otpWorkflowService
      .SendChangeCellNoOtpAsync(investorId, CellNo)
      .ConfigureAwait(false);
    return Ok(result);
  }

  /// <summary>
  /// Verifies the split OTP and updates the cell number.
  /// </summary>
  [HttpPost("VerifyCellNo/{investorId}")]
  public async Task<ActionResult<ApiResponse>> VerifyCellNo(
    int investorId,
    [FromQuery] string OTP)
  {
    var result = await otpWorkflowService
      .VerifyChangeCellNoOtpAsync(investorId, OTP)
      .ConfigureAwait(false);
    return Ok(result);
  }

  /// <summary>
  /// Begins OTP method change by sending OTP to current cell.
  /// </summary>
  [HttpPost("begin-change-otp-method/{communicationPreferenceTypeID}/{investorId}")]
  public async Task<ActionResult<ApiResponse>> BeginChangeOtpMethod(
    int communicationPreferenceTypeID,
    int investorId)
  {
    var result = await otpWorkflowService
      .BeginChangeOtpMethodAsync(investorId, communicationPreferenceTypeID)
      .ConfigureAwait(false);
    return Ok(result);
  }

  /// <summary>
  /// Completes OTP method change after OTP verification.
  /// </summary>
  [HttpPost("end-change-otp-method/{investorId}")]
  public async Task<ActionResult<string>> EndChangeOtpMethod(
    int investorId,
    [FromBody] string otp)
  {
    var result = await otpWorkflowService
      .EndChangeOtpMethodAsync(investorId, otp)
      .ConfigureAwait(false);
    return Ok(result);
  }

  /// <summary>
  /// Validates a South African ID number.
  /// </summary>
  [HttpPost("verify-idno")]
  public async Task<ActionResult<IdCheckResultResponse>> VerifyIdNo(
    [FromQuery] int investorId,
    [FromQuery] string idNo)
  {
    var result = await idValidationService
      .ValidateIdNumberAsync(investorId, idNo)
      .ConfigureAwait(false);
    return Ok(result);
  }

  /// <summary>
  /// Marks investor as ready to invest.
  /// </summary>
  [HttpPost("PutReadyToInvest")]
  public async Task<ActionResult<ApiResponse>> PutReadyToInvest(
    [FromQuery] int investorId)
  {
    var success = await updateOrchestrationService
      .MarkReadyToInvestAsync(investorId)
      .ConfigureAwait(false);
    return Ok(success ? ApiResponse.Ok() : ApiResponse.Fail("Investor is not eligible for ready to invest status."));
  }

  /// <summary>
  /// Gets investor OTP details (email, cell, OTP method).
  /// </summary>
  [HttpGet("GetInvestorOTPDetails/{investorId}")]
  public async Task<IActionResult> GetInvestorOTPDetails(int investorId)
  {
    var investor = await investorQueryService.GetInvestorAsync(investorId).ConfigureAwait(false);
    if (investor == null)
    {
      return NotFound();
    }

    var result = new InvestorOtpDetailsResponse
    {
      EmailAddress = investor.EmailAddress,
      CellNo = investor.CellphoneNo,
      OtpMethod = investor.OTPCommunicationPreferenceTypeID,
    };

    return Ok(result);
  }
}
