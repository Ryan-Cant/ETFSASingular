namespace EtfSA.Integrations.Models.Queries;

using System;
using System.Linq.Expressions;
using EtfSA.Integrations.Models.Models;

/// <summary>
/// Criteria for filtering Hyphen verification records.
/// </summary>
public class HyphenVerificationCriteria
{
  /// <summary>
  /// Gets or sets the investor bank detail ID to filter by.
  /// </summary>
  public int? InvestorBankDetailId { get; set; }

  /// <summary>
  /// Gets or sets whether to filter by request sent status (RequestSentDateTime != null).
  /// </summary>
  public bool? RequestSent { get; set; }

  /// <summary>
  /// Gets or sets whether to filter by response received status (ResponseDateTime != null).
  /// </summary>
  public bool? ResponseReceived { get; set; }

  /// <summary>
  /// Returns an expression that matches Hyphen verifications based on the criteria.
  /// </summary>
  /// <returns>The filter expression.</returns>
  public Expression<Func<HyphenVerification, bool>> MatchesCriteria()
  {
    return verification =>
      (this.InvestorBankDetailId == null
        || verification.InvestorBankDetailId == this.InvestorBankDetailId)
      && (this.RequestSent == null
        || (this.RequestSent.Value && verification.RequestSentDateTime != null)
        || (!this.RequestSent.Value && verification.RequestSentDateTime == null))
      && (this.ResponseReceived == null
        || (this.ResponseReceived.Value && verification.ResponseDateTime != null)
        || (!this.ResponseReceived.Value && verification.ResponseDateTime == null));
  }
}
