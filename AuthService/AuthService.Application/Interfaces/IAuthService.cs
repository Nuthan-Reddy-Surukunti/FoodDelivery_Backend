using AuthService.Application.DTOs;
using AuthService.Application.DTOs.Common;

namespace AuthService.Application.Interfaces;

public interface IAuthService
{
    Task<ApiResponse<RegisterResponse>> RegisterAsync(RegisterRequest request);

    Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request);
}