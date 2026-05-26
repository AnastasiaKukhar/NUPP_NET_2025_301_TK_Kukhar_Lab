using System.Text.Json;

namespace HotelBookingSystem.Common;

public class CrudService<T> : ICrudService<T> where T : IEntity
{
    private readonly Dictionary<Guid, T> _items = new();

    public void Create(T element)
    {
        _items[element.Id] = element;
    }

    public T Read(Guid id)
    {
        return _items[id];
    }

    public IEnumerable<T> ReadAll()
    {
        return _items.Values;
    }

    public void Update(T element)
    {
        if (_items.ContainsKey(element.Id))
        {
            _items[element.Id] = element;
        }
    }

    public void Remove(T element)
    {
        _items.Remove(element.Id);
    }

    public void Save(string filePath)
    {
        List<T> elements = _items.Values.ToList();

        string json = JsonSerializer.Serialize(elements, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(filePath, json);
    }

    public void Load(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return;
        }

        string json = File.ReadAllText(filePath);

        List<T>? elements = JsonSerializer.Deserialize<List<T>>(json);

        if (elements == null)
        {
            return;
        }

        _items.Clear();

        foreach (T element in elements)
        {
            _items[element.Id] = element;
        }
    }
}