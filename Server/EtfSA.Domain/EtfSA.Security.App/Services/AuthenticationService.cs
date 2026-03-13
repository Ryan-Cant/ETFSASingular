namespace EtfSA.Security.App.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Neo.Model.Exceptions;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Security.Contracts.Services;
using EtfSA.Security.Models;
using EtfSA.Security.Models.Dtos;
using EtfSA.Security.Models.Models;
using Microsoft.EntityFrameworkCore;

public class AuthenticationService(
  SecurityDbContext dbContext,
  IPasswordHasher passwordHasher,
  IJwtTokenService jwtTokenService
) : IAuthenticationCommandService, IAuthenticationQueryService
{
  private readonly SecurityDbContext dbContext = dbContext;
  private readonly IPasswordHasher passwordHasher = passwordHasher;
  private readonly IJwtTokenService jwtTokenService = jwtTokenService;

  private const int MaxFailedAttempts = 4;
  private const int LockoutMinutes = 30;
  private const string LoginTypeWeb = "Web";
  private const string AdministratorGroupName = "Administrator";

  public async Task<LoginResponse> LoginAsync(LoginRequest request, string? ipAddress)
  {
    var user = await this.dbContext.Users
      .FirstOrDefaultAsync(u => u.UserName == request.UserName && !u.Inactive)
      .ConfigureAwait(false);

    if (user == null)
    {
      throw new InvalidDomainOperationException("Invalid username or password.");
    }

    // Check lockout - look at last N failed login attempts
    var isLockedOut = await CheckLockoutAsync(user.UserId);
    if (isLockedOut)
    {
      throw new InvalidDomainOperationException("Your account has been temporarily locked due to too many failed login attempts. Please try again in 30 minutes.");
    }

    // Verify password with dual-hash strategy
    var passwordValid = false;
    var needsRehash = false;

    if (user.Password != null && user.Salt != null && user.Salt.Length > 0)
    {
      // Try PBKDF2 first
      passwordValid = this.passwordHasher.VerifyPbkdf2(request.Password, user.Password, user.Salt);
    }

    if (!passwordValid && user.Password != null)
    {
      // Fallback to SHA1 legacy
      passwordValid = this.passwordHasher.VerifySha1Legacy(request.Password, user.Password);
      if (passwordValid)
      {
        needsRehash = true;
      }
    }

    // Record login audit
    var audit = new LoginAudit
    {
      UserID = user.UserId,
      LoginDate = DateTime.UtcNow,
      LoginType = LoginTypeWeb,
      IPAddress = ipAddress,
      Success = passwordValid
    };
    this.dbContext.LoginAudits.Add(audit);

    if (!passwordValid)
    {
      await this.dbContext.SaveChangesAsync().ConfigureAwait(false);
      throw new InvalidDomainOperationException("Invalid username or password.");
    }

    // Transparent password migration: re-hash with PBKDF2
    if (needsRehash)
    {
      var (hash, salt) = this.passwordHasher.HashPassword(request.Password);
      user.Password = hash;
      user.Salt = salt;
      user.PasswordChangeDate = DateTime.UtcNow;
    }

    // Update last login
    user.LastLoginDate = DateTime.UtcNow;
    await this.dbContext.SaveChangesAsync().ConfigureAwait(false);

    // Load roles and check admin group membership
    var roles = await GetUserRolesAsync(user.UserId);
    var isAdmin = await IsInGroupAsync(user.UserId, AdministratorGroupName);

    // Generate JWT
    var fullName = BuildFullName(user.FirstName, user.LastName, user.UserName);
    var tokenInfo = this.jwtTokenService.GenerateToken(user.UserId, user.UserName, fullName, isAdmin, roles);

    // Load investor info
    var investor = await this.dbContext.Investors
      .FirstOrDefaultAsync(i => i.UserID == user.UserId && !i.Inactive)
      .ConfigureAwait(false);

    var response = new LoginResponse
    {
      TokenInfo = tokenInfo,
      UserID = user.UserId,
      UserName = user.UserName,
      FullName = fullName,
      Administrator = isAdmin,
      PasswordChangeDate = user.PasswordChangeDate,
      EmailAddress = user.EmailAddress,
      CellNo = investor?.CellphoneNo ?? string.Empty,
      OtpType = investor?.OTPCommunicationPreferenceTypeID ?? (int)Security.Models.Enums.OtpType.Email,
      FirstTimeLogin = user.FirstTimeLogin,
      InvestorID = investor?.InvestorId
    };

    if (investor != null)
    {
      response.Investor = new InvestorLookupDto
      {
        InvestorID = investor.InvestorId,
        InvestorStatusID = investor.InvestorStatusId,
        InvestorTypeID = investor.InvestorTypeId,
        FirstName = investor.FirstNames,
        LastName = investor.Surname,
        IDNumber = investor.IDNumber,
        EmailAddress = investor.EmailAddress,
        CellphoneNo = investor.CellphoneNo,
        FicaVerified = investor.FicaVerified,
        ReadyToInvest = investor.ReadyToInvest,
        ExternalRegistrationId = investor.ExternalRegistrationId,
      };
    }

    return response;
  }

  public async Task<TokenInfoDto> RefreshTokenInfoAsync(int userId)
  {
    var user = await this.dbContext.Users
      .FirstOrDefaultAsync(u => u.UserId == userId && !u.Inactive)
      ?? throw new InvalidDomainOperationException("User not found.");

    var roles = await GetUserRolesAsync(userId);
    var isAdmin = await IsInGroupAsync(userId, AdministratorGroupName);
    var fullName = BuildFullName(user.FirstName, user.LastName, user.UserName);

    return this.jwtTokenService.GenerateToken(userId, user.UserName, fullName, isAdmin, roles);
  }

  private static string BuildFullName(string? firstName, string? lastName, string userName)
  {
    var fullName = $"{firstName} {lastName}".Trim();
    return string.IsNullOrWhiteSpace(fullName) ? userName : fullName;
  }

  private async Task<bool> CheckLockoutAsync(int userId)
  {
    var cutoff = DateTime.UtcNow.AddMinutes(-LockoutMinutes);
    var recentAttempts = await this.dbContext.LoginAudits
      .Where(a => a.UserID == userId && a.LoginDate > cutoff)
      .OrderByDescending(a => a.LoginDate)
      .Take(MaxFailedAttempts)
      .ToListAsync()
      .ConfigureAwait(false);

    if (recentAttempts.Count < MaxFailedAttempts)
    {
      return false;
    }

    // If all recent attempts failed, check if the oldest is within lockout window
    if (recentAttempts.All(a => !a.Success))
    {
      var oldestFailure = recentAttempts.Last().LoginDate;
      return DateTime.UtcNow - oldestFailure < TimeSpan.FromMinutes(LockoutMinutes);
    }

    return false;
  }

  private async Task<List<string>> GetUserRolesAsync(int userId)
  {
    return await this.dbContext.SecurityGroupUsers
      .Where(sgu => sgu.UserId == userId)
      .SelectMany(sgu => sgu.SecurityGroup!.SecurityGroupRoles)
      .Select(sgr => sgr.SecurityRole!.SecurityRoleName)
      .Distinct()
      .ToListAsync()
      .ConfigureAwait(false);
  }

  private async Task<bool> IsInGroupAsync(int userId, string groupName)
  {
    return await this.dbContext.SecurityGroupUsers
      .AnyAsync(sgu => sgu.UserId == userId && sgu.SecurityGroup!.SecurityGroupName == groupName) // navigation property — safe in EF LINQ expression
      .ConfigureAwait(false);
  }
}
