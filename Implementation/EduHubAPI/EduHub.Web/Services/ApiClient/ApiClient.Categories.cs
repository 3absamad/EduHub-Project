
using System.Net.Http.Headers;
using System.Net.Http.Json;
using EduHub.Application.Common.DTOs.CategoryDtos;
using Microsoft.AspNetCore.Http;

namespace EduHub.Web.Services.ApiClient
{
    public class ApiClientCategories
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ApiClientCategories(
            IHttpClientFactory httpClientFactory,
            IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClientFactory.CreateClient("EduHubApi");
            _httpContextAccessor = httpContextAccessor;
        }

        private HttpRequestMessage CreateAuthorizedRequest(
            HttpMethod method,
            string url)
        {
            var request = new HttpRequestMessage(method, url);

            var token = _httpContextAccessor.HttpContext?
                .Session.GetString("AccessToken");

            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            return request;
        }

        // Get all categories
        public async Task<List<CategoryDto>> GetCategoriesAsync(
            CancellationToken ct = default)
        {
            return await _httpClient.GetFromJsonAsync<List<CategoryDto>>(
                "api/categories",
                ct) ?? new List<CategoryDto>();
        }

        // Get category by ID
        public async Task<CategoryDto?> GetCategoryByIdAsync(
            int id,
            CancellationToken ct = default)
        {
            var response = await _httpClient.GetAsync(
                $"api/categories/{id}",
                ct);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<CategoryDto>(
                cancellationToken: ct);
        }

        // Create category
        public async Task<int> CreateCategoryAsync(
            CreateCategoryDto dto,
            CancellationToken ct = default)
        {
            using var request = CreateAuthorizedRequest(
                HttpMethod.Post,
                "api/admin/categories");

            request.Content = JsonContent.Create(dto);

            using var response = await _httpClient.SendAsync(request, ct);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<CategoryIdResponse>(
                cancellationToken: ct);

            return result?.Id ?? 0;
        }

        // Update category
        public async Task UpdateCategoryAsync(
            int id,
            UpdateCategoryDto dto,
            CancellationToken ct = default)
        {
            using var request = CreateAuthorizedRequest(
                HttpMethod.Put,
                $"api/admin/categories/{id}");

            request.Content = JsonContent.Create(dto);

            using var response = await _httpClient.SendAsync(request, ct);
            response.EnsureSuccessStatusCode();
        }

        // Delete category
        public async Task DeleteCategoryAsync(
            int id,
            CancellationToken ct = default)
        {
            using var request = CreateAuthorizedRequest(
                HttpMethod.Delete,
                $"api/admin/categories/{id}");

            using var response = await _httpClient.SendAsync(request, ct);
            response.EnsureSuccessStatusCode();
        }

        // Create subcategory
        public async Task<int> CreateSubCategoryAsync(
            int categoryId,
            CreateSubCategoryDto dto,
            CancellationToken ct = default)
        {
            using var request = CreateAuthorizedRequest(
                HttpMethod.Post,
                $"api/admin/categories/{categoryId}/subcategories");

            request.Content = JsonContent.Create(dto);

            using var response = await _httpClient.SendAsync(request, ct);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<CategoryIdResponse>(
                cancellationToken: ct);

            return result?.Id ?? 0;
        }

        // Update subcategory
        public async Task UpdateSubCategoryAsync(
            int id,
            UpdateSubCategoryDto dto,
            CancellationToken ct = default)
        {
            using var request = CreateAuthorizedRequest(
                HttpMethod.Put,
                $"api/admin/subcategories/{id}");

            request.Content = JsonContent.Create(dto);

            using var response = await _httpClient.SendAsync(request, ct);
            response.EnsureSuccessStatusCode();
        }

        // Delete subcategory
        public async Task DeleteSubCategoryAsync(
            int id,
            CancellationToken ct = default)
        {
            using var request = CreateAuthorizedRequest(
                HttpMethod.Delete,
                $"api/admin/subcategories/{id}");

            using var response = await _httpClient.SendAsync(request, ct);
            response.EnsureSuccessStatusCode();
        }

        private class CategoryIdResponse
        {
            public int Id { get; set; }
        }
    }
}
