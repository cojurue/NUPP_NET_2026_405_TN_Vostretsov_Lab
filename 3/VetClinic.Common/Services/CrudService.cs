using System.Text.Json;
using VetClinic.Common.Models;

namespace VetClinic.Common.Services;

public delegate void CrudOperationHandler<T>(string action, T element);

public class CrudService<T> : ICrudService<T> where T : class, IEntity
{
    private List<T> _items = new();
    public event CrudOperationHandler<T>? OperationPerformed;

    public void Create(T element)
    {
        ArgumentNullException.ThrowIfNull(element);
        if (_items.Any(item => item.Id == element.Id))
            throw new InvalidOperationException($"Елемент з Id {element.Id} вже існує.");
        _items.Add(element);
        OperationPerformed?.Invoke("CREATE", element);
    }

    public T Read(Guid id)
    {
        return _items.FirstOrDefault(x => x.Id == id)
            ?? throw new KeyNotFoundException($"Елемент з Id {id} не знайдено.");
    }

    public IEnumerable<T> ReadAll() => _items.ToList();

    public void Update(T element)
    {
        ArgumentNullException.ThrowIfNull(element);
        int index = _items.FindIndex(item => item.Id == element.Id);
        if (index == -1)
            throw new KeyNotFoundException($"Неможливо оновити: елемент з Id {element.Id} не знайдено.");
        _items[index] = element;
        OperationPerformed?.Invoke("UPDATE", element);
    }

    public void Remove(T element)
    {
        ArgumentNullException.ThrowIfNull(element);
        T? existing = _items.FirstOrDefault(item => item.Id == element.Id);
        if (existing is null)
            throw new KeyNotFoundException($"Неможливо видалити: елемент з Id {element.Id} не знайдено.");
        _items.Remove(existing);
        OperationPerformed?.Invoke("REMOVE", existing);
    }

    public void Save(string FilePath)
    {
        if (string.IsNullOrWhiteSpace(FilePath))
            throw new ArgumentException("Шлях до файлу не може бути порожнім.", nameof(FilePath));
        string json = JsonSerializer.Serialize(_items, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(FilePath, json);
    }

    public void Load(string FilePath)
    {
        if (string.IsNullOrWhiteSpace(FilePath))
            throw new ArgumentException("Шлях до файлу не може бути порожнім.", nameof(FilePath));
        if (!File.Exists(FilePath))
            throw new FileNotFoundException("Файл із даними не знайдено.", FilePath);
        string json = File.ReadAllText(FilePath);
        _items = JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
    }
}
