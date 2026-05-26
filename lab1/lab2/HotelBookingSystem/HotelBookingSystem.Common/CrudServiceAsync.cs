using System.Collections;
using System.Collections.Concurrent;
using System.Text.Json;

namespace HotelBookingSystem.Common;

public class CrudServiceAsync<T> : ICrudServiceAsync<T> where T : IEntity
{
    private readonly ConcurrentDictionary<Guid, T> _items = new();
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private readonly string _filePath;

    public CrudServiceAsync(string filePath)
    {
        _filePath = filePath;
    }

    public Task<bool> CreateAsync(T element)
    {
        bool result = _items.TryAdd(element.Id, element);
        return Task.FromResult(result);
    }

    public Task<T> ReadAsync(Guid id)
    {
        if (_items.TryGetValue(id, out T? element))
        {
            return Task.FromResult(element);
        }

        throw new Exception("element not found");
    }

    public Task<IEnumerable<T>> ReadAllAsync()
    {
        IEnumerable<T> result = _items.Values.ToList();
        return Task.FromResult(result);
    }

    public Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        IEnumerable<T> result = _items.Values
            .Skip((page - 1) * amount)
            .Take(amount)
            .ToList();

        return Task.FromResult(result);
    }

    public Task<bool> UpdateAsync(T element)
    {
        if (!_items.ContainsKey(element.Id))
        {
            return Task.FromResult(false);
        }

        _items[element.Id] = element;
        return Task.FromResult(true);
    }

    public Task<bool> RemoveAsync(T element)
    {
        bool result = _items.TryRemove(element.Id, out _);
        return Task.FromResult(result);
    }

    public async Task<bool> SaveAsync()
    {
        await _semaphore.WaitAsync();

        try
        {
            List<T> elements = _items.Values.ToList();

            string json = JsonSerializer.Serialize(elements, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            await File.WriteAllTextAsync(_filePath, json);

            return true;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public IEnumerator<T> GetEnumerator()
    {
        return _items.Values.ToList().GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}