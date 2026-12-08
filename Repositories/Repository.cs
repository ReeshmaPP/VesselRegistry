
using VesselRegistry.Interfaces;
using VesselRegistry.Exceptions;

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
        var entity = _items.FirstOrDefault(
            x => x.Id == id);

        return Task.FromResult(entity);
    }

    public Task AddAsync(T entity)
    {
        if (_items.Any(x => x.Id == entity.Id))
        {
            throw new DuplicateEntityException(
                $"{typeof(T).Name} with ID " +
                $"{entity.Id} already exists.");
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
            throw new EntityNotFoundException(
                $"{typeof(T).Name} with ID " +
                $"{entity.Id} was not found.");
        }

        _items[index] = entity;

        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        var entity = _items.FirstOrDefault(
            x => x.Id == id);

        if (entity == null)
        {
            throw new EntityNotFoundException(
                $"{typeof(T).Name} with ID " +
                $"{id} was not found.");
        }

        _items.Remove(entity);

        return Task.CompletedTask;
    }
}
