namespace Library.Infrastructure.Repositories;

// generic репозиторій — інтерфейс для CRUD операцій через EF
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    Task Update(T entity);
    Task Delete(T entity);
}
