using BookLibrary.Domain.Common;

namespace BookLibrary.Domain.Catalog;

/// <summary>
/// Корінь агрегату Book у Bounded Context "Catalog".
/// Відповідає за бібліографічні дані книги та облік кількості примірників.
/// </summary>
public sealed class Book : AggregateRoot
{
    public string Title { get; private set; }
    public string Author { get; private set; }
    public Isbn Isbn { get; private set; }
    public int TotalCopies { get; private set; }
    public int AvailableCopies { get; private set; }

    public bool IsAvailable => AvailableCopies > 0;

    private Book()
    {
        Title = string.Empty;
        Author = string.Empty;
        Isbn = null!;
    }

    private Book(Guid id, string title, string author, Isbn isbn, int totalCopies)
        : base(id)
    {
        Title = title;
        Author = author;
        Isbn = isbn;
        TotalCopies = totalCopies;
        AvailableCopies = totalCopies;
    }

    public static Book Create(string title, string author, Isbn isbn, int totalCopies)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Назва книги є обов'язковою.");
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            throw new DomainException("Автор книги є обов'язковим.");
        }

        if (isbn is null)
        {
            throw new DomainException("ISBN книги є обов'язковим.");
        }

        if (totalCopies < 1)
        {
            throw new DomainException("Кількість примірників книги має бути щонайменше 1.");
        }

        return new Book(Guid.NewGuid(), title.Trim(), author.Trim(), isbn, totalCopies);
    }

    /// <summary>
    /// Резервує один доступний примірник книги для видачі.
    /// </summary>
    public void ReserveCopy()
    {
        if (AvailableCopies <= 0)
        {
            throw new DomainException($"Усі примірники книги '{Title}' зараз видані.");
        }

        AvailableCopies--;
    }

    /// <summary>
    /// Повертає один примірник книги назад у доступний фонд каталогу.
    /// </summary>
    public void ReleaseCopy()
    {
        if (AvailableCopies >= TotalCopies)
        {
            throw new DomainException($"Усі примірники книги '{Title}' вже знаходяться у бібліотеці.");
        }

        AvailableCopies++;
    }

    /// <summary>
    /// Поповнює фонд новими примірниками книги.
    /// </summary>
    public void AddCopies(int count)
    {
        if (count <= 0)
        {
            throw new DomainException("Кількість додаткових примірників має бути більшою за 0.");
        }

        TotalCopies += count;
        AvailableCopies += count;
    }
}
