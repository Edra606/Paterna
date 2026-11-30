using System.Text.Json.Serialization;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Categories;

public record CategoryResponse
{
    public CategoryResponse(Category category)
    {
        Id = category.Id;
        Name = category.Name;
        Description = category.Description;
        CreatedAt = category.CreatedAt;
        UpdatedAt = category.UpdatedAt;
    }

    public int Id { get; }

    public string Name { get; }

    public string Description { get; }

    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; }

    [JsonPropertyName("updatedAt")]
    public DateTime UpdatedAt { get; }
}
