using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FoodDelivery.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;

namespace FoodDelivery.Infrastructure.Clients;

public class AuthServiceClient : IAuthServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthServiceClient(
        HttpClient httpClient,
        IHttpContextAccessor httpContextAccessor)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
    }

    public async Task ChangeUserRoleAsync(
        Guid userId,
        string applicationType,
        CancellationToken cancellationToken = default)
    {
        var payload = new { applicationType };

        using var request = new HttpRequestMessage(HttpMethod.Put, $"api/internal/users/{userId}/role")
        {
            Content = JsonContent.Create(payload)
        };

        var authHeader = _httpContextAccessor.HttpContext?.Request.Headers["Authorization"].FirstOrDefault();
        if (!string.IsNullOrEmpty(authHeader) && AuthenticationHeaderValue.TryParse(authHeader, out var parsedAuthHeader))
        {
            request.Headers.Authorization = parsedAuthHeader;
        }

        var response = await _httpClient.SendAsync(request, cancellationToken);

        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new KeyNotFoundException(
                $"User with ID '{userId}' was not found in AuthService. Details: {responseContent}");
        }

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            throw new InvalidOperationException(
                $"AuthService role update rejected: {responseContent}");
        }

        throw new HttpRequestException(
            $"AuthService returned status code {(int)response.StatusCode} ({response.StatusCode}): {responseContent}");
    }
}
