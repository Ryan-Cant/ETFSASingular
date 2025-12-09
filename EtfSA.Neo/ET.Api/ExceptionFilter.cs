namespace ET.Api
{
  using System.Diagnostics;
  using System.Net;
  using System.Net.Http;
  using System.Web;
  using System.Web.Http;

  public class ExceptionFilter : System.Web.Http.Filters.ExceptionFilterAttribute
  {
    public override void OnException(System.Web.Http.Filters.HttpActionExecutedContext actionExecutedContext)
    {
      base.OnException(actionExecutedContext);

      string ErrorPagePath = actionExecutedContext.Request.RequestUri.ToString();
      int ErrorID = Singular.Web.WebError.LogError(actionExecutedContext.Exception, actionExecutedContext.Request.Method.ToString() +
                  " " + ErrorPagePath.Substring(ErrorPagePath.LastIndexOf("/") + 1), Singular.Debug.RecurseExceptionMessage(actionExecutedContext.Exception));
      if (actionExecutedContext.Exception is HttpException httpException)
      {
        var httpCode = httpException.GetHttpCode();
        var isClientError = httpCode >= 400 && httpCode < 500;
        if (isClientError)
        {
          actionExecutedContext.Exception = new HttpResponseException(new HttpResponseMessage((HttpStatusCode)httpCode)
          {
            Content = new StringContent(httpException.Message)
          });
        }
        else
        {
          actionExecutedContext.Exception = new HttpResponseException(new HttpResponseMessage((HttpStatusCode)((HttpException)actionExecutedContext.Exception).GetHttpCode())
          {
            Content = new StringContent(Singular.Debug.RecurseExceptionMessage(actionExecutedContext.Exception) + " ErrorID: " + ErrorID)
          });
        }
      }
      else
      {
        var errorDetail = $"{(Debugger.IsAttached ? $"{Singular.Debug.RecurseExceptionMessage(actionExecutedContext.Exception)}\n" : string.Empty)}ErrorID: {ErrorID}";

        actionExecutedContext.Exception = new HttpResponseException(new HttpResponseMessage((HttpStatusCode)500)
        {
          Content = new StringContent(errorDetail)
        });
      }
    }
  }
}