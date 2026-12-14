using BookCorner.Api.Models;
using BookCorner.Api.Services;
using FluentValidation;

namespace BookCorner.Api.Validators;

public class CreateBookValidator : AbstractValidator<CreateBookRequest>
{
    public CreateBookValidator(IBookService bookService)
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(100).WithMessage("Title cannot exceed 100 characters.")
            .MinimumLength(3).WithMessage("Title must be at least 3 characters long.")
            .MustAsync(async (title, cancellationToken)
                => await bookService.IsUniqueTitleAsync(title, cancellationToken))
            .WithMessage("Title must be unique.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Price must be greater than zero.");

        RuleFor(x => x.Author).NotEmpty().WithMessage("Author is required.").When(x => x.Price > 10);
    }
}
