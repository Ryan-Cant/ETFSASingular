using Azure.Identity;
using EtfSA.BackgroundServices;
using EtfSA.BackgroundServices.Configuration;
using EtfSA.BackgroundServices.Programs;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Integrations.App;
using EtfSA.Investors.App;
using EtfSA.Maintenance.App;
using EtfSA.Trades.App;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Neo.Extensions.DependencyInjection;
using Neo.Model.MultiTenancy;
using Neo.Model.Processing;

var builder = Host.CreateApplicationBuilder(args);

// Key Vault configuration — skipped in Development; activated by KeyVault:Uri in UAT/Prod
// Set KeyVault__Uri as an App Service Application Setting to enable
if (!builder.Environment.IsDevelopment())
{
  var keyVaultUri = builder.Configuration["KeyVault:Uri"];
  if (!string.IsNullOrEmpty(keyVaultUri))
  {
    builder.Configuration.AddAzureKeyVault(new Uri(keyVaultUri), new DefaultAzureCredential());
  }
}

// Configuration
builder.Services.Configure<DocumentImportSettings>(builder.Configuration.GetSection("DocumentImport"));

// Neo framework infrastructure required by all DbContextBase-derived contexts.
builder.Services.AddSingleton<ITenantService, SingleTenantService>();

// Database contexts (BackgroundServices own context)
builder.Services.AddScoped<DbContextProcessingOptions<BackgroundServicesDbContext>>();
builder.Services.AddDbContext<BackgroundServicesDbContext>(options =>
  options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Bounded context services (registers DbContexts + services)
builder.Services.AddIntegrationsServices(builder.Configuration);
builder.Services.AddInvestorsServices(builder.Configuration);
builder.Services.AddMaintenanceServices(builder.Configuration);
builder.Services.AddTradesServices(builder.Configuration);

// SMS sender: Cellfind via Neo.Sms.Cellfind
builder.Services.AddNeoCellFindSmsSender(builder.Configuration.GetSection("SmsSender"));

// Scheduled programs
builder.Services.AddHostedService<SystemProgram>();
builder.Services.AddHostedService<SmsScheduledProgram>();
builder.Services.AddHostedService<GlobalScheduleProgram>();
builder.Services.AddHostedService<HyphenScheduleProgram>();
builder.Services.AddHostedService<StatementScheduleProgram>();
builder.Services.AddHostedService<TauSynchronisationProgram>();
builder.Services.AddHostedService<TradeRequestScheduleProgram>();
builder.Services.AddHostedService<CheckQueryScheduleProgram>();
builder.Services.AddHostedService<InvestorDocumentImporterProgram>();
builder.Services.AddHostedService<RecurringTradeDiscrepancyProgram>();

var host = builder.Build();
host.Run();

