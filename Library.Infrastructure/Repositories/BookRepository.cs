using Library.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories;

// репозиторій книг з eager loading автора та жанру
public class BookRepository : Repository<BookModel>
{
    public BookRepository(LibraryContext context) : base(context) { }

    public override async Task<IEnumerable<BookModel>> GetAllAsync() =>
        await _dbSet.Include(b => b.Author).Include(b => b.Genre).ToListAsync();

    public override async Task<BookModel?> GetByIdAsync(int id) =>
        await _dbSet.Include(b => b.Author).Include(b => b.Genre)
            .FirstOrDefaultAsync(b => b.Id == id);
}
