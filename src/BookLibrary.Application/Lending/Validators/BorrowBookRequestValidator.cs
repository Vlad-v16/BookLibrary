using BookLibrary.Application.Lending.Dtos;
using FluentValidation;

namespace BookLibrary.Application.Lending.Validators;

/// <summary>
/// Валідатор оформлення видачі книги: поєднує синтаксичні обмеження (непорожні GUID, 1..30 днів)
/// із семантичною перевіркою відповідності терміну видачі політиці категорії читача.
/// </summary>
public sealed class BorrowBookRequestValidator : AbstractValidator<BorrowBookRequestDto>
{
    public BorrowBookRequestValidator(
        IMemberRepository memberRepository,
        ILoanPolicyResolver policyResolver)
    {
        RuleFor(x => x.BookId)
            .NotEmpty().WithMessage("Ідентифікатор книги (BookId) є обов'язковим.");

        RuleFor(x => x.MemberId)
            .NotEmpty().WithMessage("Ідентифікатор читача (MemberId) є обов'язковим.");

        RuleFor(x => x.DurationDays)
            .InclusiveBetween(1, 30)
            .WithMessage("Термін видачі книги має бути в межах від 1 до 30 днів.");

        // Семантична перевірка: термін видачі не може перевищувати ліміт політики читача
        RuleFor(x => x)
            .CustomAsync(async (request, context, ct) =>
            {
                if (request.MemberId == Guid.Empty || request.DurationDays is < 1 or > 30)
                {
                    return;
                }

                var member = await memberRepository.GetByIdAsync(request.MemberId, ct);
                if (member is null)
                {
                    return;
                }

                var policy = policyResolver.Resolve(member.MemberType);
                if (request.DurationDays > policy.MaxLoanDays)
                {
                    context.AddFailure(
                        nameof(BorrowBookRequestDto.DurationDays),
                        $"Для категорії читача '{member.MemberType}' максимальний термін видачі становить {policy.MaxLoanDays} днів.");
                }
            });
    }
}
