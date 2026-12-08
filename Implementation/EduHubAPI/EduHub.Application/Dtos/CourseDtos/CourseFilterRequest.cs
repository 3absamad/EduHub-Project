namespace EduHub.Application.Dtos.CourseDtos;

/// <summary>Query parameters for searching, filtering, sorting, and paginating published courses.</summary>
public sealed class CourseFilterRequest
{
    /// <summary>Optional search text matched against course title and description.</summary>
    public string? Search { get; init; }

    /// <summary>Optional parent category identifier filter.</summary>
    public int? CategoryId { get; init; }

    /// <summary>Optional subcategory identifier filter.</summary>
    public int? SubCategoryId { get; init; }

    /// <summary>Optional minimum price filter.</summary>
    public decimal? MinPrice { get; init; }

    /// <summary>Optional maximum price filter.</summary>
    public decimal? MaxPrice { get; init; }

    /// <summary>Optional difficulty level filter.</summary>
    public CourseLevel? Level { get; init; }

    /// <summary>Optional minimum average rating filter (0 to 5).</summary>
    public double? MinRating { get; init; }

    /// <summary>Optional sort order: price_asc, price_desc, rating, or newest (default).</summary>
    public string? SortBy { get; init; }

    /// <summary>1-based page number (default 1).</summary>
    public int Page { get; init; } = 1;

    /// <summary>Page size between 1 and 50 (default 12).</summary>
    public int PageSize { get; init; } = 12;
}
