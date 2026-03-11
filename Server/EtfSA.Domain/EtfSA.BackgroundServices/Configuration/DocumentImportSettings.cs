namespace EtfSA.BackgroundServices.Configuration;

/// <summary>
/// Configuration settings for the investor document import process.
/// </summary>
public class DocumentImportSettings
{
  /// <summary>
  /// Gets or sets the folder path to scan for incoming PDF documents.
  /// The archive folder is derived by replacing "Incoming" with "Archive" in this path.
  /// </summary>
  public string ImportFolderPath { get; set; } = string.Empty;
}
