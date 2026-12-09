namespace BookLibrary.Domain.Common;

/// <summary>
/// Виняток, що сигналізує про порушення бізнес-правила (інваріанта) доменної моделі.
/// </summary>
public sealed class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}
