namespace ET.Api.Models.Catalogue
{
  public class Language : APIModelBase
  {
    /// <summary>
    /// Unique identifier used to identify a Language
    /// </summary>
    public int LanguageID { get; set; }

    /// <summary>
    /// The name of the language
    /// </summary>
    public string LanguageName { get; set; }
  }
}