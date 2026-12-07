using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;
using PharmaKos.Domain.Exceptions;

namespace PharmaKos.Application.Favorites;

public class FavoriteService(
    IFavoriteRepository favorites,
    IUserRepository users,
    IMedicineRepository medicines,
    IUnitOfWork unitOfWork) : IFavoriteService
{
    public async Task<FavoriteResponse> AddAsync(int userId, AddFavoriteRequest request)
    {
        if (request.MedicineId is not { } medicineId)
        {
            throw new ValidationException("Medicine ID is required");
        }

        if (await favorites.FindAsync(userId, medicineId) is not null)
        {
            throw new ConflictException("Medicine is already in favorites");
        }

        var user = await users.FindByIdAsync(userId) ?? throw new NotFoundException("User not found");
        var medicine = await medicines.FindByIdAsync(medicineId)
            ?? throw new NotFoundException("Medicine not found");

        var favorite = new Favorite(user, medicine);

        favorites.Add(favorite);
        await unitOfWork.SaveChangesAsync();

        return new FavoriteResponse(favorite);
    }

    public async Task<IReadOnlyList<FavoriteResponse>> GetAllAsync() =>
        ToResponses(await favorites.ListAsync());

    public async Task<IReadOnlyList<FavoriteResponse>> GetByUserAsync(int userId) =>
        ToResponses(await favorites.ListByUserAsync(userId));

    public async Task<FavoriteResponse> GetAsync(int userId, int medicineId) =>
        new(await FindAsync(userId, medicineId));

    public async Task DeleteAsync(int userId, int medicineId)
    {
        favorites.Remove(await FindAsync(userId, medicineId));
        await unitOfWork.SaveChangesAsync();
    }

    private static List<FavoriteResponse> ToResponses(IEnumerable<Favorite> items) =>
        items.Select(item => new FavoriteResponse(item)).ToList();

    private async Task<Favorite> FindAsync(int userId, int medicineId) =>
        await favorites.FindAsync(userId, medicineId) ?? throw new NotFoundException("Favorite not found");
}
