namespace PharmaKos.Application.Favorites;

public interface IFavoriteService
{
    Task<FavoriteResponse> AddAsync(int userId, AddFavoriteRequest request);

    Task<IReadOnlyList<FavoriteResponse>> GetAllAsync();

    Task<IReadOnlyList<FavoriteResponse>> GetByUserAsync(int userId);

    Task<FavoriteResponse> GetAsync(int userId, int medicineId);

    Task DeleteAsync(int userId, int medicineId);
}
