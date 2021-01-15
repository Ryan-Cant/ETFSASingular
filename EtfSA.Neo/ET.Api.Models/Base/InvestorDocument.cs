namespace ET.Api.Models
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
  }
}