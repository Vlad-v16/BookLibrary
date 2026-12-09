using BookLibrary.Application.Catalog.Dtos;
using FluentValidation;

namespace BookLibrary.Application.Catalog.Validators;

/// <summary>
/// Синтаксичний валідатор для поповнення фонду примірників книги.
/// </summary>
public sealed class AddBookCopiesRequestValidator : AbstractValidator<AddBookCopiesRequestDto>
{
    public AddBookCopiesRequestValidator()
    {
        RuleFor(x => x.Count)
            .InclusiveBetween(1, 100)
            .WithMessage("Кількість додаткових примірників має бути від 1 до 100.");
    }
}
