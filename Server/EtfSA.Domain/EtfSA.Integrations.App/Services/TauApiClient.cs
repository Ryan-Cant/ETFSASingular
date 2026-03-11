namespace EtfSA.Integrations.App.Services;

using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using EtfSA.Integrations.Contracts.Services;
using EtfSA.Integrations.Models.Configuration;

/// <summary>
/// HTTP client implementation for the TAU Global API.
/// </summary>
/// <param name="httpClientFactory">The HTTP client factory.</param>
/// <param name="settings">The TAU API configuration settings.</param>
/// <param name="commandService">The integrations command service used for logging.</param>
public class TauApiClient(
  IHttpClientFactory httpClientFactory,
  IOptions<TauApiSettings> settings,
  IIntegrationsCommandService commandService
) : ITauApiClient
{
  private static readonly JsonSerializerOptions SerializeOptions = new()
  {
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
  };

  private static readonly JsonSerializerOptions DeserializeOptions = new()
  {
    PropertyNameCaseInsensitive = true,
  };

  private readonly HttpClient httpClient = httpClientFactory.CreateClient("TauApi");
  private readonly TauApiSettings settings = settings.Value;
  private readonly IIntegrationsCommandService commandService = commandService;

  /// <inheritdoc/>
  public async Task<string> GetAsync(string path, CancellationToken cancellationToken = default)
  {
    string responseJson = string.Empty;
    try
    {
      HttpResponseMessage response = await this.httpClient.GetAsync(path, cancellationToken).ConfigureAwait(false);
      response.EnsureSuccessStatusCode();
      responseJson = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
      return responseJson;
    }
    finally
    {
      await this.LogIfEnabledAsync(path, string.Empty, responseJson).ConfigureAwait(false);
    }
  }

  /// <inheritdoc/>
  public async Task<T?> GetAsync<T>(string path, CancellationToken cancellationToken = default)
  {
    string responseJson = await this.GetAsync(path, cancellationToken).ConfigureAwait(false);
    return JsonSerializer.Deserialize<T>(responseJson, DeserializeOptions);
  }

  /// <inheritdoc/>
  public async Task<byte[]> GetBytesAsync(string path, CancellationToken cancellationToken = default)
  {
    HttpResponseMessage response = await this.httpClient.GetAsync(path, cancellationToken).ConfigureAwait(false);
    response.EnsureSuccessStatusCode();
    return await response.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<string> PostAsync(string path, object? body, CancellationToken cancellationToken = default)
  {
    return await this.PostAsync(path, body, "application/json", cancellationToken).ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<string> PostAsync(string path, object? body, string mediaType, CancellationToken cancellationToken = default)
  {
    string requestJson = body != null ? JsonSerializer.Serialize(body, SerializeOptions) : string.Empty;
    string responseJson = string.Empty;
    try
    {
      using StringContent content = new(requestJson, Encoding.UTF8, mediaType);
      HttpResponseMessage response = await this.httpClient.PostAsync(path, content, cancellationToken).ConfigureAwait(false);
      response.EnsureSuccessStatusCode();
      responseJson = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
      return responseJson;
    }
    finally
    {
      await this.LogIfEnabledAsync(path, requestJson, responseJson).ConfigureAwait(false);
    }
  }

  /// <inheritdoc/>
  public async Task<T?> PostAsync<T>(string path, object? body, CancellationToken cancellationToken = default)
  {
    string responseJson = await this.PostAsync(path, body, cancellationToken).ConfigureAwait(false);
    return JsonSerializer.Deserialize<T>(responseJson, DeserializeOptions);
  }

  /// <inheritdoc/>
  public async Task<T?> PostAsync<T>(string path, object? body, string mediaType, CancellationToken cancellationToken = default)
  {
    string responseJson = await this.PostAsync(path, body, mediaType, cancellationToken).ConfigureAwait(false);
    return JsonSerializer.Deserialize<T>(responseJson, DeserializeOptions);
  }

  /// <inheritdoc/>
  public async Task<string> FollowLinkAsync(string absoluteHref, CancellationToken cancellationToken = default)
  {
    // POSTs an empty JSON object {} to the TAU submit_request link to confirm the instruction.
    return await this.PostAsync(absoluteHref, new { }, cancellationToken).ConfigureAwait(false);
  }

  private async Task LogIfEnabledAsync(string path, string requestJson, string responseJson)
  {
    if (!this.settings.EnableLogging)
    {
      return;
    }

    try
    {
      await this.commandService.LogGlobalApiCallAsync(path, requestJson, responseJson)
        .ConfigureAwait(false);
    }
    catch (Exception logException)
    {
      // Logging failures must not break API calls.
      System.Diagnostics.Debug.WriteLine($"TAU API logging failure: {logException.Message}");
    }
  }
}
