using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RecipeBook.Application;

[System.AttributeUsage(System.AttributeTargets.Parameter | System.AttributeTargets.Property)]
public sealed class NotNullOrEmptyItemsAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not IEnumerable<string> collection)
        {
            // Let [Required] or other attributes handle null / wrong type.
            return ValidationResult.Success;
        }

        var hasAny = false;
        foreach (var item in collection)
        {
            hasAny = true;
            if (string.IsNullOrWhiteSpace(item))
            {
                return new ValidationResult(
                    ErrorMessage ?? $"{validationContext.MemberName} cannot contain null, empty, or whitespace items.");
            }
        }

        if (!hasAny)
        {
            return new ValidationResult(
                ErrorMessage ?? $"{validationContext.MemberName} must contain at least one item.");
        }

        return ValidationResult.Success;
    }
}
