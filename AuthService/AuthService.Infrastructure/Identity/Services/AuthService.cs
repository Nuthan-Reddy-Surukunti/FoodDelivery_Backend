using AuthService.Application.DTOs;
using AuthService.Application.DTOs.Common;
using AuthService.Application.Interfaces;
using AuthService.Domain.Constants;
using AuthService.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace AuthService.Infrastructure.Identity.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IConfiguration _configuration;

    public AuthService(UserManager<ApplicationUser> userManager,IJwtTokenService jwtTokenService,IConfiguration configuration)
    {
        _userManager = userManager;
        _jwtTokenService = jwtTokenService;
        _configuration = configuration;
    }

    public async Task<ApiResponse<RegisterResponse>> RegisterAsync(RegisterRequest request)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);

        if (existingUser != null)
        {
            return ApiResponse<RegisterResponse>.FailureResponse(
                "A user with this email already exists.");
        }

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            return ApiResponse<RegisterResponse>.FailureResponse(
                string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        await _userManager.AddToRoleAsync(user, Roles.Customer);

        var response = new RegisterResponse
        {
            UserId = user.Id,
            FullName = $"{user.FirstName} {user.LastName}",
            Email = user.Email!
        };

        return ApiResponse<RegisterResponse>.SuccessResponse(
            response,
            "User registered successfully.");
    }
    public async Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null)
        {
            return ApiResponse<LoginResponse>.FailureResponse(
                "Invalid email or password.");
        }

        var passwordValid = await _userManager.CheckPasswordAsync(
            user,
            request.Password);

        if (!passwordValid)
        {
            return ApiResponse<LoginResponse>.FailureResponse(
                "Invalid email or password.");
        }
        var roles = await _userManager.GetRolesAsync(user);
        var token = await _jwtTokenService.GenerateTokenAsync(user,roles);

        var response = new LoginResponse
        {
            UserId = user.Id,
            FullName = $"{user.FirstName} {user.LastName}",
            Email = user.Email!,
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddMinutes(
                int.Parse(_configuration["JwtSettings:ExpiryMinutes"]!))
        };

        return ApiResponse<LoginResponse>.SuccessResponse(
            response,
            "Login successful.");
    }
    public async Task<ApiResponse<MeResponse>> GetCurrentUserAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user == null)
        {
            return ApiResponse<MeResponse>.FailureResponse("User not found.");
        }

        var roles = await _userManager.GetRolesAsync(user);

        var response = new MeResponse
        {
            UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email!,
            Roles = roles
        };

        return ApiResponse<MeResponse>.SuccessResponse(response);
    }

    public async Task<ApiResponse<string>> ChangePasswordAsync(Guid userId, ChangePasswordRequest request)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user == null)
        {
            return ApiResponse<string>.FailureResponse("User not found.");
        }

        var result = await _userManager.ChangePasswordAsync(
            user,
            request.CurrentPassword,
            request.NewPassword);

        if (!result.Succeeded)
        {
            return ApiResponse<string>.FailureResponse(
                string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        return ApiResponse<string>.SuccessResponse(
            "Password changed successfully.",
            "Password changed successfully.");
    }

    public async Task<ApiResponse<ForgotPasswordResponse>> ForgotPasswordAsync(ForgotPasswordRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null)
        {
            return ApiResponse<ForgotPasswordResponse>.FailureResponse(
                "User with this email does not exist.");
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        var response = new ForgotPasswordResponse
        {
            Email = user.Email!,
            Token = token
        };

        return ApiResponse<ForgotPasswordResponse>.SuccessResponse(
            response,
            "Password reset token generated successfully.");
    }

    public async Task<ApiResponse<string>> ResetPasswordAsync(ResetPasswordRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null)
        {
            return ApiResponse<string>.FailureResponse(
                "User with this email does not exist.");
        }
        
        var isSamePassword = await _userManager.CheckPasswordAsync(
            user,
            request.NewPassword);
        
        if (isSamePassword)
        {
            return ApiResponse<string>.FailureResponse(
                "New password must be different from the current password.");
        }
        
        var result = await _userManager.ResetPasswordAsync(
            user,
            request.Token,
            request.NewPassword);
        
        if (!result.Succeeded)
        {
            return ApiResponse<string>.FailureResponse(
                string.Join(", ", result.Errors.Select(e => e.Description)));
        }
        
        return ApiResponse<string>.SuccessResponse(
            "Success",
            "Password reset successfully.");
    }
}