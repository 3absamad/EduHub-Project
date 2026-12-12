namespace EduHub.Application.Common;

/// <summary>Represents a page of results and its pagination metadata.</summary>
/// <typeparam name="T">The item type in the page.</typeparam>
public sealed record PagedList<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
