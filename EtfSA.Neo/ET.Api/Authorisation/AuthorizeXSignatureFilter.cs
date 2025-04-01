using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace ET.Api.Authorisation
{
  public class AuthorizeXSignature256Filter
  {
    private string WebhookSecret { get; } = "123"; // System.Configuration.ConfigurationManager.AppSettings["KYCDDWebhookSigningKey"];

    /// <summary>
    /// Validate the X-Signature-256 header of the request.
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    public async Task OnAuthorizationAsync(HttpContext context)
    {
      if (context.Request.Headers.TryGetValue("X-Signature-SHA256", out StringValues signature))
      {
        context.Request.EnableBuffering();
        using (StreamReader reader = new StreamReader(context.Request.Body, Encoding.UTF8, false, 1024, true))
        {
          string payload = await reader.ReadToEndAsync().ConfigureAwait(false);
          context.Request.Body.Position = 0;
          byte[] key = Encoding.UTF8.GetBytes(this.WebhookSecret);
          using (HMACSHA256 hmac = new HMACSHA256(key))
          {
            string computedSignature = $"sha256={ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(payload)))}";
            if (signature.Contains(computedSignature))
            {
              return;
            }
          }
        }
      }

      throw new HttpResponseException(HttpStatusCode.Unauthorized);
    }

    private static string ToHexString(byte[] bytes)
    {
      StringBuilder builder = new StringBuilder(bytes.Length * 2);
      foreach (byte b in bytes)
      {
        builder.AppendFormat("{0:x2}", b);
      }
      return builder.ToString();
    }
  }
}