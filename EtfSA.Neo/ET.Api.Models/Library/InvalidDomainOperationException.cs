namespace ET.Api.Models
{
  using System;
  using System.Collections.Generic;
  using System.Text;

  public class InvalidDomainOperationException : Exception
  {
    public InvalidDomainOperationException(string message)
      : base(message)
    {

    }
  }
}