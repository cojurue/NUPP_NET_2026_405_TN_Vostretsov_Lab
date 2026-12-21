using System.Collections;
using VetClinic.Common.Services;
using VetClinic.Infrastructure.Models;
using VetClinic.Infrastructure.Repositories;

namespace VetClinic.Infrastructure.Services;

public class DbCrudServiceAsync<T> : ICrudServiceAsync<T> where T : class, IDbEntity
{
    private readonly IRepository<T> _repository;
    private readonly VetClinicContext _context;

    public DbCrudServiceAsync(IRepository<T> repository, VetClinicContext context)
    {
        _repository = repository;
        _context = context;
    }

    public async Task<bool> CreateAsync(T element)
    {
        ArgumentNullException.ThrowIfNull(element);
        await _repository.AddAsync(element);
        return true;
    }

    public async Task<T> ReadAsync(Guid id)
    {
        var items = await _repository.GetAllAsync();
        return items.FirstOrDefault(x => x.ExternalId == id)
            ?? throw new KeyNotFoundException($"Entity with ExternalId={id} was not found.");
    }

    public async Task<IEnumerable<T>> ReadAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        if (page < 1)
            throw new ArgumentOutOfRangeException(nameof(page));
        if (amount < 1)
            throw new ArgumentOutOfRangeException(nameof(amount));

        var items = await _repository.GetAllAsync();
        return items
            .OrderBy(x => x.Id)
            .Skip((page - 1) * amount)
            .Take(amount)
            .ToList();
    }

    public async Task<bool> UpdateAsync(T element)
    {
        ArgumentNullException.ThrowIfNull(element);
        await _repository.Update(element);
        return true;
    }

    public async Task<bool> RemoveAsync(T element)
    {
        ArgumentNullException.ThrowIfNull(element);
        await _repository.Delete(element);
        return true;
    }

    public async Task<bool> SaveAsync()
    {
        await _context.SaveChangesAsync();
        return true;
    }

    public IEnumerator<T> GetEnumerator()
    {
        return _repository.GetAllAsync().GetAwaiter().GetResult().GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
