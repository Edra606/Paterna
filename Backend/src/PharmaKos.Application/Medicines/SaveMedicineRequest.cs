namespace PharmaKos.Application.Medicines;

/// <summary>Used to create and to update a medicine. On update, missing fields keep their current value.</summary>
public record SaveMedicineRequest
{
    public string? Name { get; init; }

    public int? Miligrams { get; init; }

    public string? Description { get; init; }

    public int? CategoryId { get; init; }
}
