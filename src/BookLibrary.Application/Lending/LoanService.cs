using BookLibrary.Application.Common;
using BookLibrary.Application.Events;
using BookLibrary.Application.Lending.Contracts;
using BookLibrary.Domain.Common;
using BookLibrary.Domain.Lending;
using BookLibrary.Domain.Lending.Events;
using BookLibrary.Domain.Lending.Policies;

namespace BookLibrary.Application.Lending;

/// <summary>
/// Сервіс прикладного рівня з єдиною відповідальністю (SRP) — життєвий цикл видачі та повернення книг.
/// Застосовує політики ILoanPolicy через ILoanPolicyResolver (OCP/LSP) та IDateTimeProvider (DIP).
/// </summary>
public sealed class LoanService : ILoanService
{
    private readonly IMemberRepository _memberRepository;
    private readonly ILoanRepository _loanRepository;
    private readonly ICatalogGateway _catalogGateway;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILoanPolicyResolver _policyResolver;
    private readonly IEventBus _eventBus;
    private readonly IDateTimeProvider _dateTimeProvider;

    public LoanService(
        IMemberRepository memberRepository,
        ILoanRepository loanRepository,
        ICatalogGateway catalogGateway,
        IUnitOfWork unitOfWork,
        ILoanPolicyResolver policyResolver,
        IEventBus eventBus,
        IDateTimeProvider dateTimeProvider)
    {
        _memberRepository = memberRepository;
        _loanRepository = loanRepository;
        _catalogGateway = catalogGateway;
        _unitOfWork = unitOfWork;
        _policyResolver = policyResolver;
        _eventBus = eventBus;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<IReadOnlyList<LoanSummary>> GetAllLoansAsync(CancellationToken cancellationToken = default)
    {
        var loans = await _loanRepository.GetAllAsync(cancellationToken);
        var now = _dateTimeProvider.UtcNow;

        var summaries = new List<LoanSummary>(loans.Count);
        foreach (var loan in loans)
        {
            var member = await _memberRepository.GetByIdAsync(loan.MemberId, cancellationToken);
            var policy = _policyResolver.Resolve(member?.MemberType ?? MemberType.Standard);
            summaries.Add(ToLoanSummary(loan, now, policy));
        }

        return summaries;
    }

    public async Task<LoanSummary> BorrowBookAsync(
        BorrowBookCommand command,
        CancellationToken cancellationToken = default)
    {
        var member = await _memberRepository.GetByIdAsync(command.MemberId, cancellationToken)
            ?? throw new KeyNotFoundException($"Читача з ID '{command.MemberId}' не знайдено.");

        var policy = _policyResolver.Resolve(member.MemberType);

        if (command.DurationDays > policy.MaxLoanDays)
        {
            throw new DomainException(
                $"Для категорії читача '{member.MemberType}' максимальний термін видачі становить {policy.MaxLoanDays} днів.");
        }

        var activeLoans = await _loanRepository.GetActiveByMemberIdAsync(member.Id, cancellationToken);
        if (!member.CanBorrow(activeLoans.Count))
        {
            throw new DomainException(
                $"Читач '{member.FullName}' досяг ліміту активних видач ({member.MaxActiveLoans}).");
        }

        var bookInfo = await _catalogGateway.GetBookInfoAsync(command.BookId, cancellationToken)
            ?? throw new KeyNotFoundException($"Книгу з ID '{command.BookId}' не знайдено в каталозі.");

        if (!bookInfo.IsAvailable)
        {
            throw new DomainException($"Книга '{bookInfo.Title}' наразі недоступна для видачі.");
        }

        var now = _dateTimeProvider.UtcNow;
        var period = LoanPeriod.Create(now, command.DurationDays);
        var loan = Loan.Create(bookInfo.BookId, bookInfo.Title, member.Id, period);

        await _catalogGateway.ReserveBookCopyAsync(bookInfo.BookId, cancellationToken);
        await _loanRepository.AddAsync(loan, cancellationToken);

        // Unit of Work: резервування примірника в Catalog та створення Loan фіксуються однією транзакцією
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _eventBus.PublishAsync(
            new BookBorrowedEvent(
                loan.Id,
                loan.BookId,
                loan.BookTitle,
                member.Id,
                member.Email.Value,
                loan.Period.DueAtUtc,
                now),
            cancellationToken);

        return ToLoanSummary(loan, now, policy);
    }

    public async Task<LoanSummary> ReturnBookAsync(Guid loanId, CancellationToken cancellationToken = default)
    {
        var loan = await _loanRepository.GetByIdAsync(loanId, cancellationToken)
            ?? throw new KeyNotFoundException($"Видачу з ID '{loanId}' не знайдено.");

        var member = await _memberRepository.GetByIdAsync(loan.MemberId, cancellationToken);
        var policy = _policyResolver.Resolve(member?.MemberType ?? MemberType.Standard);

        var now = _dateTimeProvider.UtcNow;
        var wasOverdue = loan.IsOverdue(now);
        loan.MarkAsReturned(now);

        await _loanRepository.UpdateAsync(loan, cancellationToken);
        await _catalogGateway.ReleaseBookCopyAsync(loan.BookId, cancellationToken);

        // Unit of Work: оновлення Loan та повернення примірника в Catalog фіксуються атомарно
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _eventBus.PublishAsync(
            new BookReturnedEvent(
                loan.Id,
                loan.BookId,
                loan.BookTitle,
                loan.MemberId,
                now,
                wasOverdue,
                now),
            cancellationToken);

        return ToLoanSummary(loan, now, policy);
    }

    private static LoanSummary ToLoanSummary(Loan loan, DateTime currentUtc, ILoanPolicy policy)
    {
        var overdueDays = loan.GetOverdueDays(currentUtc);
        var overdueFine = policy.CalculateOverdueFine(overdueDays);

        return new LoanSummary(
            loan.Id,
            loan.BookId,
            loan.BookTitle,
            loan.MemberId,
            loan.Period.BorrowedAtUtc,
            loan.Period.DueAtUtc,
            loan.Status.ToString(),
            loan.ReturnedAtUtc,
            loan.IsOverdue(currentUtc),
            overdueFine);
    }
}
