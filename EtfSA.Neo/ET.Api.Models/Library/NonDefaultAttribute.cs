namespace ET.Api.Models
{
  using System;
  using System.Collections.Generic;
  using System.ComponentModel.DataAnnotations;
  using System.Text;

  public class NonDefaultAttribute : ValidationAttribute
  {

    /// <inheritdoc />
    public override bool IsValid(object value)
    {
      return value != default;
    }

    /// <inheritdoc />
    public override string FormatErrorMessage(string name)
    {
      return $"{name} cannot have a default value";
    }
  }
}
