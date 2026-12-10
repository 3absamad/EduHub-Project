
using System.Net.Http.Headers;
using System.Net.Http.Json;
using EduHub.Application.Common.DTOs.CategoryDtos;
using Microsoft.AspNetCore.Authentication;

namespace EduHub.Web.Services;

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

    private async Task<HttpRequestMessage> CreateAuthorizedRequestAsync(
        HttpMethod method,
        string url)
    {
        var request = new HttpRequestMessage(method, url);

        var httpContext = _httpContextAccessor.HttpContext;
        var token = httpContext is not null
            ? await httpContext.GetTokenAsync("access_token")
              ?? httpContext.Session.GetString("AccessToken")
            : null;

        if (!string.IsNullOrEmpty(token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        return request;
    }

    public async Task<List<CategoryDto>> GetCategoriesAsync(
        CancellationToken ct = default)
    {
        using var request = await CreateAuthorizedRequestAsync(
            HttpMethod.Get,
            "api/categories");

        using var response = await _httpClient.SendAsync(request, ct);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<CategoryDto>>(
            cancellationToken: ct) ?? new List<CategoryDto>();
    }

    public async Task<CategoryDto?> GetCategoryByIdAsync(
        int id,
        CancellationToken ct = default)
    {
        using var request = await CreateAuthorizedRequestAsync(
            HttpMethod.Get,
            $"api/categories/{id}");

        using var response = await _httpClient.SendAsync(request, ct);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<CategoryDto>(
            cancellationToken: ct);
    }

    public async Task<int> CreateCategoryAsync(
        CreateCategoryDto dto,
        CancellationToken ct = default)
    {
        using var request = await CreateAuthorizedRequestAsync(
            HttpMethod.Post,
            "api/admin/categories");

        request.Content = JsonContent.Create(dto);

        using var response = await _httpClient.SendAsync(request, ct);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<CategoryIdResponse>(
            cancellationToken: ct);

        return result?.Id
            ?? throw new InvalidOperationException(
                "The API did not return a category ID.");
    }

    public async Task UpdateCategoryAsync(
        int id,
        UpdateCategoryDto dto,
        CancellationToken ct = default)
    {
        using var request = await CreateAuthorizedRequestAsync(
            HttpMethod.Put,
            $"api/admin/categories/{id}");

        request.Content = JsonContent.Create(dto);

        using var response = await _httpClient.SendAsync(request, ct);

        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteCategoryAsync(
        int id,
        CancellationToken ct = default)
    {
        using var request = await CreateAuthorizedRequestAsync(
            HttpMethod.Delete,
            $"api/admin/categories/{id}");

        using var response = await _httpClient.SendAsync(request, ct);

        response.EnsureSuccessStatusCode();
    }

    public async Task<int> CreateSubCategoryAsync(
        int categoryId,
        CreateSubCategoryDto dto,
        CancellationToken ct = default)
    {
        using var request = await CreateAuthorizedRequestAsync(
            HttpMethod.Post,
            $"api/admin/categories/{categoryId}/subcategories");

        request.Content = JsonContent.Create(dto);

        using var response = await _httpClient.SendAsync(request, ct);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<CategoryIdResponse>(
            cancellationToken: ct);

        return result?.Id
            ?? throw new InvalidOperationException(
                "The API did not return a subcategory ID.");
    }

    public async Task UpdateSubCategoryAsync(
        int id,
        UpdateSubCategoryDto dto,
        CancellationToken ct = default)
    {
        using var request = await CreateAuthorizedRequestAsync(
            HttpMethod.Put,
            $"api/admin/subcategories/{id}");

        request.Content = JsonContent.Create(dto);

        using var response = await _httpClient.SendAsync(request, ct);

        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteSubCategoryAsync(
        int id,
        CancellationToken ct = default)
    {
        using var request = await CreateAuthorizedRequestAsync(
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
