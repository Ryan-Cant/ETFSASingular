using System;
using ET.Api.Authorisation;
using Microsoft.AspNetCore.Mvc;

namespace ET.Api
{
  [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
  public class AuthorizeXSignature256Attribute : TypeFilterAttribute
  {
    public AuthorizeXSignature256Attribute() : base(typeof(AuthorizeXSignature256Filter))
    {
    }
  }
}