namespace EtfSA.Reporting.App.Infrastructure;

using System;
using System.Threading.Tasks;
using Neo.Model.MultiTenancy;

/// <summary>
/// Single-tenant service for Neo framework compatibility.
/// EtfSA operates as a single-tenant application.
/// </summary>
public class SingleTenantService : ITenantService
{
  /// <inheritdoc />
  public int TenantId => 1;

  /// <inheritdoc />
  public bool IsMultiTenancy => false;

  /// <inheritdoc />
  public int GetCurrentTenantId() => 1;

  /// <inheritdoc />
  public async Task RunWithOverrideTenantIdAsync(int tenantId, Func<Task> action)
  {
    await action().ConfigureAwait(false);
  }

  /// <inheritdoc />
  public async Task<T> RunWithOverrideTenantIdAsync<T>(int tenantId, Func<Task<T>> action)
  {
    return await action().ConfigureAwait(false);
  }
}
