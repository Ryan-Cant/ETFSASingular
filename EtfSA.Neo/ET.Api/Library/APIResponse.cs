namespace ET.Api
{
  using System;
  using System.Collections.Generic;

  public class APIResponse
  {
    public bool Success { get; set; }
    public Guid GUID { get; set; }
    public string ObjectType { get; set; }
    public List<APIValidationMessage> APIValidationMessageList { get; set; }
    public string AdditionalData { get; set; }
  }
}