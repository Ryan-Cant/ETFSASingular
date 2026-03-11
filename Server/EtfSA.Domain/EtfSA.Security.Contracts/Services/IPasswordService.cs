namespace EtfSA.Security.Contracts.Services;

using System.Threading.Tasks;
using EtfSA.Core.Models.Dtos;
using EtfSA.Security.Models.Dtos;

public interface IPasswordService
{
  Task<ApiResponse> ForgotPasswordAsync(ForgotPasswordRequest request);

  Task<ApiResponse> UpdatePasswordAsync(UpdatePasswordRequest request);

  Task<ApiResponse> ChangePasswordAsync(ChangePasswordRequest request, int userId);

  Task<ApiResponse> ForgotUsernameAsync(ForgotUsernameRequest request);
}
