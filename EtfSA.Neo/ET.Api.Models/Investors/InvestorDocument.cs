namespace ET.Api.Models.Investors
{
  using System;

  public class InvestorDocument : APIModelBase
  {
    public Guid Guid { get; set; }

    /// <summary>
    /// "Unique identifier to identify a Document
    /// </summary>
    public int DocumentID { get; set; }

    /// <summary>
    /// Unique identifier to identify a Document Type
    /// </summary>
    public int DocumentTypeID { get; set; }

    /// <summary>
    /// The name of the document
    /// </summary>
    public string DocumentName { get; set; }

    /// <summary>
    /// Unique identifier to identify a Portfolio Type
    /// </summary>
    public int PortfolioTypeID { get; set; }
  }
}