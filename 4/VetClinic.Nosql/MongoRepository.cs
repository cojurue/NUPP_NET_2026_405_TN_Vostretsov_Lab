using MongoDB.Driver;
using VetClinic.Infrastructure.Models;
using VetClinic.Infrastructure.Repositories;

namespace VetClinic.Nosql;

public class MongoRepository<T> : IRepository<T> where T : class, IDbEntity
{
    private readonly IMongoCollection<T> _collection;

    public MongoRepository(string connectionString, string databaseName, string collectionName)
    {
        var client = new MongoClient(connectionString);
        var database = client.GetDatabase(databaseName);
        _collection = database.GetCollection<T>(collectionName);
    }

    public async Task<T> GetByIdAsync(int id)
    {
        var filter = Builders<T>.Filter.Eq(x => x.Id, id);
        return await _collection.Find(filter).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException($"Document of type {typeof(T).Name} with Id={id} was not found.");
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _collection.Find(Builders<T>.Filter.Empty).ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        await _collection.InsertOneAsync(entity);
    }

    public async Task Update(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        var filter = Builders<T>.Filter.Eq(x => x.Id, entity.Id);
        await _collection.ReplaceOneAsync(filter, entity);
    }

    public async Task Delete(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        var filter = Builders<T>.Filter.Eq(x => x.Id, entity.Id);
        await _collection.DeleteOneAsync(filter);
    }
}
