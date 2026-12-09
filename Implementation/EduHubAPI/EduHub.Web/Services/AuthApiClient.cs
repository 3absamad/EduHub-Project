
using System.Net.Http.Json;
using EduHub.Application.Auth;

namespace EduHub.Web.Services
{
    /// <summary>Provides authentication calls for the web application.</summary>
    public class AuthApiClient
    {
        private readonly HttpClient _httpClient;

        /// <summary>Initializes the authentication API client.</summary>
        /// <param name="httpClientFactory">The HTTP client factory.</param>
        public AuthApiClient(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("EduHubApi");
        }

        /// <summary>Authenticates a user.</summary>
        /// <param name="request">The login request.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The authentication response, or <see langword="null"/> when authentication fails.</returns>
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
