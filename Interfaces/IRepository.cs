using VesselRegistry.Interfaces;
public interface IRepository<T> where T : class, IEntity // generic type constraint, T must be a reference type and implement the IEntity interface.
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
}
