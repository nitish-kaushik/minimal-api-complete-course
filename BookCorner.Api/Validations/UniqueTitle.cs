using System.ComponentModel.DataAnnotations;
using BookCorner.Api.Data;
using BookCorner.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace BookCorner.Api.Validations;

public class UniqueTitle : AsyncValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        throw new InvalidOperationException("UniqueTitle validation can only be used as an asynchronous validation.");
    }

    protected override async Task<ValidationResult?> IsValidAsync(object? value,
        ValidationContext validationContext,
        CancellationToken cancellationToken)
    {
        if (value is not string title)
        {
            return new ValidationResult("Title must be a string.", new[] { validationContext.MemberName! });
        }

        var bookService = validationContext.GetRequiredService<IBookService>();

        var isUnique = await bookService.IsUniqueTitleAsync(title, cancellationToken);

        if (!isUnique)
        {
            return new ValidationResult("Title must be unique.", new[] { validationContext.MemberName! });
        }

        return ValidationResult.Success;
    }
}
