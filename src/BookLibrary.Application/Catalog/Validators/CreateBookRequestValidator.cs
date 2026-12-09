using BookLibrary.Application.Catalog.Dtos;
using BookLibrary.Domain.Catalog;
using FluentValidation;

namespace BookLibrary.Application.Catalog.Validators;

/// <summary>
/// Валідатор команди створення книги: поєднує синтаксичні перевірки (довжина, формат ISBN, діапазон)
/// та семантичну перевірку унікальності ISBN із доступом до БД (MustAsync).
/// </summary>
public sealed class CreateBookRequestValidator : AbstractValidator<CreateBookRequestDto>
{
    public CreateBookRequestValidator(IBookRepository bookRepository)
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Назва книги є обов'язковою.")
            .MinimumLength(2).WithMessage("Назва книги має містити щонайменше 2 символи.")
            .MaximumLength(200).WithMessage("Назва книги не може перевищувати 200 символів.");

        RuleFor(x => x.Author)
            .NotEmpty().WithMessage("Автор книги є обов'язковим.")
            .MinimumLength(2).WithMessage("Ім'я автора має містити щонайменше 2 символи.")
            .MaximumLength(200).WithMessage("Ім'я автора не може перевищувати 200 символів.");

        RuleFor(x => x.Isbn)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("ISBN книги є обов'язковим.")
            .Must(BeValidIsbnFormat).WithMessage("Некоректний формат ISBN. Очікується ISBN-10 або ISBN-13.")
            .MustAsync(async (rawIsbn, ct) =>
            {
                var isbn = Isbn.Create(rawIsbn);
                var existing = await bookRepository.GetByIsbnAsync(isbn, ct);
                return existing is null;
            }).WithMessage("Книга з таким ISBN вже існує в каталозі.");

        RuleFor(x => x.TotalCopies)
            .InclusiveBetween(1, 500)
            .WithMessage("Кількість примірників має бути в межах від 1 до 500.");
    }

    private static bool BeValidIsbnFormat(string? rawIsbn)
    {
        if (string.IsNullOrWhiteSpace(rawIsbn))
        {
            return false;
        }

        var normalized = rawIsbn.Replace("-", string.Empty).Replace(" ", string.Empty).Trim().ToUpperInvariant();
        var isValidIsbn13 = normalized.Length == 13 && normalized.All(char.IsDigit);
        var isValidIsbn10 = normalized.Length == 10
            && normalized[..9].All(char.IsDigit)
            && (char.IsDigit(normalized[9]) || normalized[9] == 'X');

        return isValidIsbn13 || isValidIsbn10;
    }
}
