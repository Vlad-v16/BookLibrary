using BookLibrary.Domain.Catalog;
using BookLibrary.Domain.Lending;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.Infrastructure.Persistence;

/// <summary>
/// Контекст бази даних EF Core (SQLite).
/// Інкапсулює Fluent API-конфігурацію доменних агрегатів і Value Objects без жодних ORM-атрибутів у шарі Domain.
/// </summary>
public sealed class BookLibraryDbContext : DbContext
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Loan> Loans => Set<Loan>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    public BookLibraryDbContext(DbContextOptions<BookLibraryDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(builder =>
        {
            builder.ToTable("Books");
            builder.HasKey(b => b.Id);
            builder.Property(b => b.Id).ValueGeneratedNever();
            builder.Property(b => b.Title).HasMaxLength(200).IsRequired();
            builder.Property(b => b.Author).HasMaxLength(200).IsRequired();
            builder.Property(b => b.Isbn)
                .HasConversion(isbn => isbn.Value, value => Isbn.Create(value))
                .HasMaxLength(20)
                .IsRequired();
            builder.HasIndex(b => b.Isbn).IsUnique();
            builder.Property(b => b.TotalCopies).IsRequired();
            builder.Property(b => b.AvailableCopies).IsRequired();
            builder.Ignore(b => b.IsAvailable);
        });

        modelBuilder.Entity<Member>(builder =>
        {
            builder.ToTable("Members");
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Id).ValueGeneratedNever();
            builder.Property(m => m.FullName).HasMaxLength(200).IsRequired();
            builder.Property(m => m.Email)
                .HasConversion(email => email.Value, value => Email.Create(value))
                .HasMaxLength(255)
                .IsRequired();
            builder.HasIndex(m => m.Email).IsUnique();
            builder.Property(m => m.MemberType)
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();
            builder.Property(m => m.MaxActiveLoans).IsRequired();
        });

        modelBuilder.Entity<Loan>(builder =>
        {
            builder.ToTable("Loans");
            builder.HasKey(l => l.Id);
            builder.Property(l => l.Id).ValueGeneratedNever();
            builder.Property(l => l.BookId).IsRequired();
            builder.Property(l => l.BookTitle).HasMaxLength(200).IsRequired();
            builder.Property(l => l.MemberId).IsRequired();
            builder.Property(l => l.Status)
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();
            builder.Property(l => l.ReturnedAtUtc);
            builder.OwnsOne(l => l.Period, period =>
            {
                period.Property(p => p.BorrowedAtUtc).HasColumnName("BorrowedAtUtc").IsRequired();
                period.Property(p => p.DueAtUtc).HasColumnName("DueAtUtc").IsRequired();
                period.Ignore(p => p.DurationDays);
            });
        });

        modelBuilder.Entity<OutboxMessage>(builder =>
        {
            builder.ToTable("OutboxMessages");
            builder.HasKey(o => o.Id);
            builder.Property(o => o.Id).ValueGeneratedNever();
            builder.Property(o => o.EventType).HasMaxLength(150).IsRequired();
            builder.Property(o => o.PayloadJson).IsRequired();
            builder.Property(o => o.CorrelationId).HasMaxLength(64).IsRequired();
            builder.Property(o => o.OccurredAtUtc).IsRequired();
            builder.Property(o => o.ProcessedAtUtc);
        });
    }
}
