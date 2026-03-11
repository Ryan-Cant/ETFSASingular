namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for Language entity.
/// </summary>
public class LanguageLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="LanguageLookup"/> class.
  /// </summary>
  public LanguageLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="LanguageLookup"/> class.
  /// </summary>
  /// <param name="language">The language entity.</param>
  public LanguageLookup(Language language)
  {
    LanguageId = language.LanguageId;
    LanguageName = language.LanguageName;
    CultureCode = language.CultureCode;
  }

  /// <summary>
  /// Gets or sets the language ID.
  /// </summary>
  public int LanguageId { get; set; }

  /// <summary>
  /// Gets or sets the language name.
  /// </summary>
  [Display(Name = "Language")]
  public string LanguageName { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the culture code.
  /// </summary>
  [Display(Name = "Culture Code")]
  public string CultureCode { get; set; } = string.Empty;
}
