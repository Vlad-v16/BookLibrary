using BookLibrary.Application.Common;
using BookLibrary.Application.Events;
using BookLibrary.Application.Integration;
using BookLibrary.Application.Lending.Contracts;
using BookLibrary.Application.Lending.Dtos;
using BookLibrary.Application.Lending.Mapping;
using BookLibrary.Domain.Common;
using BookLibrary.Domain.Lending;
using BookLibrary.Domain.Lending.Events;

namespace BookLibrary.Application.Lending;

/// <summary>
/// Сервіс прикладного рівня для видачі та повернення книг.
/// Перетворює доменні сутності Loan у LoanListItemDto / LoanDetailsDto через ILoanMapper.
/// </summary>
public sealed class LoanService : ILoanService
{
    private readonly IMemberRepository _memberRepository;
    private readonly ILoanRepository _loanRepository;
    private readonly ICatalogGateway _catalogGateway;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILoanPolicyResolver _policyResolver;
    private readonly ILoanMapper _loanMapper;
    private readonly IOutboxWriter _outboxWriter;
    private readonly IEventBus _eventBus;
    private readonly IDateTimeProvider _dateTimeProvider;

    public LoanService(
        IMemberRepository memberRepository,
        ILoanRepository loanRepository,
        ICatalogGateway catalogGateway,
        IUnitOfWork unitOfWork,
        ILoanPolicyResolver policyResolver,
        ILoanMapper loanMapper,
        IOutboxWriter outboxWriter,
        IEventBus eventBus,
        IDateTimeProvider dateTimeProvider)
    {
        _memberRepository = memberRepository;
        _loanRepository = loanRepository;
        _catalogGateway = catalogGateway;
        _unitOfWork = unitOfWork;
        _policyResolver = policyResolver;
        _loanMapper = loanMapper;
        _outboxWriter = outboxWriter;
        _eventBus = eventBus;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<IReadOnlyList<LoanListItemDto>> GetAllLoansAsync(CancellationToken cancellationToken = default)
    {
        var loans = await _loanRepository.GetAllAsync(cancellationToken);
        var now = _dateTimeProvider.UtcNow;

        var items = new List<LoanListItemDto>(loans.Count);
        foreach (var loan in loans)
        {
            var member = await _memberRepository.GetByIdAsync(loan.MemberId, cancellationToken);
            var policy = _policyResolver.Resolve(member?.MemberType ?? MemberType.Standard);
            items.Add(_loanMapper.ToListItemDto(loan, now, policy));
        }

        return items;
    }

    public async Task<LoanDetailsDto> BorrowBookAsync(
        BorrowBookRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var member = await _memberRepository.GetByIdAsync(request.MemberId, cancellationToken)
            ?? throw new KeyNotFoundException($"Читача з ID '{request.MemberId}' не знайдено.");

        var policy = _policyResolver.Resolve(member.MemberType);

        if (request.DurationDays > policy.MaxLoanDays)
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

        var bookInfo = await _catalogGateway.GetBookInfoAsync(request.BookId, cancellationToken)
            ?? throw new KeyNotFoundException($"Книгу з ID '{request.BookId}' не знайдено в каталозі.");

        if (!bookInfo.IsAvailable)
        {
            throw new DomainException($"Книга '{bookInfo.Title}' наразі недоступна для видачі.");
        }

        var now = _dateTimeProvider.UtcNow;
        var period = LoanPeriod.Create(now, request.DurationDays);
        var loan = Loan.Create(bookInfo.BookId, bookInfo.Title, member.Id, period);
        var borrowedEvent = new BookBorrowedEvent(
            loan.Id,
            loan.BookId,
            loan.BookTitle,
            member.Id,
            member.Email.Value,
            loan.Period.DueAtUtc,
            now);

        await _catalogGateway.ReserveBookCopyAsync(bookInfo.BookId, cancellationToken);
        await _loanRepository.AddAsync(loan, cancellationToken);
        var outboxId = await _outboxWriter.EnqueueAsync(borrowedEvent, cancellationToken);

        // Атомарна транзакція: резерв у Catalog + Loan у Lending + запис в OutboxMessages
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _eventBus.PublishAsync(borrowedEvent, cancellationToken);
        await _outboxWriter.MarkAsProcessedAsync(outboxId, cancellationToken);

        return _loanMapper.ToDetailsDto(loan, now, policy);
    }

    public async Task<LoanDetailsDto> ReturnBookAsync(Guid loanId, CancellationToken cancellationToken = default)
    {
        var loan = await _loanRepository.GetByIdAsync(loanId, cancellationToken)
            ?? throw new KeyNotFoundException($"Видачу з ID '{loanId}' не знайдено.");

        var member = await _memberRepository.GetByIdAsync(loan.MemberId, cancellationToken);
        var policy = _policyResolver.Resolve(member?.MemberType ?? MemberType.Standard);

        var now = _dateTimeProvider.UtcNow;
        var wasOverdue = loan.IsOverdue(now);
        loan.MarkAsReturned(now);
        var returnedEvent = new BookReturnedEvent(
            loan.Id,
            loan.BookId,
            loan.BookTitle,
            loan.MemberId,
            now,
            wasOverdue,
            now);

        await _loanRepository.UpdateAsync(loan, cancellationToken);
        await _catalogGateway.ReleaseBookCopyAsync(loan.BookId, cancellationToken);
        var outboxId = await _outboxWriter.EnqueueAsync(returnedEvent, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _eventBus.PublishAsync(returnedEvent, cancellationToken);
        await _outboxWriter.MarkAsProcessedAsync(outboxId, cancellationToken);

        return _loanMapper.ToDetailsDto(loan, now, policy);
    }
}
