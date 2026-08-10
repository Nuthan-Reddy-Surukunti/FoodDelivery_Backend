namespace AuthService.Application.DTOs;

public class ForgotPasswordResponse
{
    public string Email { get; set; } = string.Empty;

    public string Token { get; set; } = string.Empty;
}
