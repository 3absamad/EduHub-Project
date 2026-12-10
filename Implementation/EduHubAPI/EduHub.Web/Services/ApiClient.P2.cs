
using System.Net.Http.Headers;
using System.Net.Http.Json;
using EduHub.Application.Dtos.P2Dtos;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;

namespace EduHub.Web.Services;

public sealed partial class ApiClient
{
    // =========================
    // Analytics
    // =========================

    /// <summary>Gets instructor analytics metrics, optionally filtered to a single course.</summary>
    public Task<ApiResult<InstructorAnalyticsResponse>> GetInstructorAnalyticsAsync(
        int? courseId = null)
    {
        var url = "api/analytics/instructor";

        if (courseId.HasValue)
            url += $"?courseId={courseId.Value}";

        return Send<InstructorAnalyticsResponse>(
            HttpMethod.Get, url, withToken: true);
    }

    /// <summary>Gets platform-wide analytics metrics for administrators.</summary>
    public Task<ApiResult<AdminAnalyticsResponse>> GetAdminAnalyticsAsync()
    {
        return Send<AdminAnalyticsResponse>(
            HttpMethod.Get, "api/analytics/admin", withToken: true);
    }

    // =========================
    // Reviews
    // =========================

    /// <summary>Gets paged reviews and rating summary for a course.</summary>
    public Task<ApiResult<ReviewSummaryResponse>> GetReviewsAsync(
        int courseId,
        int page = 1)
    {
        return Send<ReviewSummaryResponse>(
            HttpMethod.Get,
            $"api/courses/{courseId}/reviews?page={page}&pageSize=10");
    }

    /// <summary>Creates a review for a course.</summary>
    public Task<ApiResult<ReviewResponse>> CreateReviewAsync(
        int courseId,
        int ratingValue,
        string comment)
    {
        var request = new ReviewRequest(ratingValue, comment);

        return Send<ReviewResponse>(
            HttpMethod.Post,
            $"api/courses/{courseId}/reviews",
            request,
            withToken: true);
    }

    /// <summary>Updates an existing review.</summary>
    public Task<ApiResult<ReviewResponse>> UpdateReviewAsync(
        int id,
        int ratingValue,
        string comment)
    {
        var request = new ReviewRequest(ratingValue, comment);

        return Send<ReviewResponse>(
            HttpMethod.Put,
            $"api/reviews/{id}",
            request,
            withToken: true);
    }

    /// <summary>Deletes a review.</summary>
    public Task<ApiResult<object>> DeleteReviewAsync(int id)
    {
        return Send<object>(
            HttpMethod.Delete,
            $"api/reviews/{id}",
            withToken: true);
    }

    /// <summary>Gets the current student's review for a course.</summary>
    public Task<ApiResult<ReviewSummaryResponse>> GetMyReviewAsync(
        int courseId)
    {
        return Send<ReviewSummaryResponse>(
            HttpMethod.Get,
            $"api/courses/{courseId}/reviews/mine",
            withToken: true);
    }

    // =========================
    // Announcements
    // =========================

    /// <summary>Gets all announcements for a course.</summary>
    public Task<ApiResult<List<AnnouncementResponse>>> GetAnnouncementsAsync(
        int courseId)
    {
        return Send<List<AnnouncementResponse>>(
            HttpMethod.Get,
            $"api/courses/{courseId}/announcements",
            withToken: true);
    }

    /// <summary>Publishes a new announcement for a course.</summary>
    public Task<ApiResult<AnnouncementResponse>> CreateAnnouncementAsync(
        int courseId,
        string title,
        string message)
    {
        var request = new AnnouncementRequest(title, message);

        return Send<AnnouncementResponse>(
            HttpMethod.Post,
            $"api/courses/{courseId}/announcements",
            request,
            withToken: true);
    }

    // =========================
    // Profile
    // =========================

    /// <summary>Gets the current user's profile.</summary>
    public Task<ApiResult<ProfileResponse>> GetProfileAsync()
    {
        return Send<ProfileResponse>(
            HttpMethod.Get, "api/profile", withToken: true);
    }

    /// <summary>Updates the current user's profile.</summary>
    public Task<ApiResult<ProfileResponse>> UpdateProfileAsync(
        object request)
    {
        return Send<ProfileResponse>(
            HttpMethod.Put,
            "api/profile",
            request,
            withToken: true);
    }

    /// <summary>Changes the current user's password.</summary>
    public Task<ApiResult<object>> ChangePasswordAsync(
        string currentPassword,
        string newPassword)
    {
        var request = new ChangePasswordRequest(
            currentPassword,
            newPassword);

        return Send<object>(
            HttpMethod.Post,
            "api/profile/change-password",
            request,
            withToken: true);
    }

    // =========================
    // Videos
    // =========================

    /// <summary>Uploads a video file for a lesson.</summary>
    public async Task<ApiResult<VideoResponse>> UploadLessonVideoAsync(
        int lessonId,
        IFormFile file)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"api/lessons/{lessonId}/video");

        using var content = new MultipartFormDataContent();
        await using var fileStream = file.OpenReadStream();

        var fileContent = new StreamContent(fileStream);

        if (!string.IsNullOrWhiteSpace(file.ContentType))
        {
            fileContent.Headers.ContentType =
                new MediaTypeHeaderValue(file.ContentType);
        }

        content.Add(fileContent, "file", file.FileName);
        request.Content = content;

        var token = await accessor.HttpContext?
            .GetTokenAsync("access_token");

        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        using var response = await http.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            return new ApiResult<VideoResponse>(
                (int)response.StatusCode,
                default,
                await ErrorAsync(response));
        }

        var data = await response.Content
            .ReadFromJsonAsync<VideoResponse>();

        return new ApiResult<VideoResponse>(
            (int)response.StatusCode,
            data,
            null);
    }

    /// <summary>Deletes the video attached to a lesson.</summary>
    public Task<ApiResult<object>> DeleteLessonVideoAsync(int lessonId)
    {
        return Send<object>(
            HttpMethod.Delete,
            $"api/lessons/{lessonId}/video",
            withToken: true);
    }

    /// <summary>Gets a temporary playback stream URL for a lesson video.</summary>
    public Task<ApiResult<VideoStreamResponse>> GetLessonVideoStreamAsync(
        int lessonId)
    {
        return Send<VideoStreamResponse>(
            HttpMethod.Get,
            $"api/lessons/{lessonId}/stream",
            withToken: true);
    }
}
