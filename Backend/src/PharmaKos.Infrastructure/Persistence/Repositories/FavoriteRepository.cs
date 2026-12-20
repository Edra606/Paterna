using Microsoft.EntityFrameworkCore;
using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Repositories;

public class FavoriteRepository(PharmaKosDbContext context) : IFavoriteRepository
{
    private IQueryable<Favorite> Query => context.Favorites
        .Include(favorite => favorite.User)
        .Include(favorite => favorite.Medicine);

    public async Task<IReadOnlyList<Favorite>> ListAsync() => await Query.ToListAsync();

    public async Task<IReadOnlyList<Favorite>> ListByUserAsync(int userId) =>
        await Query.Where(favorite => favorite.UserId == userId).ToListAsync();

    public Task<Favorite?> FindAsync(int userId, int medicineId) =>
        Query.FirstOrDefaultAsync(favorite => favorite.UserId == userId && favorite.MedicineId == medicineId);

    public void Add(Favorite favorite) => context.Favorites.Add(favorite);

    public void Remove(Favorite favorite) => context.Favorites.Remove(favorite);
}
