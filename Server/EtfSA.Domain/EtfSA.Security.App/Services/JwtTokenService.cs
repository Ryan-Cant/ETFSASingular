namespace EtfSA.Security.App.Services;

using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using EtfSA.Security.Contracts.Services;
using EtfSA.Security.Models.Dtos;
using EtfSA.Security.Models.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

public class JwtTokenService : IJwtTokenService
{
  private static readonly JwtSecurityTokenHandler TokenHandler = new();

  private readonly string key;
  private readonly string issuer;
  private readonly string audience;
  private readonly int expiryMinutes;

  public JwtTokenService(IOptions<JwtOptions> options)
  {
    var jwt = options.Value;
    this.key = jwt.Key;
    this.issuer = jwt.Issuer;
    this.audience = jwt.Audience;
    this.expiryMinutes = jwt.ExpiryMinutes;
  }

  public TokenInfoDto GenerateToken(int userId, string userName, string fullName, bool isAdmin, IEnumerable<string> roles)
  {
    var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(this.key));
    var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

    var claims = new List<Claim>
    {
      new(ClaimTypes.NameIdentifier, userId.ToString()),
      new(ClaimTypes.Name, userName),
      new("fullName", fullName),
      new("isAdmin", isAdmin.ToString().ToLowerInvariant())
    };

    foreach (var role in roles)
    {
      claims.Add(new Claim(ClaimTypes.Role, role));
    }

    var token = new JwtSecurityToken(
      issuer: this.issuer,
      audience: this.audience,
      claims: claims,
      expires: DateTime.UtcNow.AddMinutes(this.expiryMinutes),
      signingCredentials: credentials);

    return new TokenInfoDto
    {
      AuthToken = TokenHandler.WriteToken(token),
      ExpiresIn = this.expiryMinutes * 60
    };
  }

  public ClaimsPrincipal? ValidateToken(string token)
  {
    var validationParameters = new TokenValidationParameters
    {
      ValidateIssuer = true,
      ValidateAudience = true,
      ValidateLifetime = true,
      ValidateIssuerSigningKey = true,
      ValidIssuer = this.issuer,
      ValidAudience = this.audience,
      IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(this.key)),
      ClockSkew = TimeSpan.FromMinutes(1)
    };

    try
    {
      return TokenHandler.ValidateToken(token, validationParameters, out _);
    }
    catch (SecurityTokenException)
    {
      return null;
    }
  }
}
