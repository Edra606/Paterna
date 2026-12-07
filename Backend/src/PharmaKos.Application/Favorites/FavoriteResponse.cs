using PharmaKos.Application.Medicines;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Favorites;

public record FavoriteResponse
{
    public FavoriteResponse(Favorite favorite)
    {
        UserId = favorite.UserId;
        MedicineId = favorite.MedicineId;
        User = new FavoriteUser(favorite.User.UserId, favorite.User.FirstName, favorite.User.LastName);
        Medicine = MedicineSummary.From(favorite.Medicine);
    }

    public int UserId { get; }

    public int MedicineId { get; }

    public FavoriteUser User { get; }

    public MedicineSummary? Medicine { get; }
}

public record FavoriteUser(int UserId, string FirstName, string LastName);
