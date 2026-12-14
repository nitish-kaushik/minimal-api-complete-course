using System.ComponentModel.DataAnnotations;

namespace BookCorner.Api.Validations;

public class AuthorValidation(string secondProperty) : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var other = validationContext.ObjectType.GetProperty(secondProperty)?
            .GetValue(validationContext.ObjectInstance);

        if (other is int and > 10 && value is null)
        {
            return new ValidationResult("Author is required when the price is greater than 10.", new[] { validationContext.MemberName! });
        }

        return ValidationResult.Success;
    }
}
