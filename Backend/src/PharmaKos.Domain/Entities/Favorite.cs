namespace PharmaKos.Domain.Entities;

/// <summary>A medicine that a user has marked as a favorite.</summary>
public class Favorite
{
    private Favorite()
    {
    }

    public Favorite(User user, Medicine medicine)
    {
        User = user;
        UserId = user.UserId;
        Medicine = medicine;
        MedicineId = medicine.MedicineId;
    }

    public int UserId { get; private set; }

    public User User { get; private set; } = null!;

    public int MedicineId { get; private set; }

    public Medicine Medicine { get; private set; } = null!;
}
