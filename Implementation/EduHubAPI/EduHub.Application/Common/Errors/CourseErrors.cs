public static partial class Errors
{
    /// <summary>Error definitions for course operations.</summary>
    public static class Course
    {
        /// <summary>Indicates that the requested course was not found.</summary>
        public static readonly Error NotFound =
            new("Course.NotFound", "Course was not found.", ErrorType.NotFound);

        /// <summary>Indicates that the target subcategory does not exist.</summary>
        public static readonly Error SubCategoryNotFound =
            new("Course.SubCategoryNotFound", "The specified subcategory does not exist.", ErrorType.NotFound);

        /// <summary>Indicates that the user does not have an instructor profile.</summary>
        public static readonly Error InstructorProfileMissing =
            new("Course.InstructorProfileMissing", "An instructor profile is required to manage courses.", ErrorType.Forbidden);

        /// <summary>Indicates that a course with existing enrollments cannot be deleted.</summary>
        public static readonly Error CannotDeleteWithEnrollments =
            new("Course.CannotDeleteWithEnrollments", "Cannot delete a course that already has student enrollments.", ErrorType.Conflict);

        /// <summary>Indicates that the requested status change is invalid for the course's current state.</summary>
        public static readonly Error InvalidStatusTransition =
            new("Course.InvalidStatusTransition", "This action is not allowed in the course's current status.", ErrorType.Conflict);

        /// <summary>Creates an error describing missing requirements before submitting a course for approval.</summary>
        /// <param name="missingItems">The list of missing course items.</param>
        /// <returns>A validation error listing all missing items.</returns>
        public static Error NotReadyForSubmission(IReadOnlyList<string> missingItems) =>
            new("Course.NotReadyForSubmission", $"Course cannot be submitted for approval. Missing: {string.Join("; ", missingItems)}.", ErrorType.Validation);
    }

    /// <summary>Error definitions for course section (module) operations.</summary>
    public static class Section
    {
        /// <summary>Indicates that the requested section was not found.</summary>
        public static readonly Error NotFound =
            new("Section.NotFound", "Section was not found.", ErrorType.NotFound);

        /// <summary>Indicates that the section IDs provided for reordering do not match the course's sections.</summary>
        public static readonly Error InvalidReorder =
            new("Section.InvalidReorder", "The provided section IDs do not match the sections of this course.", ErrorType.Validation);
    }

    /// <summary>Error definitions for lesson operations.</summary>
    public static class Lesson
    {
        /// <summary>Indicates that the requested lesson was not found.</summary>
        public static readonly Error NotFound =
            new("Lesson.NotFound", "Lesson was not found.", ErrorType.NotFound);

        /// <summary>Indicates that the lesson IDs provided for reordering do not match the section's lessons.</summary>
        public static readonly Error InvalidReorder =
            new("Lesson.InvalidReorder", "The provided lesson IDs do not match the lessons of this section.", ErrorType.Validation);
    }
}
