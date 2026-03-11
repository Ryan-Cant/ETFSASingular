namespace EtfSA.Reporting.App.Services;

using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EtfSA.Reporting.App.Infrastructure;
using EtfSA.Reporting.App.Reports.DebitOrderMandate;
using EtfSA.Reporting.Contracts.Services;
using Neo.Reporting.Pdf.Options;

/// <summary>
/// Generates password-protected debit order mandate PDF documents.
/// Uses the <see cref="DebitOrderMandateBuilder"/> for data and <see cref="IronPdfChromeRenderer"/> for PDF rendering.
/// </summary>
public class DebitOrderMandateService(
  DebitOrderMandateBuilder builder) : IDebitOrderMandateService
{
  /// <inheritdoc />
  public async Task<(byte[] PdfBytes, string Password)> GenerateMandatePdfAsync(
    string contractNo,
    string selfLink,
    int investorId,
    CancellationToken cancellationToken = default)
  {
    var criteria = new DebitOrderMandateCriteria
    {
      ContractNo = contractNo,
      SelfLink = selfLink,
      InvestorId = investorId,
    };

    DebitOrderMandateModel model = await builder
      .BuildModelAsync(criteria)
      .ConfigureAwait(false);

    string html = RenderMandateHtml(model);
    byte[] pdfBytes = RenderPdf(html, model.IdNumber);

    return (pdfBytes, model.IdNumber);
  }

  private static byte[] RenderPdf(string html, string password)
  {
    var renderer = new IronPdfChromeRenderer();
    PdfReportOptions options = renderer.CreateOptions();
    options.Margins.Top = 10;
    options.Margins.Bottom = 10;
    options.Margins.Left = 10;
    options.Margins.Right = 10;

    if (!string.IsNullOrWhiteSpace(password))
    {
      options.DocumentOptions.Password = password;
    }

    using Stream pdfStream = renderer.CreatePdf(html, options);
    using var memoryStream = new MemoryStream();
    pdfStream.CopyTo(memoryStream);
    return memoryStream.ToArray();
  }

  private static string RenderMandateHtml(DebitOrderMandateModel model)
  {
    string debitOrderRows = string.Join(
      Environment.NewLine,
      model.DebitOrders.Select(item =>
        $"""
            <tr>
              <td>{Esc(item.DebitOrderDate)}</td>
              <td>{Esc(item.CollectionFrequency)}</td>
              <td style="text-align:right;">R {item.Amount:N2}</td>
              <td>{Esc(item.Instrument)}</td>
              <td>{Esc(item.OtpTimestamp ?? string.Empty)}</td>
            </tr>
        """));

    return $$"""
      <!DOCTYPE html>
      <html>
      <head>
        <meta charset="utf-8" />
        <style>
          body { font-family: Arial, Helvetica, sans-serif; font-size: 12px; color: #333; margin: 20px; }
          h1 { font-size: 18px; color: #1a5276; border-bottom: 2px solid #1a5276; padding-bottom: 8px; }
          h2 { font-size: 14px; color: #1a5276; margin-top: 24px; }
          table { width: 100%; border-collapse: collapse; margin-top: 12px; }
          th { background: #1a5276; color: white; padding: 8px 12px; text-align: left; font-size: 11px; }
          td { padding: 6px 12px; border-bottom: 1px solid #ddd; font-size: 11px; }
          tr:nth-child(even) td { background: #f8f9fa; }
          .info-table td { border-bottom: none; padding: 4px 12px; }
          .info-label { font-weight: bold; width: 180px; color: #555; }
          .footer { margin-top: 40px; font-size: 10px; color: #777; border-top: 1px solid #ddd; padding-top: 8px; }
        </style>
      </head>
      <body>
        <h1>ETFSA — Debit Order Mandate</h1>

        <h2>Investor Details</h2>
        <table class="info-table">
          <tr><td class="info-label">Name</td><td>{{Esc(model.InvestorFullName)}}</td></tr>
          <tr><td class="info-label">Address</td><td>{{Esc(model.Address)}}</td></tr>
          <tr><td class="info-label">Bank Details</td><td>{{Esc(model.BankDetails)}}</td></tr>
        </table>

        <h2>Debit Order Details</h2>
        <table>
          <thead>
            <tr>
              <th>Debit Order Date</th>
              <th>Frequency</th>
              <th style="text-align:right;">Amount</th>
              <th>Instrument</th>
              <th>OTP Timestamp</th>
            </tr>
          </thead>
          <tbody>
            {{debitOrderRows}}
          </tbody>
        </table>

        <div class="footer">
          Generated on {{model.GeneratedDate:yyyy-MM-dd HH:mm}} UTC. This document is password-protected.
        </div>
      </body>
      </html>
      """;
  }

  private static string Esc(string value)
  {
    return System.Net.WebUtility.HtmlEncode(value);
  }
}
