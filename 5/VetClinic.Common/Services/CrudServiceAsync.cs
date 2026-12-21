using System.Collections;
using System.Collections.Concurrent;
using System.Text.Json;
using VetClinic.Common.Models;

namespace VetClinic.Common.Services;

public class CrudServiceAsync<T> : ICrudServiceAsync<T> where T : class, IEntity
{
    private readonly ConcurrentDictionary<Guid, T> _storage = new();
    private readonly SemaphoreSlim _fileSemaphore = new(1, 1);
    private readonly string _filePath;

    public string FilePath => _filePath;
    public int Count => _storage.Count;

    public CrudServiceAsync(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Шлях до файлу не може бути порожнім.", nameof(filePath));
        _filePath = filePath;
    }

    public Task<bool> CreateAsync(T element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return Task.FromResult(_storage.TryAdd(element.Id, element));
    }

    public Task<T> ReadAsync(Guid id)
    {
        if (_storage.TryGetValue(id, out T? element))
            return Task.FromResult(element);
        throw new KeyNotFoundException($"Елемент з Id {id} не знайдено.");
    }

    public Task<IEnumerable<T>> ReadAllAsync()
    {
        return Task.FromResult<IEnumerable<T>>(_storage.Values.ToList());
    }

    public Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        if (page < 1)
            throw new ArgumentOutOfRangeException(nameof(page));
        if (amount < 1)
            throw new ArgumentOutOfRangeException(nameof(amount));

        IEnumerable<T> pageItems = _storage.Values
            .OrderBy(x => x.Id)
            .Skip((page - 1) * amount)
            .Take(amount)
            .ToList();

        return Task.FromResult(pageItems);
    }

    public Task<bool> UpdateAsync(T element)
    {
        ArgumentNullException.ThrowIfNull(element);
        if (!_storage.ContainsKey(element.Id))
            return Task.FromResult(false);
        _storage[element.Id] = element;
        return Task.FromResult(true);
    }

    public Task<bool> RemoveAsync(T element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return Task.FromResult(_storage.TryRemove(element.Id, out _));
    }

    public async Task<bool> SaveAsync()
    {
        await _fileSemaphore.WaitAsync();
        try
        {
            string? directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);
            await using FileStream stream = File.Create(_filePath);
            await JsonSerializer.SerializeAsync(stream, _storage.Values.ToList(), new JsonSerializerOptions { WriteIndented = true });
            return true;
        }
        finally
        {
            _fileSemaphore.Release();
        }
    }

    public async Task<int> LoadAsync()
    {
        await _fileSemaphore.WaitAsync();
        try
        {
            if (!File.Exists(_filePath))
                throw new FileNotFoundException("Файл із даними не знайдено.", _filePath);
            await using FileStream stream = File.OpenRead(_filePath);
            List<T>? items = await JsonSerializer.DeserializeAsync<List<T>>(stream);
            _storage.Clear();
            if (items is not null)
            {
                foreach (var item in items)
                    _storage.TryAdd(item.Id, item);
            }
            return _storage.Count;
        }
        finally
        {
            _fileSemaphore.Release();
        }
    }

    public IEnumerator<T> GetEnumerator() => _storage.Values.ToList().GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
