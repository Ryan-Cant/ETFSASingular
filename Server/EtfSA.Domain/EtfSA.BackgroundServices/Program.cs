using EtfSA.BackgroundServices;
using EtfSA.BackgroundServices.Configuration;
using EtfSA.BackgroundServices.Programs;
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

var builder = Host.CreateApplicationBuilder(args);

// Configuration
builder.Services.Configure<DocumentImportSettings>(builder.Configuration.GetSection("DocumentImport"));

// Database contexts (BackgroundServices own context)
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

