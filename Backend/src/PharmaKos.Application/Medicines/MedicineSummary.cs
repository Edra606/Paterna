using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Medicines;

/// <summary>The short form shown inside favorites, reminders and reports.</summary>
public record MedicineSummary(int MedicineId, string Name)
{
    public static MedicineSummary? From(Medicine? medicine) =>
        medicine is null ? null : new MedicineSummary(medicine.MedicineId, medicine.Name);
}
