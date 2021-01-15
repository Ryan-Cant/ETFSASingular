namespace ET.Api.Models
{
  using System;

  public class Document_OLD : APIModelBase
  {
    /// <summary>
    /// Unique Document Identifier.
    /// </summary>
    public Guid Guid { get; set; }

    /// <summary>
    /// Unique ID used to identify the Document in the etfSA DB.
    /// </summary>
    public int DocumentID { get; set; }

    /// <summary>
    /// Actual Document as a Byte array.
    /// </summary>
    public byte[] Document { get; set; }
  }
}