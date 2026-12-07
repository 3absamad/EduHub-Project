
using System.Net.Http.Json;
using EduHub.Application.Auth;

namespace EduHub.Web.Services
{
    public class AuthApiClient
    {
        private readonly HttpClient _httpClient;

        public AuthApiClient(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("EduHubApi");
        }

        public async Task<AuthResponse?> LoginAsync(
            LoginRequest request,
            CancellationToken ct = default)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/auth/login",
                request,
                ct);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<AuthResponse>(
                cancellationToken: ct);
        }
    }
}
