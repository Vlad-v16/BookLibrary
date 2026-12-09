using BookLibrary.Domain.Common;

namespace BookLibrary.Domain.Lending;

/// <summary>
/// Value Object для електронної пошти читача.
/// </summary>
public sealed class Email : ValueObject
{
    public string Value { get; }

    private Email(string value)
    {
        Value = value;
    }

    public static Email Create(string rawEmail)
    {
        if (string.IsNullOrWhiteSpace(rawEmail))
        {
            throw new DomainException("Email читача не може бути порожнім.");
        }

        var normalized = rawEmail.Trim().ToLowerInvariant();
        var atIndex = normalized.IndexOf('@');

        if (atIndex <= 0 || atIndex != normalized.LastIndexOf('@') || atIndex == normalized.Length - 1)
        {
            throw new DomainException($"Некоректна адреса електронної пошти: '{rawEmail}'.");
        }

        var domainPart = normalized[(atIndex + 1)..];
        if (!domainPart.Contains('.') || domainPart.StartsWith('.') || domainPart.EndsWith('.'))
        {
            throw new DomainException($"Некоректний домен електронної пошти: '{rawEmail}'.");
        }

        return new Email(normalized);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}
