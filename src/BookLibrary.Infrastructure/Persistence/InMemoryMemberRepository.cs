using System.Collections.Concurrent;
using BookLibrary.Application.Lending;
using BookLibrary.Domain.Lending;

namespace BookLibrary.Infrastructure.Persistence;

/// <summary>
/// In-memory реалізація репозиторію читачів.
/// </summary>
public sealed class InMemoryMemberRepository : IMemberRepository
{
    private readonly ConcurrentDictionary<Guid, Member> _members = new();

    public InMemoryMemberRepository()
    {
        var demoMember = Member.Register("Олена Коваленко", Email.Create("olena.kovalenko@example.com"));
        _members[demoMember.Id] = demoMember;
    }

    public Task<IReadOnlyList<Member>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Member> result = _members.Values.OrderBy(m => m.FullName).ToList();
        return Task.FromResult(result);
    }

    public Task<Member?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _members.TryGetValue(id, out var member);
        return Task.FromResult(member);
    }

    public Task<Member?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default)
    {
        var member = _members.Values.FirstOrDefault(m => m.Email == email);
        return Task.FromResult(member);
    }

    public Task AddAsync(Member member, CancellationToken cancellationToken = default)
    {
        _members[member.Id] = member;
        return Task.CompletedTask;
    }
}
