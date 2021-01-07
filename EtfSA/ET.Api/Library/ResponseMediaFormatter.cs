using System;
using System.Data;
using System.Linq;
using global::System.Net;
using global::System.Net.Http;
using System.Web;

namespace ET.Api
{
  public class ResponseMediaFormatter : System.Net.Http.Formatting.MediaTypeFormatter
  {
    public ResponseMediaFormatter()
    {
      SupportedMediaTypes.Add(new System.Net.Http.Headers.MediaTypeHeaderValue("text/json"));
      SupportedMediaTypes.Add(new System.Net.Http.Headers.MediaTypeHeaderValue("application/json"));
      SupportedMediaTypes.Add(new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg"));
    }

    public override bool CanReadType(Type type)
    {
      return false;
    }

    public override bool CanWriteType(Type type)
    {
      return ReferenceEquals(type, typeof(Api.APIResponse));
    }

    public override System.Threading.Tasks.Task WriteToStreamAsync(Type type, object value, System.IO.Stream writeStream, HttpContent content, TransportContext transportContext)
    {
      if (value is Api.APIResponse && !((Api.APIResponse)value).Success)
      {
        HttpContext.Current.Response.StatusCode = 400;
      }

      // Dim a = content.

      System.Net.Http.Formatting.JsonMediaTypeFormatter jsonFormatter = (System.Net.Http.Formatting.JsonMediaTypeFormatter)System.Web.Http.GlobalConfiguration.Configuration.Formatters.Where(f => f is System.Net.Http.Formatting.JsonMediaTypeFormatter).FirstOrDefault();
      return jsonFormatter.WriteToStreamAsync(type, value, writeStream, content, transportContext);
    }
  }
}