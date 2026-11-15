namespace PharmaKos.Application.Abstractions;

/// <summary>Operations shared by every repository whose records have a numeric ID.</summary>
public interface IRepository<TEntity>
    where TEntity : class
{
    Task<IReadOnlyList<TEntity>> ListAsync();

    Task<TEntity?> FindByIdAsync(int id);

    void Add(TEntity entity);

    void Remove(TEntity entity);
}
