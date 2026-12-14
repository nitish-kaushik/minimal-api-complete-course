using System.ComponentModel.DataAnnotations;
using BookCorner.Api.Validations;
using Microsoft.Extensions.Validation;

namespace BookCorner.Api.Models;

public class CreateBookRequest //: IAsyncValidatableObject
{
    // [UniqueTitle]
    // [Required(ErrorMessage = "Title is required."),
    //  StringLength(100, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 100 characters.")]
    public string Title { get; set; } = null!;
    //[Required(ErrorMessage = "Description is required.")]
    public string Description { get; set; } = null!;
    public int Price { get; set; }
    //public int AuthorId { get; set; }
    //[AuthorValidation(nameof(Price))]
    public CreateAuthor? Author { get; set; } = null!;

    // public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    // {
    //     if (Price > 10 && Author is null)
    //     {
    //         yield return new ValidationResult("Author is required when the price is greater than 10.", [nameof(Author)]);
    //     }
    // }
    //
    // public IAsyncEnumerable<ValidationResult> ValidateAsync(ValidationContext validationContext,
    //     CancellationToken cancellationToken = new CancellationToken())
    // {
    //     throw new NotImplementedException();
    // }
}

public class CreateAuthor
{
    public string Name { get; set; } = null!;
    //[EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; } = null!;
}


public class UpdateBookRequest
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int Price { get; set; }
    //public int AuthorId { get; set; }
    public UpdateAuthor Author { get; set; } = null!;
}

public class UpdateAuthor
{
    public string Name { get; set; } = null!;
}
