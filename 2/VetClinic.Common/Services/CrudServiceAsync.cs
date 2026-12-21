using System.Collections;
using System.Collections.Concurrent;
using System.Text.Json;
using VetClinic.Common.Models;

namespace VetClinic.Common.Services;

// ЛР №2: Потокобезпечна асинхронна реалізація CRUD-сервісу на базі ConcurrentDictionary
public class CrudServiceAsync<T> : ICrudServiceAsync<T> where T : class, IEntity
{
    // Потокобезпечна колекція для зберігання даних у пам'яті
    private readonly ConcurrentDictionary<Guid, T> _storage = new();

    // Семафор для синхронізації одночасного запису у файл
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
        bool added = _storage.TryAdd(element.Id, element);
        return Task.FromResult(added);
    }

    public Task<T> ReadAsync(Guid id)
    {
        if (_storage.TryGetValue(id, out T? element))
            return Task.FromResult(element);

        throw new KeyNotFoundException($"Елемент з Id {id} не знайдено.");
    }

    public Task<IEnumerable<T>> ReadAllAsync()
    {
        IEnumerable<T> snapshot = _storage.Values.ToList();
        return Task.FromResult(snapshot);
    }

    // Пагінація: page починається з 1, amount — кількість елементів на сторінку
    public Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        if (page < 1)
            throw new ArgumentOutOfRangeException(nameof(page), "Номер сторінки має бути >= 1.");
        if (amount < 1)
            throw new ArgumentOutOfRangeException(nameof(amount), "Кількість елементів має бути >= 1.");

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
        bool removed = _storage.TryRemove(element.Id, out _);
        return Task.FromResult(removed);
    }

    // Асинхронне збереження колекції у JSON-файл із захистом через SemaphoreSlim
    public async Task<bool> SaveAsync()
    {
        await _fileSemaphore.WaitAsync();
        try
        {
            string? directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            List<T> snapshot = _storage.Values.ToList();
            var options = new JsonSerializerOptions { WriteIndented = true };

            await using FileStream stream = File.Create(_filePath);
            await JsonSerializer.SerializeAsync(stream, snapshot, options);
            return true;
        }
        finally
        {
            _fileSemaphore.Release();
        }
    }

    // Допоміжний метод для зворотного завантаження з файлу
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

    // Реалізація IEnumerable<T>
    public IEnumerator<T> GetEnumerator()
    {
        return _storage.Values.ToList().GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
