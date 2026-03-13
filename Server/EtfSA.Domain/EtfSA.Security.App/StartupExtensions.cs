namespace EtfSA.Security.App;

using System;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Neo.Model.Processing;
using EtfSA.Security.App.Services;
using EtfSA.Security.Contracts.Services;
using EtfSA.Security.Models;
using EtfSA.Security.Models.Options;

public static class StartupExtensions
{
  public static IServiceCollection AddSecurityServices(
    this IServiceCollection services,
    IConfiguration configuration)
  {
    // Register and validate options
    services.AddOptions<JwtOptions>()
      .Bind(configuration.GetSection("Jwt"))
      .ValidateDataAnnotations()
      .ValidateOnStart();

    services.AddOptions<AppOptions>()
      .Bind(configuration.GetSection("App"))
      .ValidateDataAnnotations()
      .ValidateOnStart();

    // Register DbContext
    services.AddScoped<DbContextProcessingOptions<SecurityDbContext>>();
    services.AddDbContext<SecurityDbContext>(options =>
    {
      options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
    });

    // Register services
    services.AddSingleton<IPasswordHasher, PasswordHasher>();
    services.AddSingleton<IJwtTokenService, JwtTokenService>();
    services.AddScoped<IEmailService, EmailService>();
    services.AddScoped<IAuthenticationCommandService, AuthenticationService>();
    services.AddScoped<IAuthenticationQueryService, AuthenticationService>();
    services.AddScoped<IRegistrationService, RegistrationService>();
    services.AddScoped<IOtpService, OtpService>();
    services.AddScoped<IPasswordService, PasswordService>();
    services.AddScoped<IUserManagementQueryService, UserManagementQueryService>();
    services.AddScoped<IUserManagementCommandService, UserManagementCommandService>();

    return services;
  }

  public static IServiceCollection AddJwtAuthentication(
    this IServiceCollection services,
    IConfiguration configuration)
  {
    var jwtOptions = configuration.GetSection("Jwt").Get<JwtOptions>()
      ?? throw new InvalidOperationException("Jwt configuration section is missing.");
    var key = jwtOptions.Key;
    var issuer = jwtOptions.Issuer;
    var audience = jwtOptions.Audience;

    services.AddAuthentication(options =>
    {
      options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
      options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
      options.TokenValidationParameters = new TokenValidationParameters
      {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = issuer,
        ValidAudience = audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
        ClockSkew = TimeSpan.FromMinutes(1)
      };

      // Support custom AuthToken header (frontend sends token in AuthToken header)
      options.Events = new JwtBearerEvents
      {
        OnMessageReceived = context =>
        {
          // Check for AuthToken header first
          var authToken = context.Request.Headers["AuthToken"].ToString();
          if (!string.IsNullOrEmpty(authToken))
          {
            context.Token = authToken;
          }
          return Task.CompletedTask;
        }
      };
    });

    services.AddAuthorization();

    return services;
  }
}
