using System.Net.Http;
using System.Web;
using System.Web.Http;

namespace ET.Api
{
  public class ExceptionFilter : System.Web.Http.Filters.ExceptionFilterAttribute
  {
    public override void OnException(System.Web.Http.Filters.HttpActionExecutedContext actionExecutedContext)
    {
      base.OnException(actionExecutedContext);

      string ErrorPagePath = actionExecutedContext.Request.RequestUri.ToString();
      int ErrorID = Singular.Web.WebError.LogError(actionExecutedContext.Exception, actionExecutedContext.Request.Method.ToString() +
                  " " + ErrorPagePath.Substring(ErrorPagePath.LastIndexOf("/") + 1), Singular.Debug.RecurseExceptionMessage(actionExecutedContext.Exception));
      if (actionExecutedContext.Exception is HttpException)
      {
        actionExecutedContext.Exception = new HttpResponseException(new HttpResponseMessage((System.Net.HttpStatusCode)((HttpException)actionExecutedContext.Exception).GetHttpCode())
                                                    {
                                                      Content = new StringContent(Models.Helpers.Serialize(Singular.Debug.RecurseExceptionMessage(actionExecutedContext.Exception) + " ErrorID: " + ErrorID))
                                                    });
      }
      else
      {
        actionExecutedContext.Exception = new HttpResponseException(new HttpResponseMessage((System.Net.HttpStatusCode)500)
                                                    {
                                                      Content = new StringContent("An unhandled error occurred. ErrorID: (" + ErrorID + ") : " + Singular.Debug.RecurseExceptionMessage(actionExecutedContext.Exception))
                                                    });
      }
    }
  }
}