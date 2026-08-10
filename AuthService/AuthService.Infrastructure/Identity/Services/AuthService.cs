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

    var token = await _jwtTokenService.GenerateTokenAsync(user);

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
}