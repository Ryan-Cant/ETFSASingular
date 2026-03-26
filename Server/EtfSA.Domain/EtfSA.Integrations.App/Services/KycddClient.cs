namespace EtfSA.Integrations.App.Services;

using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using EtfSA.Integrations.Contracts.Services;
using EtfSA.Integrations.Models.Configuration;
using EtfSA.Integrations.Models.Dtos.Kycdd;

/// <summary>
/// HTTP client implementation for the KYCDD identity verification API.
/// </summary>
/// <param name="httpClientFactory">The HTTP client factory.</param>
/// <param name="settings">The KYCDD API configuration settings.</param>
public class KycddClient(
  IHttpClientFactory httpClientFactory,
  IOptions<KycddApiSettings> settings
) : IKycddClient
{
  private static readonly JsonSerializerOptions JsonOptions = new()
  {
    PropertyNameCaseInsensitive = true,
  };

  private readonly HttpClient httpClient = httpClientFactory.CreateClient("KycddApi");
  private readonly KycddApiSettings settings = settings.Value;

  /// <inheritdoc/>
  public async Task<InsertClientResponse> InsertClientAsync(
    InsertClientRequest request,
    string workflowId)
  {
    string responseJson = await this.PostJsonAsync($"/client/{workflowId}/insert", request)
      .ConfigureAwait(false);
    return JsonSerializer.Deserialize<InsertClientResponse>(responseJson, JsonOptions)
      ?? new InsertClientResponse();
  }

  /// <inheritdoc/>
  public async Task<ClientUrlResponse> GetClientUrlAsync(
    ClientUrlRequest request,
    string workflowId)
  {
    string responseJson = await this.PostJsonAsync($"/client/{workflowId}/get_url", request)
      .ConfigureAwait(false);
    return JsonSerializer.Deserialize<ClientUrlResponse>(responseJson, JsonOptions)
      ?? new ClientUrlResponse();
  }

  /// <inheritdoc/>
  public async Task<ClientDocumentsResponse> GetClientDocumentsAsync(ClientDocumentRequest request)
  {
    string responseJson = await this.PostJsonAsync("/client_doc/get", request)
      .ConfigureAwait(false);
    return JsonSerializer.Deserialize<ClientDocumentsResponse>(responseJson, JsonOptions)
      ?? new ClientDocumentsResponse();
  }

  private async Task<string> PostJsonAsync(string path, object body)
  {
    string requestJson = JsonSerializer.Serialize(body, JsonOptions);
    using StringContent content = new(requestJson, Encoding.UTF8, System.Net.Mime.MediaTypeNames.Application.Json);
    HttpResponseMessage response = await this.httpClient.PostAsync(path, content)
      .ConfigureAwait(false);
    response.EnsureSuccessStatusCode();
    return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
  }
}
