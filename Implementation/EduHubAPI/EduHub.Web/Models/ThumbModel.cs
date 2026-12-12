namespace EduHub.Web.Models;

/// <summary>View model for the course thumbnail partial.</summary>
/// <param name="Id">The course identifier (picks a stable colour).</param>
/// <param name="Title">The course title (used as the image alt text).</param>
/// <param name="Url">The optional thumbnail URL. A broken URL falls back to the coloured placeholder.</param>
/// <param name="Category">The optional category name (picks a matching icon).</param>
/// <param name="CssClass">Extra CSS classes, e.g. a size modifier.</param>
public sealed record ThumbModel(int Id, string Title, string? Url, string? Category = null, string CssClass = "");
