using System;
using System.Data;
using System.Linq;
using System.Net;
using System.Web;

namespace ET.Api
{
  public class AuthorisationFilter : ApiAuthFilter
  {
    public override Singular.Security.IPrincipal RefetchPrincipal(string UserName)
    {
      return Singular.Web.Security.WebPrinciple<ET.Lib.Security.ETIdentity>.Refetch(UserName, Singular.Web.Security.AuthType.HTTPHeader);
    }
  }

  public abstract class ApiAuthFilter : System.Web.Http.AuthorizeAttribute
  {
    public abstract Singular.Security.IPrincipal RefetchPrincipal(string UserName);

    public override void OnAuthorization(System.Web.Http.Controllers.HttpActionContext actionContext)
    {
      if (actionContext.ActionDescriptor.GetCustomAttributes<System.Web.Http.AllowAnonymousAttribute>().Count == 0)
      {
        if (actionContext.Request.Headers.Contains("Token"))
        {
          var AuthHeader = actionContext.Request.Headers.GetValues("Token");
          if (Singular.Misc.IsNullNothingOrEmpty(AuthHeader) || Singular.Misc.IsNullNothingOrEmpty(AuthHeader.ElementAtOrDefault(0)))
          {
            HttpContext.Current.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            throw new HttpException((int)HttpStatusCode.Unauthorized, "Token header is empty.");
          }
          else
          {
            string Param = AuthHeader.ElementAtOrDefault(0);
            Singular.Web.Security.Security.TokenInfo ti;

            try
            {
              ti = Singular.Web.Security.Security.GetTokenInfo(Param);
            }
            catch
            {
              throw new HttpException((int)HttpStatusCode.Unauthorized, "Invalid Token");
            }

            if (ti.ExpiryDate > DateTime.Now)
            {
              Singular.Security.IPrincipal SUser;
              SUser = Singular.Web.Security.Security.GetUser(ti.UserName);

              if (SUser is null)
              {
                SUser = RefetchPrincipal(ti.UserName);
              }

              if (!string.IsNullOrEmpty(Roles) && !SUser.IsInRole(Roles))
              {
                HttpContext.Current.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                throw new HttpException((int)HttpStatusCode.Unauthorized, "User role unauthorised");
              }
              else
              {
                HttpContext.Current.User = SUser;
                System.Threading.Thread.CurrentPrincipal = SUser;
              }
            }
            else
            {
              // actionContext.Response.StatusCode = Net.HttpStatusCode.Unauthorized
              throw new HttpException((int)HttpStatusCode.Unauthorized, "Authorisation Token has expired.");
              // HttpContext.Current.Response.StatusCode = Net.HttpStatusCode.Unauthorized
            }
          }
        }
        else
        {
          throw new HttpException((int)HttpStatusCode.Unauthorized, "Token Header missing.");
        }
      }

      base.OnAuthorization(actionContext);
    }
  }
}