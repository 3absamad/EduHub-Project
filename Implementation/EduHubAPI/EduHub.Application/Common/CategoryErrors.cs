namespace EduHub.Application.Common
{
    public static class CategoryErrors
    {
        public static readonly Error CategoryNotFound =
            new("Category.NotFound", "Category was not found.", ErrorType.NotFound);

        public static readonly Error DuplicateCategoryName =
            new("Category.DuplicateName", "A category with this name already exists.", ErrorType.Conflict);

        public static readonly Error SubCategoryNotFound =
            new("SubCategory.NotFound", "Subcategory was not found.", ErrorType.NotFound);

        public static readonly Error DuplicateSubCategoryName =
            new("SubCategory.DuplicateName", "A subcategory with this name already exists in this category.", ErrorType.Conflict);
    }
}
