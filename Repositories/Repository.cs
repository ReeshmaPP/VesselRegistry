
using VesselRegistry.Interfaces;

namespace VesselRegistry.Repositories;

public class Repository<T> : IRepository<T>
    where T : class, IEntity
{
    private readonly List<T> _items = new();

    public Task<IEnumerable<T>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<T>>(
            _items.AsReadOnly());
    }

    public Task<T?> GetByIdAsync(int id)
    {
        T? entity = _items.FirstOrDefault(
            x => x.Id == id);

        return Task.FromResult(entity); //Used when a result is already available and needs to be returned as a task.
    }

    public Task AddAsync(T entity)
    {
        if (_items.Any(x => x.Id == entity.Id))
        {
            throw new ArgumentException(
                $"Entity with ID {entity.Id} already exists.");
        }

        _items.Add(entity);

        return Task.CompletedTask;
    }

    public Task UpdateAsync(T entity)
    {
        int index = _items.FindIndex(
            x => x.Id == entity.Id);

        if (index == -1)
        {
            throw new KeyNotFoundException(
                $"Entity with ID {entity.Id} not found.");
        }

        _items[index] = entity;

        return Task.CompletedTask; //Used when a method completes successfully without returning a value.
    }

    public Task DeleteAsync(int id)
    {
        T? entity = _items.FirstOrDefault(
            x => x.Id == id);

        if (entity == null)
        {
            throw new KeyNotFoundException(
                $"Entity with ID {id} not found.");
        }

        _items.Remove(entity);

        return Task.CompletedTask;
    }
}
