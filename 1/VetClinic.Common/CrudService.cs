using System.Text.Encodings.Web;
using System.Text.Json;

namespace VetClinic.Common;

// Дженерік CRUD сервіс; обмеження where гарантує наявність властивості Id
public class CrudService<T> : ICrudService<T> where T : class, IEntity
{
    // Статичне поле: налаштування серіалізації
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        // щоб кирилиця записувалась у файл читабельно
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    // Вбудована колекція .NET для зберігання даних
    private readonly Dictionary<Guid, T> _items = new();

    // Метод створення (Create)
    public void Create(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (!_items.TryAdd(element.Id, element))
        {
            throw new InvalidOperationException($"Елемент з Id {element.Id} вже існує.");
        }
    }

    // Метод читання одного елемента (Read)
    public T Read(Guid id) =>
        _items.TryGetValue(id, out var element)
            ? element
            : throw new KeyNotFoundException($"Елемент з Id {id} не знайдено.");

    // Метод читання всіх елементів (повертає копію списку)
    public IEnumerable<T> ReadAll() => _items.Values.ToList();

    // Метод оновлення (Update)
    public void Update(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (!_items.ContainsKey(element.Id))
        {
            throw new KeyNotFoundException($"Елемент з Id {element.Id} не знайдено.");
        }

        _items[element.Id] = element;
    }

    // Метод видалення (Remove)
    public void Remove(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (!_items.Remove(element.Id))
        {
            throw new KeyNotFoundException($"Елемент з Id {element.Id} не знайдено.");
        }
    }

    // Додаткове завдання: збереження даних у файл у форматі JSON
    public void Save(string FilePath)
    {
        var json = JsonSerializer.Serialize(_items.Values.ToList(), JsonOptions);
        File.WriteAllText(FilePath, json);
    }

    // Додаткове завдання: завантаження даних із файлу (замінює поточні)
    public void Load(string FilePath)
    {
        var json = File.ReadAllText(FilePath);
        var loaded = JsonSerializer.Deserialize<List<T>>(json, JsonOptions) ?? new List<T>();

        _items.Clear();

        foreach (var element in loaded)
        {
            Create(element);
        }
    }
}
