using System;
using System.ComponentModel.DataAnnotations;

namespace TaskManagementApi.Features.Tasks.Validators;

/// <summary>
/// Custom validation attribute to ensure date is not in the past
/// </summary>
public class FutureDateAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        // TODO: Enforce that provided dates are not in the past.
        return ValidationResult.Success;
    }
}
