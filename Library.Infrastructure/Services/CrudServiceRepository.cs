using System.Collections;
using Library.Common.Services;
using Library.Infrastructure.Models;
using Library.Infrastructure.Repositories;

namespace Library.Infrastructure.Services;

// реалізація ICrudServiceAsync через IRepository (EF Core + SQLite)
// T має реалізувати IHasGuid та мати поле int Id
public class CrudServiceRepository<T> : ICrudServiceAsync<T>
    where T : class, IHasGuid
{
    private readonly IRepository<T> _repository;

    public CrudServiceRepository(IRepository<T> repository)
    {
        _repository = repository;
    }

    // додати новий елемент
    public async Task<bool> CreateAsync(T element)
    {
        await _repository.AddAsync(element);
        return true;
    }

    // знайти за Guid (сумісність з доменним шаром)
    public async Task<T> ReadAsync(Guid id)
    {
        var all = await _repository.GetAllAsync();
        var item = all.FirstOrDefault(e => e.GuidId == id);
        if (item is null)
            throw new KeyNotFoundException($"Елемент з GuidId={id} не знайдено.");
        return item;
    }

    // отримати всі елементи
    public async Task<IEnumerable<T>> ReadAllAsync() =>
        await _repository.GetAllAsync();

    // пагінація: page — номер сторінки (з 0), amount — розмір сторінки
    public async Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        var all = await _repository.GetAllAsync();
        return all.Skip(page * amount).Take(amount);
    }

    // оновити елемент
    public async Task<bool> UpdateAsync(T element)
    {
        await _repository.Update(element);
        return true;
    }

    // видалити елемент
    public async Task<bool> RemoveAsync(T element)
    {
        await _repository.Delete(element);
        return true;
    }

    // EF автоматично зберігає — просто повертаємо true
    public Task<bool> SaveAsync() => Task.FromResult(true);

    // IEnumerable<T> — синхронна ітерація (для сумісності з інтерфейсом)
    public IEnumerator<T> GetEnumerator() =>
        _repository.GetAllAsync().Result.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
