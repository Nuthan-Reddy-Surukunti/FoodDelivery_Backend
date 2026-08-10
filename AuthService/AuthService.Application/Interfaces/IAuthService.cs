using AuthService.Application.DTOs;
using AuthService.Application.DTOs.Common;

namespace AuthService.Application.Interfaces;

public interface IAuthService
{
    Task<ApiResponse<RegisterResponse>> RegisterAsync(RegisterRequest request);

    Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request);
    
    Task<ApiResponse<MeResponse>> GetCurrentUserAsync(Guid userId);

    Task<ApiResponse<string>> ChangePasswordAsync(Guid userId, ChangePasswordRequest request);

    Task<ApiResponse<ForgotPasswordResponse>> ForgotPasswordAsync(ForgotPasswordRequest request);

    Task<ApiResponse<string>> ResetPasswordAsync(ResetPasswordRequest request);
}