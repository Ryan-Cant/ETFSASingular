namespace EtfSA.Reporting.App.Infrastructure;

using System;
using System.IO;
using IronPdf;
using IronPdf.Rendering;
using Neo.Reporting.Html;
using Neo.Reporting.Pdf;
using Neo.Reporting.Pdf.Options;

/// <summary>
/// PDF renderer using the modern IronPdf Chrome-based engine.
/// Adapted from Neo.Reporting.IronPdf2022 (package not published to NuGet).
/// </summary>
public class IronPdfChromeRenderer : IPdfRenderer
{
  /// <inheritdoc/>
  public PdfReportOptions CreateOptions()
  {
    return new PdfReportOptions()
    {
      CssMediaType = PdfReportEnums.PdfCssMediaType.Print,
      DocumentOptions =
      {
        RenderDelayType = RenderDelayType.PageLoad,
        ViewPortWidth = null,
      },
      Headers =
      {
        Height = null,
      },
      Footers =
      {
        Height = null,
      },
    };
  }

  /// <inheritdoc/>
  public Stream CreatePdf(string reportHtml, PdfReportOptions pdfReportOptions)
  {
    ArgumentNullException.ThrowIfNull(pdfReportOptions);

    var renderOptions = new ChromePdfRenderOptions();
    (renderOptions.MarginLeft, renderOptions.MarginRight, renderOptions.MarginTop, renderOptions.MarginBottom) =
      (pdfReportOptions.Margins.Left, pdfReportOptions.Margins.Right, pdfReportOptions.Margins.Top, pdfReportOptions.Margins.Bottom);

    renderOptions.UseMarginsOnHeaderAndFooter = UseMargins.LeftAndRight;

    var headerHtml = string.Empty;
    var footerHtml = string.Empty;

    if (pdfReportOptions.Headers.HeaderType == PdfHeaderType.SourceHtml || pdfReportOptions.Footers.FooterType == PdfFooterType.SourceHtml)
    {
      var parser = new DocumentParser(reportHtml);

      if (pdfReportOptions.Headers.HeaderType == PdfHeaderType.SourceHtml)
      {
        headerHtml = parser.RemoveElementByQuery("div.report-page-header");
      }

      if (pdfReportOptions.Footers.FooterType == PdfFooterType.SourceHtml)
      {
        footerHtml = parser.RemoveElementByQuery("div.report-page-footer");
      }

      reportHtml = parser.GetDocumentHtml();
    }

    if (pdfReportOptions.Headers.HeaderType == PdfHeaderType.HeaderOptionsHtmlFragment)
    {
      headerHtml = pdfReportOptions.Headers.HtmlFragment;
    }

    if (pdfReportOptions.Footers.FooterType == PdfFooterType.FooterOptionsHtmlFragment)
    {
      footerHtml = pdfReportOptions.Footers.HtmlFragment;
    }

    if (!string.IsNullOrEmpty(headerHtml))
    {
      renderOptions.HtmlHeader = new HtmlHeaderFooter()
      {
        HtmlFragment = headerHtml,
        LoadStylesAndCSSFromMainHtmlDocument = true,
        MaxHeight = pdfReportOptions.Headers.Height,
      };
    }

    if (!string.IsNullOrEmpty(footerHtml))
    {
      renderOptions.HtmlFooter = new HtmlHeaderFooter()
      {
        HtmlFragment = footerHtml,
        LoadStylesAndCSSFromMainHtmlDocument = true,
        MaxHeight = pdfReportOptions.Footers.Height,
      };
    }

    renderOptions.PaperSize = GetPaperSize(pdfReportOptions.PaperOptions.PaperSize);
    renderOptions.PaperOrientation = GetPaperOrientation(pdfReportOptions.PaperOptions.PaperOrientation);
    renderOptions.CssMediaType = GetCssMediaType(pdfReportOptions.CssMediaType);
    renderOptions.Zoom = pdfReportOptions.DocumentOptions.Zoom;

    if (pdfReportOptions.DocumentOptions.ViewPortWidth != null)
    {
      renderOptions.ViewPortWidth = pdfReportOptions.DocumentOptions.ViewPortWidth.Value;
    }

    if (pdfReportOptions.DocumentOptions.RenderTimeout != null)
    {
      renderOptions.Timeout = pdfReportOptions.DocumentOptions.RenderTimeout.Value;
    }

    renderOptions.EnableJavaScript = pdfReportOptions.DocumentOptions.EnableJavaScript;

    switch (pdfReportOptions.DocumentOptions.RenderDelayType)
    {
      case RenderDelayType.PageLoad:
        renderOptions.WaitFor.PageLoad();
        break;
      case RenderDelayType.JavascriptCallback:
        renderOptions.WaitFor.JavaScript(pdfReportOptions.DocumentOptions.RenderDelay);
        break;
      case RenderDelayType.FixedTime:
      default:
        renderOptions.WaitFor.RenderDelay(pdfReportOptions.DocumentOptions.RenderDelay);
        break;
    }

    var renderer = new ChromePdfRenderer()
    {
      RenderingOptions = renderOptions,
    };

    pdfReportOptions.ConfigureRenderer?.Invoke(renderer, renderOptions);

    var pdfDocument = renderer.RenderHtmlAsPdf(reportHtml);

    if (!string.IsNullOrWhiteSpace(pdfReportOptions.DocumentOptions.Password))
    {
      pdfDocument.Password = pdfReportOptions.DocumentOptions.Password;
    }

    return pdfDocument.Stream;
  }

  private static PdfPaperSize GetPaperSize(PdfReportEnums.PdfPaperSize paperSize)
  {
    return (PdfPaperSize)paperSize;
  }

  private static PdfPaperOrientation GetPaperOrientation(PdfReportEnums.PdfPaperOrientation paperOrientation)
  {
    return (PdfPaperOrientation)paperOrientation;
  }

  private static PdfCssMediaType GetCssMediaType(PdfReportEnums.PdfCssMediaType cssMediaType)
  {
    return (PdfCssMediaType)cssMediaType;
  }
}
