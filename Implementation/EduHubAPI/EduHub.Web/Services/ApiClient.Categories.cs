
using System.Net.Http.Headers;
using System.Net.Http.Json;
using EduHub.Application.Common.DTOs.CategoryDtos;
using Microsoft.AspNetCore.Authentication;

namespace EduHub.Web.Services;

/// <summary>HTTP client for reading and administering course categories and subcategories.</summary>
public class ApiClientCategories
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;

    /// <summary>Initializes a new instance of <see cref="ApiClientCategories"/>.</summary>
    /// <param name="httpClientFactory">The HTTP client factory.</param>
    /// <param name="httpContextAccessor">The HTTP context accessor.</param>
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

    /// <summary>Gets all categories and their subcategories.</summary>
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

    /// <summary>Gets a single category by identifier.</summary>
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

    /// <summary>Creates a new category and returns its identifier.</summary>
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

    /// <summary>Updates an existing category.</summary>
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

    /// <summary>Deletes a category by identifier.</summary>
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

    /// <summary>Creates a subcategory under a parent category and returns its identifier.</summary>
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

    /// <summary>Updates an existing subcategory.</summary>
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

    /// <summary>Deletes a subcategory by identifier.</summary>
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
