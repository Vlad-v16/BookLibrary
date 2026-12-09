using BookLibrary.Domain.Common;

namespace BookLibrary.Domain.Catalog;

/// <summary>
/// Value Object для міжнародного стандартного номера книги (ISBN-10 або ISBN-13).
/// </summary>
public sealed class Isbn : ValueObject
{
    public string Value { get; }

    private Isbn(string value)
    {
        Value = value;
    }

    public static Isbn Create(string rawIsbn)
    {
        if (string.IsNullOrWhiteSpace(rawIsbn))
        {
            throw new DomainException("ISBN не може бути порожнім.");
        }

        var normalized = rawIsbn.Replace("-", string.Empty).Replace(" ", string.Empty).Trim().ToUpperInvariant();

        var isValidIsbn13 = normalized.Length == 13 && normalized.All(char.IsDigit);
        var isValidIsbn10 = normalized.Length == 10
            && normalized[..9].All(char.IsDigit)
            && (char.IsDigit(normalized[9]) || normalized[9] == 'X');

        if (!isValidIsbn13 && !isValidIsbn10)
        {
            throw new DomainException($"Некоректний формат ISBN: '{rawIsbn}'. Очікується ISBN-10 або ISBN-13.");
        }

        return new Isbn(normalized);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}
