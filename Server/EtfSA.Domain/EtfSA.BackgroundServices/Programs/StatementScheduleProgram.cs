namespace EtfSA.BackgroundServices.Programs;

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EtfSA.Core.Contracts.Services;
using EtfSA.Investors.Models;
using EtfSA.Notifications.App.Templates;
using EtfSA.Reporting.Contracts.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Neo.NotificationServer.Models;
using Neo.NotificationServer.Services;

/// <summary>
/// Generates monthly PDF statements for all ready-to-invest investors
/// and emails them via the Neo notification server.
/// Corresponds to ServerProgramId = 6.
/// </summary>
public class StatementScheduleProgram : Infrastructure.ScheduledProgramBase
{
  private const string JobName = "StatementGeneration";

  /// <summary>
  /// Initializes a new instance of the <see cref="StatementScheduleProgram"/> class.
  /// </summary>
  public StatementScheduleProgram(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<StatementScheduleProgram> logger)
    : base(serviceScopeFactory, logger)
  {
  }

  /// <inheritdoc/>
  protected override int ServerProgramId => 6;

  /// <inheritdoc/>
  protected override string ProgramName => "Statement Schedule Program";

  /// <inheritdoc/>
  protected override int DefaultIntervalMs => 3_600_000; // 1 hour

  /// <inheritdoc/>
  protected override async Task ExecuteScheduledWorkAsync(
    IServiceProvider serviceProvider,
    CancellationToken cancellationToken)
  {
    var lastRun = await GetLastRunDateAsync(serviceProvider, JobName).ConfigureAwait(false);
    var now = DateTime.UtcNow;

    // Only run once per month — skip if already ran this month.
    if (lastRun.Year == now.Year && lastRun.Month == now.Month)
    {
      return;
    }

    // Previous calendar month range.
    var firstOfThisMonth = new DateTime(now.Year, now.Month, 1);
    var startDate = firstOfThisMonth.AddMonths(-1);
    var endDate = firstOfThisMonth.AddDays(-1);

    var investorsDb = serviceProvider.GetRequiredService<InvestorsDbContext>();
    var statementService = serviceProvider.GetRequiredService<IStatementService>();
    var settingsService = serviceProvider.GetRequiredService<ISystemSettingsQueryService>();
    var notificationService = serviceProvider.GetRequiredService<INotificationService>();

    var attachSetting = await settingsService
      .GetSettingValueAsync("General", "AttachStatementsToStatementProgram")
      .ConfigureAwait(false);
    bool shouldAttach = string.Equals(attachSetting, "true", StringComparison.OrdinalIgnoreCase);

    // Load all ready-to-invest investors with their portfolios.
    var investors = await investorsDb.Investors
      .Where(i => i.ReadyToInvest && i.EmailAddress != null)
      .Include(i => i.Portfolios)
      .AsNoTracking()
      .ToListAsync(cancellationToken)
      .ConfigureAwait(false);

    await WriteLogAsync($"Processing statements for {investors.Count} investors ({startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}).").ConfigureAwait(false);

    int successCount = 0;
    int errorCount = 0;

    foreach (var investor in investors)
    {
      foreach (var portfolio in investor.Portfolios.Where(p => p.IsActive))
      {
        try
        {
          cancellationToken.ThrowIfCancellationRequested();

          var (pdfBytes, fileName) = await statementService
            .GetDetailedStatementAsync(investor.InvestorId, portfolio.PortfolioTypeId, startDate, endDate, cancellationToken)
            .ConfigureAwait(false);

          var model = new MonthlyStatementModel
          {
            RecipientName = investor.FullName,
            Recipient = new Recipient { EmailAddress = investor.EmailAddress! },
          };

          if (shouldAttach && pdfBytes.Length > 0)
          {
            var options = new TemplatedNotificationOptions().WithAttachment(fileName, pdfBytes);
            await notificationService.SendNotificationAsync(
              TemplateTypes.MonthlyStatement,
              model,
              options).ConfigureAwait(false);
          }
          else
          {
            await notificationService.SendNotificationAsync(
              TemplateTypes.MonthlyStatement,
              model,
              new TemplatedNotificationOptions()).ConfigureAwait(false);
          }

          successCount++;
        }
        catch (OperationCanceledException)
        {
          throw;
        }
        catch (Exception ex)
        {
          errorCount++;
          await WriteLogAsync($"Failed statement for investor {investor.InvestorId}, portfolio {portfolio.PortfolioId}: {ex.Message}").ConfigureAwait(false);
        }
      }
    }

    await WriteLogAsync($"Statement generation complete. Success: {successCount}, Errors: {errorCount}.").ConfigureAwait(false);
    await MarkJobCompleteAsync(serviceProvider, JobName, now).ConfigureAwait(false);
  }
}
