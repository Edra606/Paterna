using System.Text.Json.Serialization;
using PharmaKos.Application.Categories;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Medicines;

public record MedicineResponse
{
    public MedicineResponse(Medicine medicine)
    {
        MedicineId = medicine.MedicineId;
        Name = medicine.Name;
        Miligrams = medicine.Miligrams;
        Description = medicine.Description;
        CategoryId = medicine.CategoryId;
        CreatedAt = medicine.CreatedAt;
        UpdatedAt = medicine.UpdatedAt;
        Category = new CategoryResponse(medicine.Category);
    }

    public int MedicineId { get; }

    public string Name { get; }

    public int Miligrams { get; }

    public string Description { get; }

    public int CategoryId { get; }

    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; }

    [JsonPropertyName("updatedAt")]
    public DateTime UpdatedAt { get; }

    public CategoryResponse Category { get; }
}
