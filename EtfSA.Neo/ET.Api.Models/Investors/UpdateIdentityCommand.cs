namespace ET.Api.Models.Investors
{
  using System;
  using System.Collections.Generic;
  using System.ComponentModel.DataAnnotations;
  using System.Text;
  using ET.Api.Models.Enums;

  public class UpdateIdentityCommand
  {
    public int InvestorId { get; set; }

    [Required(AllowEmptyStrings = false)]
    [StringLength(13)]
    public string IdNo { get; set; }

    public Gender? Gender { get; set; }

    public DateTime BirthDate { get; set; } = new DateTime(1980, 01, 01);

    public IDType IDType { get; set; }

    public bool IdCardCombined { get; set; }

    public int? CountryId { get; set; }

    /// <summary>
    /// Gets or sets the id of the main identity document.
    /// </summary>
    [NonDefault]
    public int DocumentId { get; set; }

    /// <summary>
    /// Gets or sets the id of an additional document (e.g. back of id card).
    /// </summary>
    public int? AdditionalDocumentId { get; set; }

    /// <summary>
    /// Validates the command and throws <see cref="InvalidDomainOperationException"/> for missing or inconsistent identity data.
    /// </summary>
    public void AssertValid()
    {
      if (this.IDType == IDType.IDCard != (this.AdditionalDocumentId != null) && !this.IdCardCombined)
      {
        throw new InvalidDomainOperationException("Additional document required when id type is 'Id Card'.");
      }
      if (this.IDType == IDType.Passport && this.Gender == null)
      {
        throw new InvalidDomainOperationException("Gender is required.");
      }
      if (this.IDType == IDType.Passport && this.BirthDate == null)
      {
        throw new InvalidDomainOperationException("Birth Date is required.");
      }
    }
  }
}