using System.Text.Encodings.Web;
using System.Text.Json;

namespace VetClinic.Common;

public class CrudService<T> : ICrudService<T> where T : class, IEntity
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        // щоб кирилиця записувалась у файл читабельно
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly Dictionary<Guid, T> _items = new();

    public void Create(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (!_items.TryAdd(element.Id, element))
        {
            throw new InvalidOperationException($"Елемент з Id {element.Id} вже існує.");
        }
    }

    public T Read(Guid id) =>
        _items.TryGetValue(id, out var element)
            ? element
            : throw new KeyNotFoundException($"Елемент з Id {id} не знайдено.");

    public IEnumerable<T> ReadAll() => _items.Values.ToList();

    public void Update(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (!_items.ContainsKey(element.Id))
        {
            throw new KeyNotFoundException($"Елемент з Id {element.Id} не знайдено.");
        }

        _items[element.Id] = element;
    }

    public void Remove(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (!_items.Remove(element.Id))
        {
            throw new KeyNotFoundException($"Елемент з Id {element.Id} не знайдено.");
        }
    }

    public void Save(string FilePath)
    {
        var json = JsonSerializer.Serialize(_items.Values.ToList(), JsonOptions);
        File.WriteAllText(FilePath, json);
    }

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
