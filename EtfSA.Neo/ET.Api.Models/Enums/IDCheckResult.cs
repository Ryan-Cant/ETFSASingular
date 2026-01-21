namespace ET.Api.Models.Enums
{
  /// <summary>
  /// Represents the outcome of validating a user's ID number
  /// </summary>
  public enum IDCheckResult
  {
    Ok = 1,
    InvalidIDNumber = 2,
    IdAlreadyExists = 3
  }
}
