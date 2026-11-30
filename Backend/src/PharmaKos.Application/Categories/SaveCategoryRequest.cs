namespace PharmaKos.Application.Categories;

/// <summary>Used to create and to update a category. On update, missing fields keep their current value.</summary>
public record SaveCategoryRequest
{
    public string? Name { get; init; }

    public string? Description { get; init; }
}
