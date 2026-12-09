using BookLibrary.Application.Lending.Dtos;
using BookLibrary.Domain.Lending;
using FluentValidation;

namespace BookLibrary.Application.Lending.Validators;

/// <summary>
/// Валідатор реєстрації читача: перевіряє ім'я, формат Email, допустиму категорію
/// та унікальність Email у базі даних (семантична перевірка).
/// </summary>
public sealed class RegisterMemberRequestValidator : AbstractValidator<RegisterMemberRequestDto>
{
    public RegisterMemberRequestValidator(IMemberRepository memberRepository)
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Ім'я читача є обов'язковим.")
            .MinimumLength(2).WithMessage("Ім'я читача має містити щонайменше 2 символи.")
            .MaximumLength(150).WithMessage("Ім'я читача не може перевищувати 150 символів.");

        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Email читача є обов'язковим.")
            .EmailAddress().WithMessage("Некоректний формат електронної пошти.")
            .MaximumLength(255).WithMessage("Email не може перевищувати 255 символів.")
            .MustAsync(async (rawEmail, ct) =>
            {
                var email = Email.Create(rawEmail);
                var existing = await memberRepository.GetByEmailAsync(email, ct);
                return existing is null;
            }).WithMessage("Читач із такою електронною поштою вже зареєстрований.");

        RuleFor(x => x.MemberType)
            .NotEmpty().WithMessage("Категорія читача є обов'язковою.")
            .Must(type => Enum.TryParse<MemberType>(type, ignoreCase: true, out _))
            .WithMessage("Невідома категорія читача. Доступні значення: Standard, Student, Researcher.");
    }
}
