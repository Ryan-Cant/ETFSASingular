namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for FAQ entity.
/// </summary>
public class FaqLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="FaqLookup"/> class.
  /// </summary>
  public FaqLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="FaqLookup"/> class.
  /// </summary>
  /// <param name="faq">The FAQ entity.</param>
  public FaqLookup(FAQ faq)
  {
    FaqId = faq.FaqId;
    Question = faq.Question;
    Answer = faq.Answer;
    DisplayOrder = faq.DisplayOrder;
    IsActive = faq.IsActive;
  }

  /// <summary>
  /// Gets or sets the FAQ ID.
  /// </summary>
  public int FaqId { get; set; }

  /// <summary>
  /// Gets or sets the question.
  /// </summary>
  [Display(Name = "Question")]
  public string Question { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the answer.
  /// </summary>
  [Display(Name = "Answer")]
  public string Answer { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the display order.
  /// </summary>
  [Display(Name = "Order")]
  public int DisplayOrder { get; set; }

  /// <summary>
  /// Gets or sets whether this FAQ is active.
  /// </summary>
  [Display(Name = "Active")]
  public bool IsActive { get; set; }
}
