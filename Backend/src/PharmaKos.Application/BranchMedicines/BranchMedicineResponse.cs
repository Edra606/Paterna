using System.Text.Json.Serialization;
using PharmaKos.Application.Branches;
using PharmaKos.Application.Medicines;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.BranchMedicines;

public record BranchMedicineResponse
{
    public BranchMedicineResponse(BranchMedicine branchMedicine)
    {
        Id = branchMedicine.Id;
        BranchId = branchMedicine.BranchId;
        MedicineId = branchMedicine.MedicineId;
        Quantity = branchMedicine.Quantity;
        CreatedAt = branchMedicine.CreatedAt;
        UpdatedAt = branchMedicine.UpdatedAt;
        Branch = new BranchResponse(branchMedicine.Branch);
        Medicine = new MedicineResponse(branchMedicine.Medicine);
    }

    public int Id { get; }

    public int BranchId { get; }

    public int MedicineId { get; }

    public int Quantity { get; }

    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; }

    [JsonPropertyName("updatedAt")]
    public DateTime UpdatedAt { get; }

    public BranchResponse Branch { get; }

    public MedicineResponse Medicine { get; }
}
