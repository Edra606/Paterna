using PharmaKos.Domain.Common;

namespace PharmaKos.Domain.Entities;

public class Medicine : AuditableEntity
{
    private Medicine()
    {
    }

    public Medicine(string? name, int? miligrams, string? description, Category category)
    {
        Name = Guard.Required(name, "Name", 150);
        Miligrams = Guard.Positive(miligrams, "Miligrams");
        Description = Guard.Required(description, "Description", 255);
        Category = category;
        CategoryId = category.Id;
    }

    public int MedicineId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    /// <summary>Spelled like the database column and the API field.</summary>
    public int Miligrams { get; private set; }

    public string Description { get; private set; } = string.Empty;

    public int CategoryId { get; private set; }

    public Category Category { get; private set; } = null!;

    /// <summary>Changes the medicine. A null value keeps the current one.</summary>
    public void UpdateDetails(string? name, int? miligrams, string? description)
    {
        Name = Guard.Required(name ?? Name, "Name", 150);
        Miligrams = Guard.Positive(miligrams ?? Miligrams, "Miligrams");
        Description = Guard.Required(description ?? Description, "Description", 255);
    }

    public void MoveToCategory(Category category)
    {
        Category = category;
        CategoryId = category.Id;
    }
}
