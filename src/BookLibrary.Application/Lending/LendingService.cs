using BookLibrary.Application.Events;
using BookLibrary.Application.Lending.Contracts;
using BookLibrary.Domain.Common;
using BookLibrary.Domain.Lending;
using BookLibrary.Domain.Lending.Events;

namespace BookLibrary.Application.Lending;

/// <summary>
/// Сервіс прикладного рівня для Bounded Context "Lending".
/// Взаємодіє з контекстом "Catalog" виключно через контракт ICatalogGateway.
/// </summary>
public sealed class LendingService
{
    private readonly IMemberRepository _memberRepository;
    private readonly ILoanRepository _loanRepository;
    private readonly ICatalogGateway _catalogGateway;
    private readonly IEventBus _eventBus;

    public LendingService(
        IMemberRepository memberRepository,
        ILoanRepository loanRepository,
        ICatalogGateway catalogGateway,
        IEventBus eventBus)
    {
        _memberRepository = memberRepository;
        _loanRepository = loanRepository;
        _catalogGateway = catalogGateway;
        _eventBus = eventBus;
    }

    public async Task<IReadOnlyList<MemberSummary>> GetAllMembersAsync(CancellationToken cancellationToken = default)
    {
        var members = await _memberRepository.GetAllAsync(cancellationToken);
        return members.Select(ToMemberSummary).ToList();
    }

    public async Task<MemberSummary> RegisterMemberAsync(
        RegisterMemberCommand command,
        CancellationToken cancellationToken = default)
    {
        var email = Email.Create(command.Email);

        var existing = await _memberRepository.GetByEmailAsync(email, cancellationToken);
        if (existing is not null)
        {
            throw new DomainException($"Читач з email '{email.Value}' вже зареєстрований.");
        }

        var member = Member.Register(command.FullName, email);
        await _memberRepository.AddAsync(member, cancellationToken);

        return ToMemberSummary(member);
    }

    public async Task<IReadOnlyList<LoanSummary>> GetAllLoansAsync(CancellationToken cancellationToken = default)
    {
        var loans = await _loanRepository.GetAllAsync(cancellationToken);
        var now = DateTime.UtcNow;
        return loans.Select(l => ToLoanSummary(l, now)).ToList();
    }

    public async Task<LoanSummary> BorrowBookAsync(
        BorrowBookCommand command,
        CancellationToken cancellationToken = default)
    {
        var member = await _memberRepository.GetByIdAsync(command.MemberId, cancellationToken)
            ?? throw new KeyNotFoundException($"Читача з ID '{command.MemberId}' не знайдено.");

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

        var period = LoanPeriod.Create(DateTime.UtcNow, command.DurationDays);
        var loan = Loan.Create(bookInfo.BookId, bookInfo.Title, member.Id, period);

        await _catalogGateway.ReserveBookCopyAsync(bookInfo.BookId, cancellationToken);
        await _loanRepository.AddAsync(loan, cancellationToken);

        // Повідомляємо систему про факт видачі книги; ініціатор не знає про споживачів події
        await _eventBus.PublishAsync(
            new BookBorrowedEvent(
                loan.Id,
                loan.BookId,
                loan.BookTitle,
                member.Id,
                member.Email.Value,
                loan.Period.DueAtUtc,
                DateTime.UtcNow),
            cancellationToken);

        return ToLoanSummary(loan, DateTime.UtcNow);
    }

    public async Task<LoanSummary> ReturnBookAsync(Guid loanId, CancellationToken cancellationToken = default)
    {
        var loan = await _loanRepository.GetByIdAsync(loanId, cancellationToken)
            ?? throw new KeyNotFoundException($"Видачу з ID '{loanId}' не знайдено.");

        var now = DateTime.UtcNow;
        var wasOverdue = loan.IsOverdue(now);
        loan.MarkAsReturned(now);

        await _loanRepository.UpdateAsync(loan, cancellationToken);
        await _catalogGateway.ReleaseBookCopyAsync(loan.BookId, cancellationToken);

        // Повідомляємо систему про факт повернення книги
        await _eventBus.PublishAsync(
            new BookReturnedEvent(
                loan.Id,
                loan.BookId,
                loan.BookTitle,
                loan.MemberId,
                now,
                wasOverdue,
                DateTime.UtcNow),
            cancellationToken);

        return ToLoanSummary(loan, now);
    }

    private static MemberSummary ToMemberSummary(Member member) => new(
        member.Id,
        member.FullName,
        member.Email.Value,
        member.MaxActiveLoans);

    private static LoanSummary ToLoanSummary(Loan loan, DateTime currentUtc) => new(
        loan.Id,
        loan.BookId,
        loan.BookTitle,
        loan.MemberId,
        loan.Period.BorrowedAtUtc,
        loan.Period.DueAtUtc,
        loan.Status.ToString(),
        loan.ReturnedAtUtc,
        loan.IsOverdue(currentUtc));
}
