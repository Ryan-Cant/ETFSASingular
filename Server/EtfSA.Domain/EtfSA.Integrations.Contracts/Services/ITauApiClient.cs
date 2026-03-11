namespace EtfSA.Integrations.Contracts.Services;

using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// HTTP client interface for the TAU Global API.
/// </summary>
public interface ITauApiClient
{
  /// <summary>
  /// Sends a GET request to the specified path and returns the raw response body.
  /// </summary>
  /// <param name="path">The API path, relative to the configured base URL.</param>
  /// <param name="cancellationToken">Optional cancellation token.</param>
  Task<string> GetAsync(string path, CancellationToken cancellationToken = default);

  /// <summary>
  /// Sends a GET request to the specified path and deserialises the response to the given type.
  /// </summary>
  /// <typeparam name="T">The type to deserialise the response body to.</typeparam>
  /// <param name="path">The API path, relative to the configured base URL.</param>
  /// <param name="cancellationToken">Optional cancellation token.</param>
  Task<T?> GetAsync<T>(string path, CancellationToken cancellationToken = default);

  /// <summary>
  /// Sends a GET request to the specified path and returns the raw response bytes.
  /// </summary>
  /// <param name="path">The API path, relative to the configured base URL.</param>
  /// <param name="cancellationToken">Optional cancellation token.</param>
  Task<byte[]> GetBytesAsync(string path, CancellationToken cancellationToken = default);

  /// <summary>
  /// Sends a POST request to the specified path and returns the raw response body.
  /// </summary>
  /// <param name="path">The API path, relative to the configured base URL.</param>
  /// <param name="body">The request body object to serialise as JSON.</param>
  /// <param name="cancellationToken">Optional cancellation token.</param>
  Task<string> PostAsync(string path, object? body, CancellationToken cancellationToken = default);

  /// <summary>
  /// Sends a POST request with a custom media type and returns the raw response body.
  /// </summary>
  /// <param name="path">The API path or absolute URL.</param>
  /// <param name="body">The request body object to serialise as JSON.</param>
  /// <param name="mediaType">The Content-Type media type for the request.</param>
  /// <param name="cancellationToken">Optional cancellation token.</param>
  Task<string> PostAsync(string path, object? body, string mediaType, CancellationToken cancellationToken = default);

  /// <summary>
  /// Sends a POST request to the specified path and deserialises the response to the given type.
  /// </summary>
  /// <typeparam name="T">The type to deserialise the response body to.</typeparam>
  /// <param name="path">The API path, relative to the configured base URL.</param>
  /// <param name="body">The request body object to serialise as JSON.</param>
  /// <param name="cancellationToken">Optional cancellation token.</param>
  Task<T?> PostAsync<T>(string path, object? body, CancellationToken cancellationToken = default);

  /// <summary>
  /// Sends a POST request with a custom media type and deserialises the response to the given type.
  /// </summary>
  /// <typeparam name="T">The type to deserialise the response body to.</typeparam>
  /// <param name="path">The API path or absolute URL.</param>
  /// <param name="body">The request body object to serialise as JSON.</param>
  /// <param name="mediaType">The Content-Type media type for the request.</param>
  /// <param name="cancellationToken">Optional cancellation token.</param>
  Task<T?> PostAsync<T>(string path, object? body, string mediaType, CancellationToken cancellationToken = default);

  /// <summary>
  /// POSTs an empty body to the given absolute TAU HATEOAS link URL (e.g. the <c>submit_request</c> confirmation step).
  /// </summary>
  /// <param name="absoluteHref">The absolute URL returned in a TAU links array.</param>
  /// <param name="cancellationToken">Optional cancellation token.</param>
  Task<string> FollowLinkAsync(string absoluteHref, CancellationToken cancellationToken = default);
}
