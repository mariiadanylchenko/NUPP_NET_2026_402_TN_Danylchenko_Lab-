using Library.Infrastructure.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure;

// EF Core контекст бібліотечної системи з підтримкою Identity
public class LibraryContext : IdentityDbContext<LibraryUser>
{
    public DbSet<PersonModel> Persons => Set<PersonModel>();
    public DbSet<AuthorModel> Authors => Set<AuthorModel>();
    public DbSet<ReaderModel> Readers => Set<ReaderModel>();
    public DbSet<LibraryCardModel> LibraryCards => Set<LibraryCardModel>();
    public DbSet<GenreModel> Genres => Set<GenreModel>();
    public DbSet<BookModel> Books => Set<BookModel>();
    public DbSet<BorrowRecordModel> BorrowRecords => Set<BorrowRecordModel>();

    public LibraryContext() { }

    public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // шлях до SQLite відносно робочої директорії консольного застосунку
            optionsBuilder.UseSqlite("Data Source=library.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---- TPT: таблична спадщина для PersonModel ----
        // базова таблиця Persons
        modelBuilder.Entity<PersonModel>().ToTable("Persons");
        modelBuilder.Entity<PersonModel>().Property(p => p.GuidId).IsRequired();
        modelBuilder.Entity<PersonModel>().Property(p => p.FirstName).IsRequired().HasMaxLength(100);
        modelBuilder.Entity<PersonModel>().Property(p => p.LastName).IsRequired().HasMaxLength(100);
        modelBuilder.Entity<PersonModel>().Property(p => p.Email).HasMaxLength(200);

        // TPT: окрема таблиця для авторів
        modelBuilder.Entity<AuthorModel>().ToTable("Authors");
        modelBuilder.Entity<AuthorModel>().Property(a => a.Pseudonym).HasMaxLength(100);
        modelBuilder.Entity<AuthorModel>().Property(a => a.Biography).HasMaxLength(2000);

        // TPT: окрема таблиця для читачів
        modelBuilder.Entity<ReaderModel>().ToTable("Readers");

        // ---- один-до-одного: читач → бібліотечний квиток ----
        modelBuilder.Entity<LibraryCardModel>().ToTable("LibraryCards");
        modelBuilder.Entity<LibraryCardModel>().Property(c => c.CardNumber).IsRequired().HasMaxLength(50);

        modelBuilder.Entity<ReaderModel>()
            .HasOne(r => r.LibraryCard)
            .WithOne(c => c.Reader)
            .HasForeignKey<LibraryCardModel>(c => c.ReaderId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        // ---- таблиця жанрів ----
        modelBuilder.Entity<GenreModel>().ToTable("Genres");
        modelBuilder.Entity<GenreModel>().Property(g => g.Name).IsRequired().HasMaxLength(100);
        modelBuilder.Entity<GenreModel>().Property(g => g.GuidId).IsRequired();

        // ---- один-до-багатьох: автор → книги ----
        modelBuilder.Entity<BookModel>().ToTable("Books");
        modelBuilder.Entity<BookModel>().Property(b => b.Title).IsRequired().HasMaxLength(300);
        modelBuilder.Entity<BookModel>().Property(b => b.Isbn).HasMaxLength(20);
        modelBuilder.Entity<BookModel>().Property(b => b.GuidId).IsRequired();

        modelBuilder.Entity<BookModel>()
            .HasOne(b => b.Author)
            .WithMany(a => a.Books)
            .HasForeignKey(b => b.AuthorId)
            .OnDelete(DeleteBehavior.Cascade);

        // ---- один-до-багатьох: жанр → книги ----
        modelBuilder.Entity<BookModel>()
            .HasOne(b => b.Genre)
            .WithMany(g => g.Books)
            .HasForeignKey(b => b.GenreId)
            .OnDelete(DeleteBehavior.Restrict);

        // ---- багато-до-багатьох: читач ↔ книга через BorrowRecord ----
        modelBuilder.Entity<BorrowRecordModel>().ToTable("BorrowRecords");

        modelBuilder.Entity<BorrowRecordModel>()
            .HasOne(br => br.Book)
            .WithMany(b => b.BorrowRecords)
            .HasForeignKey(br => br.BookId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<BorrowRecordModel>()
            .HasOne(br => br.Reader)
            .WithMany(r => r.BorrowRecords)
            .HasForeignKey(br => br.ReaderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
