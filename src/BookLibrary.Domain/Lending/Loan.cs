using BookLibrary.Domain.Common;

namespace BookLibrary.Domain.Lending;

/// <summary>
/// Корінь агрегату Loan у Bounded Context "Lending".
/// Зберігає посилання на книгу через її ідентифікатор (BookId) та зафіксовану назву,
/// не залежачи напряму від сутності Book з контексту Catalog.
/// </summary>
public sealed class Loan : AggregateRoot
{
    public Guid BookId { get; private set; }
    public string BookTitle { get; private set; }
    public Guid MemberId { get; private set; }
    public LoanPeriod Period { get; private set; }
    public LoanStatus Status { get; private set; }
    public DateTime? ReturnedAtUtc { get; private set; }

    private Loan()
    {
        BookTitle = string.Empty;
        Period = null!;
    }

    private Loan(Guid id, Guid bookId, string bookTitle, Guid memberId, LoanPeriod period)
        : base(id)
    {
        BookId = bookId;
        BookTitle = bookTitle;
        MemberId = memberId;
        Period = period;
        Status = LoanStatus.Active;
    }

    public static Loan Create(Guid bookId, string bookTitle, Guid memberId, LoanPeriod period)
    {
        if (bookId == Guid.Empty)
        {
            throw new DomainException("Ідентифікатор книги не може бути порожнім.");
        }

        if (string.IsNullOrWhiteSpace(bookTitle))
        {
            throw new DomainException("Назва книги для видачі є обов'язковою.");
        }

        if (memberId == Guid.Empty)
        {
            throw new DomainException("Ідентифікатор читача не може бути порожнім.");
        }

        if (period is null)
        {
            throw new DomainException("Термін видачі є обов'язковим.");
        }

        return new Loan(Guid.NewGuid(), bookId, bookTitle.Trim(), memberId, period);
    }

    public void MarkAsReturned(DateTime returnedAtUtc)
    {
        if (Status == LoanStatus.Returned)
        {
            throw new DomainException("Цю книгу вже було повернено.");
        }

        var normalizedReturn = DateTime.SpecifyKind(returnedAtUtc, DateTimeKind.Utc);
        if (normalizedReturn < Period.BorrowedAtUtc)
        {
            throw new DomainException("Дата повернення не може бути раніше дати видачі.");
        }

        ReturnedAtUtc = normalizedReturn;
        Status = LoanStatus.Returned;
    }

    public bool IsOverdue(DateTime currentUtc)
    {
        return Status == LoanStatus.Active && currentUtc > Period.DueAtUtc;
    }

    public int GetOverdueDays(DateTime referenceUtc)
    {
        var comparisonTime = Status == LoanStatus.Returned && ReturnedAtUtc.HasValue
            ? ReturnedAtUtc.Value
            : referenceUtc;

        if (comparisonTime <= Period.DueAtUtc)
        {
            return 0;
        }

        return (int)Math.Ceiling((comparisonTime - Period.DueAtUtc).TotalDays);
    }
}
