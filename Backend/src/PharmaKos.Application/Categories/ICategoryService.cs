namespace PharmaKos.Application.Categories;

public interface ICategoryService
{
    Task<CategoryResponse> CreateAsync(SaveCategoryRequest request);

    Task<IReadOnlyList<CategoryResponse>> GetAllAsync();

    Task<CategoryResponse> GetByIdAsync(int id);

    Task<CategoryResponse> UpdateAsync(int id, SaveCategoryRequest request);

    Task DeleteAsync(int id);
}
