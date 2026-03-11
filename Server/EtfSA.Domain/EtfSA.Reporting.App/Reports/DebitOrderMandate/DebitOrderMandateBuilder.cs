namespace EtfSA.Reporting.App.Reports.DebitOrderMandate;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EtfSA.Integrations.Contracts.Services;
using EtfSA.Investors.Models;

/// <summary>
/// Builds the data model for the Debit Order Mandate report by fetching
/// debit order details from TAU and investor information from the database.
/// </summary>
public class DebitOrderMandateBuilder(
  ITauApiClient tauApiClient,
  InvestorsDbContext investorsDb)
{
  /// <summary>
  /// Builds the mandate data model from TAU API and local investor data.
  /// </summary>
  public async Task<DebitOrderMandateModel> BuildModelAsync(DebitOrderMandateCriteria criteria)
  {
    ArgumentNullException.ThrowIfNull(criteria);

    var investor = await investorsDb.Investors
      .AsNoTracking()
      .FirstOrDefaultAsync(i => i.InvestorId == criteria.InvestorId)
      .ConfigureAwait(false)
      ?? throw new InvalidOperationException($"Investor {criteria.InvestorId} not found.");

    string idNumber = investor.IDNumber ?? investor.PassportNo ?? string.Empty;

    // Fetch the debit order contribution detail from TAU via SelfLink.
    string contributionJson = await tauApiClient.GetAsync(criteria.SelfLink).ConfigureAwait(false);
    using JsonDocument contributionDoc = JsonDocument.Parse(contributionJson);
    JsonElement root = contributionDoc.RootElement;

    // Fetch investor name and address from TAU Person API.
    string personRolesJson = await tauApiClient
      .GetAsync($"/rest/party/people/urn:tau:natural:person:{idNumber}/roles")
      .ConfigureAwait(false);
    using JsonDocument personDoc = JsonDocument.Parse(personRolesJson);

    var (fullName, address) = ParsePersonDetails(personDoc.RootElement);

    // Parse bank details from the contribution.
    string bankDetails = GetJsonText(root, "bank_account.text");

    // Determine if this is a recurring or lump-sum contribution and parse items.
    List<DebitOrderItem> items = ParseDebitOrderItems(root);

    return new DebitOrderMandateModel
    {
      InvestorFullName = fullName,
      Address = address,
      BankDetails = bankDetails,
      IdNumber = idNumber,
      DebitOrders = items,
      GeneratedDate = DateTime.UtcNow,
    };
  }

  private static (string FullName, string Address) ParsePersonDetails(JsonElement rolesRoot)
  {
    string fullName = string.Empty;
    string address = string.Empty;

    // Navigate the roles array to find the PersonInvestor role with party details.
    if (rolesRoot.TryGetProperty("elements", out JsonElement elements))
    {
      foreach (JsonElement role in elements.EnumerateArray())
      {
        // Get the party self-link text as the investor name.
        if (role.TryGetProperty("party", out JsonElement party))
        {
          fullName = GetJsonText(party, "text");

          // Parse physical address from party.
          if (party.TryGetProperty("physical_address", out JsonElement addr))
          {
            var parts = new List<string>();
            foreach (string field in new[] { "line1", "line2", "line3", "city" })
            {
              string val = GetJsonText(addr, field);
              if (!string.IsNullOrWhiteSpace(val))
              {
                parts.Add(val);
              }
            }

            string country = GetJsonText(addr, "country.text");
            if (!string.IsNullOrWhiteSpace(country))
            {
              parts.Add(country);
            }

            address = string.Join(", ", parts);
          }

          break;
        }
      }
    }

    return (fullName, address);
  }

  private static List<DebitOrderItem> ParseDebitOrderItems(JsonElement root)
  {
    var items = new List<DebitOrderItem>();

    // Determine type: recurring contributions have "frequency", lump-sum have "contribution_date".
    bool isRecurring = root.TryGetProperty("frequency", out _);

    if (isRecurring)
    {
      // Recurring: single row with start_date, frequency, initial contribution amount.
      decimal amount = GetJsonDecimal(root, "initial_contribution.number");
      string startDate = GetJsonText(root, "start_date");
      string frequency = GetJsonText(root, "frequency.text");

      // Get the first instrument name from investable_selections.
      string instrument = string.Empty;
      if (root.TryGetProperty("investable_selections", out JsonElement selections)
          && selections.TryGetProperty("elements", out JsonElement selElements))
      {
        foreach (JsonElement sel in selElements.EnumerateArray())
        {
          instrument = GetJsonText(sel, "investable.text");
          break;
        }
      }

      items.Add(new DebitOrderItem
      {
        DebitOrderDate = startDate,
        CollectionFrequency = frequency,
        Amount = amount,
        Instrument = instrument,
      });
    }
    else
    {
      // Lump-sum: one row per investable selection with pro-rated amounts.
      string contributionDate = GetJsonText(root, "contribution_date");
      decimal totalAmount = GetJsonDecimal(root, "lump_sum_amount.number");
      string creationTimestamp = GetJsonText(root, "creation_timestamp");

      if (root.TryGetProperty("investable_selections", out JsonElement selections)
          && selections.TryGetProperty("elements", out JsonElement selElements))
      {
        foreach (JsonElement sel in selElements.EnumerateArray())
        {
          decimal percentage = GetJsonDecimal(sel, "percentage_allocation");
          string instrument = GetJsonText(sel, "investable.text");

          items.Add(new DebitOrderItem
          {
            DebitOrderDate = contributionDate,
            CollectionFrequency = "Once-off",
            Amount = totalAmount * (percentage / 100m),
            Instrument = instrument,
            OtpTimestamp = string.IsNullOrEmpty(creationTimestamp) ? null : creationTimestamp,
          });
        }
      }
    }

    return items;
  }

  /// <summary>
  /// Navigates a dot-separated JSON path and returns the string value.
  /// </summary>
  private static string GetJsonText(JsonElement element, string path)
  {
    string[] parts = path.Split('.');
    JsonElement current = element;

    foreach (string part in parts)
    {
      if (!current.TryGetProperty(part, out current))
      {
        return string.Empty;
      }
    }

    return current.ValueKind == JsonValueKind.String
      ? current.GetString() ?? string.Empty
      : current.ToString();
  }

  /// <summary>
  /// Navigates a dot-separated JSON path and returns the decimal value.
  /// </summary>
  private static decimal GetJsonDecimal(JsonElement element, string path)
  {
    string[] parts = path.Split('.');
    JsonElement current = element;

    foreach (string part in parts)
    {
      if (!current.TryGetProperty(part, out current))
      {
        return 0m;
      }
    }

    return current.TryGetDecimal(out decimal value) ? value : 0m;
  }
}
