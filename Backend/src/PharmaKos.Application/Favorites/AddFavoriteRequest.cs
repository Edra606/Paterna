namespace PharmaKos.Application.Favorites;

public record AddFavoriteRequest
{
    public int? MedicineId { get; init; }
}
