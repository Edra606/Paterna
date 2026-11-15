using PharmaKos.Domain.Common;

namespace PharmaKos.Domain.Entities;

public class Category : AuditableEntity
{
    private Category()
    {
    }

    public Category(string? name, string? description)
    {
        Name = Guard.Required(name, "Name", 100);
        Description = Guard.Required(description, "Description", 255);
    }

    public int Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    /// <summary>Changes the category. A null value keeps the current one.</summary>
    public void UpdateDetails(string? name, string? description)
    {
        Name = Guard.Required(name ?? Name, "Name", 100);
        Description = Guard.Required(description ?? Description, "Description", 255);
    }
}
