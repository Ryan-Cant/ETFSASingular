namespace ET.Api.Models
{
  using System;
  using System.Collections.Generic;
  using System.ComponentModel.DataAnnotations;
  using System.Text;

  public class NonDefaultAttribute : ValidationAttribute
  {
    public override bool IsValid(object value)
    {
      return value != default;
    }

    public override string FormatErrorMessage(string name)
    {
      return $"{name} cannot have a default value";
    }
  }
}
