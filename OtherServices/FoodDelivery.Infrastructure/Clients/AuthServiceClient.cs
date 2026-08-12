using System.Net;
using System.Net.Http.Json;
using FoodDelivery.Application.Interfaces.Services;

namespace FoodDelivery.Infrastructure.Clients;

public class AuthServiceClient : IAuthServiceClient
{
    private readonly HttpClient _httpClient;

    public AuthServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    public async Task ChangeUserRoleAsync(
        Guid userId,
        string applicationType,
        CancellationToken cancellationToken = default)
    {
        var payload = new { applicationType };
        var response = await _httpClient.PutAsJsonAsync(
            $"api/internal/users/{userId}/role",
            payload,
            cancellationToken);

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
