using BookLibrary.Application.Common;

namespace BookLibrary.Infrastructure.Time;

/// <summary>
/// Системна реалізація IDateTimeProvider (DIP).
/// </summary>
public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
