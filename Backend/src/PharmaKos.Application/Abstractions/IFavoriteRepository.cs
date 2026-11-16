using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Abstractions;

/// <summary>Favorites have no ID of their own. The user and the medicine together identify one.</summary>
public interface IFavoriteRepository
{
    Task<IReadOnlyList<Favorite>> ListAsync();

    Task<IReadOnlyList<Favorite>> ListByUserAsync(int userId);

    Task<Favorite?> FindAsync(int userId, int medicineId);

    void Add(Favorite favorite);

    void Remove(Favorite favorite);
}
