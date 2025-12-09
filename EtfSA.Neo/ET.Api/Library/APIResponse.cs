namespace ET.Api
{
  using System;
  using System.Collections.Generic;
  using System.Linq;
  using System.Net;
  using System.Web;

  public class APIResponse
  {
    public bool Success { get; set; }
    public Guid GUID { get; set; }
    public string ObjectType { get; set; }
    public List<APIValidationMessage> APIValidationMessageList { get; set; }
    public string AdditionalData { get; set; }

    /// <summary>
    /// Ensures the result is successfull.
    /// Throws a bad request http exception if not.
    /// </summary>
    public void Assert()
    {
      if (!this.Success)
      {
        var details = this.APIValidationMessageList.FirstOrDefault()?.Detail;

        throw new HttpException((int)HttpStatusCode.BadRequest, details ?? String.Empty);
      }
    }
  }
}