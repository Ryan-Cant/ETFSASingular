namespace ET.Api
{
  public class ActionFilter : System.Web.Http.Filters.ActionFilterAttribute
  {
    public override void OnActionExecuting(System.Web.Http.Controllers.HttpActionContext actionContext)
    {
      base.OnActionExecuting(actionContext);
      LogEvent(actionContext.Request.RequestUri.ToString(), actionContext.Request.Method.ToString(), actionContext.ActionDescriptor.ActionName);
    }

    public static void LogEvent(string RequestUrl, string Method, string OtherData) // As Integer
    {
      var UserID = default(int?);
      if (Singular.Security.Security.CurrentIdentity != null)
      {
        UserID = Singular.Security.Security.CurrentIdentity.UserID;
      }

      var cProc = new Singular.CommandProc("[CmdProcs].[cmdInsAPIEvent]");
      cProc.Parameters.AddWithValue("@UserID", UserID);
      cProc.Parameters.AddWithValue("@RequestUrl", RequestUrl);
      cProc.Parameters.AddWithValue("@Method", Method);
      cProc.Parameters.AddWithValue("@OtherData", OtherData);
      cProc.Execute();
    }
  }
}