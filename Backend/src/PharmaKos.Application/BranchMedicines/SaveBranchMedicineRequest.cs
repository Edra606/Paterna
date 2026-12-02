namespace PharmaKos.Application.BranchMedicines;

/// <summary>Used to add stock to a branch and to change it. Only the quantity can change later.</summary>
public record SaveBranchMedicineRequest
{
    public int? BranchId { get; init; }

    public int? MedicineId { get; init; }

    public int? Quantity { get; init; }
}
