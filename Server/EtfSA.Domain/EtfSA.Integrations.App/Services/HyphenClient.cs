namespace EtfSA.Integrations.App.Services;

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using EtfSA.Integrations.Contracts.Services;
using EtfSA.Integrations.Models.Configuration;
using EtfSA.Integrations.Models.Dtos.Hyphen;

/// <summary>
/// HTTP client implementation for the Hyphen bank account verification API.
/// The Authorisation token is computed per-request using HMAC-SHA256 over
/// AccessKey + RequestDateTime + serialised RequestData.
/// </summary>
/// <param name="httpClientFactory">The HTTP client factory.</param>
/// <param name="settings">The Hyphen API configuration settings.</param>
public class HyphenClient(
  IHttpClientFactory httpClientFactory,
  IOptions<HyphenApiSettings> settings
) : IHyphenClient
{
  private const string DefaultAccountType = "00";
  private const string DefaultOperator = "CoreShares";
  private const string RequestDateTimeFormat = "yyyy-MM-dd HH:mm:ss.FFF";

  private static readonly JsonSerializerOptions ResponseDeserializeOptions = new()
  {
    PropertyNameCaseInsensitive = true,
  };

  private readonly HttpClient httpClient = httpClientFactory.CreateClient("HyphenApi");
  private readonly HyphenApiSettings settings = settings.Value;

  /// <inheritdoc/>
  public async Task<HyphenVerificationResult> SubmitVerificationAsync(HyphenVerificationRequest request)
  {
    // Properties declared in alphabetical order to match the VB SortProperties serialisation.
    AvsRequestData requestData = new()
    {
      AccountNumber = request.AccountNumber,
      AccountType = DefaultAccountType,
      BranchCode = request.BranchCode,
      EmailAddress = request.EmailAddress,
      IdNumber = request.IdNumber,
      Initials = request.Initials,
      LastName = request.LastName,
      Operator = DefaultOperator,
      PhoneNumber = request.PhoneNumber,
      UserReference = request.UserReference,
    };

    string requestDataJson = JsonSerializer.Serialize(requestData);
    Authorisation authorisation = this.BuildAuthorisation(requestDataJson);
    AvsRequest avsRequest = new() { Authorisation = authorisation, RequestData = requestData };

    string requestJson = JsonSerializer.Serialize(avsRequest);
    using StringContent content = new(requestJson, Encoding.UTF8, System.Net.Mime.MediaTypeNames.Application.Json);
    HttpResponseMessage response = await this.httpClient
      .PostAsync("/webservice/avs/avsRequest", content)
      .ConfigureAwait(false);
    response.EnsureSuccessStatusCode();

    string responseJson = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
    AvsRequestResponse? avsResponse = JsonSerializer.Deserialize<AvsRequestResponse>(
      responseJson, ResponseDeserializeOptions);

    return MapToResult(avsResponse?.Response);
  }

  /// <inheritdoc/>
  public async Task<HyphenVerificationResult?> QueryVerificationAsync(string transactionReference)
  {
    AvsSearchData searchData = new() { TransactionReference = transactionReference };
    string searchDataJson = JsonSerializer.Serialize(searchData);
    Authorisation authorisation = this.BuildAuthorisation(searchDataJson);
    AvsSearch avsSearch = new() { Authorisation = authorisation, RequestData = searchData };

    string requestJson = JsonSerializer.Serialize(avsSearch);
    using StringContent content = new(requestJson, Encoding.UTF8, System.Net.Mime.MediaTypeNames.Application.Json);
    HttpResponseMessage response = await this.httpClient
      .PostAsync("/webservice/avs/avsSearch", content)
      .ConfigureAwait(false);
    response.EnsureSuccessStatusCode();

    string responseJson = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
    AvsSearchResponse? searchResponse = JsonSerializer.Deserialize<AvsSearchResponse>(
      responseJson, ResponseDeserializeOptions);

    if (searchResponse?.Success != true || searchResponse.Item.Count == 0)
    {
      return null;
    }

    return MapToResult(searchResponse.Item[0]);
  }

  private Authorisation BuildAuthorisation(string requestDataJson)
  {
    string requestDateTime = DateTime.Now.ToString(RequestDateTimeFormat);
    string tokenString = $"{this.settings.AccessKey} {requestDateTime} \"RequestData\":{requestDataJson}";

    using HMACSHA256 hmac = new(Encoding.UTF8.GetBytes(this.settings.SecretKey.Trim()));
    byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(tokenString));
    string requestToken = Convert.ToHexString(hash).ToLowerInvariant();

    return new Authorisation
    {
      AccessKey = this.settings.AccessKey,
      RequestDateTime = requestDateTime,
      RequestToken = requestToken,
    };
  }

  private static HyphenVerificationResult MapToResult(AvsResponseData? data)
  {
    if (data == null)
    {
      return new HyphenVerificationResult { Success = false };
    }

    return new HyphenVerificationResult
    {
      Success = true,
      AccountExists = ParseHyphenBool(data.AccountExists),
      AccountIdMatch = ParseHyphenBool(data.AccountIdMatch),
      InitialsMatch = ParseHyphenBool(data.InitialMatch),
      SurnameNameMatch = ParseHyphenBool(data.LastNameMatch),
      AccountOpen = ParseHyphenBool(data.AccountOpen),
      AccountAcceptsCredits = ParseHyphenBool(data.AccountAcceptsCredits),
      AccountAcceptsDebits = ParseHyphenBool(data.AccountAcceptsDebits),
      AccountOpenGreaterThreeMonths = ParseHyphenBool(data.AccountOpenGtThreeMonths),
      PhoneValid = ParseHyphenBool(data.PhoneValid),
      EmailValid = ParseHyphenBool(data.EmailValid),
      TransactionReference = data.TransactionReference,
      MessageCode = data.MessageCode,
      MessageDescription = data.MessageDescription,
    };
  }

  private static bool? ParseHyphenBool(string value)
  {
    if (string.IsNullOrWhiteSpace(value))
    {
      return null;
    }

    string trimmed = value.Trim();
    return trimmed.Equals("true", StringComparison.OrdinalIgnoreCase)
      || trimmed.Equals("Y", StringComparison.OrdinalIgnoreCase)
      || trimmed == "1";
  }

  // Private wire-format types matching the Hyphen API JSON structure.
  // Properties are declared in alphabetical order to match the VB SortProperties = True serialisation.

  private sealed class AvsRequest
  {
    [JsonPropertyName("Authorisation")]
    public Authorisation Authorisation { get; set; } = new();

    [JsonPropertyName("RequestData")]
    public AvsRequestData RequestData { get; set; } = new();
  }

  private sealed class AvsSearch
  {
    [JsonPropertyName("Authorisation")]
    public Authorisation Authorisation { get; set; } = new();

    [JsonPropertyName("RequestData")]
    public AvsSearchData RequestData { get; set; } = new();
  }

  private sealed class Authorisation
  {
    [JsonPropertyName("AccessKey")]
    public string AccessKey { get; set; } = string.Empty;

    [JsonPropertyName("RequestDateTime")]
    public string RequestDateTime { get; set; } = string.Empty;

    [JsonPropertyName("RequestToken")]
    public string RequestToken { get; set; } = string.Empty;
  }

  private sealed class AvsRequestData
  {
    [JsonPropertyName("accountNumber")]
    public string AccountNumber { get; set; } = string.Empty;

    [JsonPropertyName("accountType")]
    public string AccountType { get; set; } = DefaultAccountType;

    [JsonPropertyName("branchCode")]
    public string BranchCode { get; set; } = string.Empty;

    [JsonPropertyName("emailAddress")]
    public string EmailAddress { get; set; } = string.Empty;

    [JsonPropertyName("idNumber")]
    public string IdNumber { get; set; } = string.Empty;

    [JsonPropertyName("initials")]
    public string Initials { get; set; } = string.Empty;

    [JsonPropertyName("lastName")]
    public string LastName { get; set; } = string.Empty;

    [JsonPropertyName("operator")]
    public string Operator { get; set; } = DefaultOperator;

    [JsonPropertyName("phoneNumber")]
    public string PhoneNumber { get; set; } = string.Empty;

    [JsonPropertyName("userReference")]
    public string UserReference { get; set; } = string.Empty;
  }

  private sealed class AvsSearchData
  {
    [JsonPropertyName("transactionReference")]
    public string TransactionReference { get; set; } = string.Empty;
  }

  private sealed class AvsRequestResponse
  {
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("errmsg")]
    public string Errmsg { get; set; } = string.Empty;

    [JsonPropertyName("Response")]
    public AvsResponseData Response { get; set; } = new();
  }

  private sealed class AvsSearchResponse
  {
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("errmsg")]
    public string Errmsg { get; set; } = string.Empty;

    [JsonPropertyName("item")]
    public List<AvsResponseData> Item { get; set; } = new();
  }

  private sealed class AvsResponseData
  {
    [JsonPropertyName("accountExists")]
    public string AccountExists { get; set; } = string.Empty;

    [JsonPropertyName("accountIdMatch")]
    public string AccountIdMatch { get; set; } = string.Empty;

    [JsonPropertyName("initialMatch")]
    public string InitialMatch { get; set; } = string.Empty;

    [JsonPropertyName("lastNameMatch")]
    public string LastNameMatch { get; set; } = string.Empty;

    [JsonPropertyName("accountOpen")]
    public string AccountOpen { get; set; } = string.Empty;

    [JsonPropertyName("accountAcceptsCredits")]
    public string AccountAcceptsCredits { get; set; } = string.Empty;

    [JsonPropertyName("accountAcceptsDebits")]
    public string AccountAcceptsDebits { get; set; } = string.Empty;

    [JsonPropertyName("accountOpenGtThreeMonths")]
    public string AccountOpenGtThreeMonths { get; set; } = string.Empty;

    [JsonPropertyName("phoneValid")]
    public string PhoneValid { get; set; } = string.Empty;

    [JsonPropertyName("emailValid")]
    public string EmailValid { get; set; } = string.Empty;

    [JsonPropertyName("transactionReference")]
    public string TransactionReference { get; set; } = string.Empty;

    [JsonPropertyName("messageCode")]
    public string MessageCode { get; set; } = string.Empty;

    [JsonPropertyName("messageDescription")]
    public string MessageDescription { get; set; } = string.Empty;
  }
}
