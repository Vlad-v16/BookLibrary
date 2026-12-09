namespace BookLibrary.Application.Common;

/// <summary>
/// Абстракція джерела системного часу (Dependency Inversion Principle).
/// Замінює прямі статичні виклики DateTime.UtcNow для зручності тестування бізнес-логіки.
/// </summary>
public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
