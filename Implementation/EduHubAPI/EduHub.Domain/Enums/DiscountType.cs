namespace EduHub.Domain.Enums;

/// <summary>
/// this enum represents the different types of discounts that can be applied to courses or services 
/// within the EduHub platform.
/// </summary>
public enum DiscountType
{
    /// <summary>Reduces the course price by a percentage of the original amount.</summary>
    Percentage,
    /// <summary>Reduces the course price by a fixed monetary amount.</summary>
    FixedAmount
}