using Microsoft.EntityFrameworkCore;

namespace VetClinic.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly VetClinicContext _context;
    private readonly DbSet<T> _dbSet;

    public Repository(VetClinicContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<T> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id)
            ?? throw new KeyNotFoundException($"Entity of type {typeof(T).Name} with Id={id} was not found.");
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task Update(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task Delete(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _dbSet.Remove(entity);
        await _context.SaveChangesAsync();
    }
}
