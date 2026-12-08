public static partial class Errors
{
    /// <summary>Error definitions for course operations.</summary>
    public static class Course
    {
        public static readonly Error NotFound =
            new("Course.NotFound", "Course was not found.", ErrorType.NotFound);

        public static readonly Error SubCategoryNotFound =
            new("Course.SubCategoryNotFound", "The specified subcategory does not exist.", ErrorType.NotFound);

        public static readonly Error InstructorProfileMissing =
            new("Course.InstructorProfileMissing", "An instructor profile is required to manage courses.", ErrorType.Forbidden);

        public static readonly Error CannotDeleteWithEnrollments =
            new("Course.CannotDeleteWithEnrollments", "Cannot delete a course that already has student enrollments.", ErrorType.Conflict);

        public static readonly Error InvalidStatusTransition =
            new("Course.InvalidStatusTransition", "This action is not allowed in the course's current status.", ErrorType.Conflict);

        public static Error NotReadyForSubmission(IReadOnlyList<string> missingItems) =>
            new("Course.NotReadyForSubmission", $"Course cannot be submitted for approval. Missing: {string.Join("; ", missingItems)}.", ErrorType.Validation);
    }

    /// <summary>Error definitions for course section (module) operations.</summary>
    public static class Section
    {
        public static readonly Error NotFound =
            new("Section.NotFound", "Section was not found.", ErrorType.NotFound);

        public static readonly Error InvalidReorder =
            new("Section.InvalidReorder", "The provided section IDs do not match the sections of this course.", ErrorType.Validation);
    }

    /// <summary>Error definitions for lesson operations.</summary>
    public static class Lesson
    {
        public static readonly Error NotFound =
            new("Lesson.NotFound", "Lesson was not found.", ErrorType.NotFound);

        public static readonly Error InvalidReorder =
            new("Lesson.InvalidReorder", "The provided lesson IDs do not match the lessons of this section.", ErrorType.Validation);
    }
}
