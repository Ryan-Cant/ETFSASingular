namespace ET.Api
{
  using System;
  using System.Data;
  using System.Linq;
  using System.Net;
  using System.Web;

  public class AuthorisationFilter : System.Web.Http.AuthorizeAttribute
  {
    public override void OnAuthorization(System.Web.Http.Controllers.HttpActionContext actionContext)
    {
      if (actionContext.ActionDescriptor.GetCustomAttributes<System.Web.Http.AllowAnonymousAttribute>().Count == 0)
      {
        if (HttpContext.Current.User == null)
        {
          throw new HttpException((int)HttpStatusCode.Unauthorized, "'AuthToken' Header missing.");
        }
      }

      base.OnAuthorization(actionContext);
    }
  }
}