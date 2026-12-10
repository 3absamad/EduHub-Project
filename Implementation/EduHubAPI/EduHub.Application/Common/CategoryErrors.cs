namespace EduHub.Application.Common
{
    /// <summary>Error definitions for category and subcategory operations.</summary>
    public static class CategoryErrors
    {
        /// <summary>Indicates that the requested category was not found.</summary>
        public static readonly Error CategoryNotFound =
            new("Category.NotFound", "Category was not found.", ErrorType.NotFound);

        /// <summary>Indicates that a category with the same name already exists.</summary>
        public static readonly Error DuplicateCategoryName =
            new("Category.DuplicateName", "A category with this name already exists.", ErrorType.Conflict);

        /// <summary>Indicates that the requested subcategory was not found.</summary>
        public static readonly Error SubCategoryNotFound =
            new("SubCategory.NotFound", "Subcategory was not found.", ErrorType.NotFound);

        /// <summary>Indicates that a subcategory with the same name already exists in the category.</summary>
        public static readonly Error DuplicateSubCategoryName =
            new("SubCategory.DuplicateName", "A subcategory with this name already exists in this category.", ErrorType.Conflict);
    }
}
