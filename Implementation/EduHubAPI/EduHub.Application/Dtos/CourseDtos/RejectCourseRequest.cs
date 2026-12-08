namespace EduHub.Application.Dtos.CourseDtos;

/// <summary>Request payload for rejecting a pending course with a mandatory reason.</summary>
/// <param name="Reason">Explanation of why the course was rejected.</param>
public sealed record RejectCourseRequest(string Reason);
