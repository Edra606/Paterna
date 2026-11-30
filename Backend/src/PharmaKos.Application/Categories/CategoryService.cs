using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;
using PharmaKos.Domain.Exceptions;

namespace PharmaKos.Application.Categories;

public class CategoryService(ICategoryRepository categories, IUnitOfWork unitOfWork) : ICategoryService
{
    public async Task<CategoryResponse> CreateAsync(SaveCategoryRequest request)
    {
        var category = new Category(request.Name, request.Description);

        categories.Add(category);
        await unitOfWork.SaveChangesAsync();

        return new CategoryResponse(category);
    }

    public async Task<IReadOnlyList<CategoryResponse>> GetAllAsync()
    {
        var all = await categories.ListAsync();

        return all.Select(category => new CategoryResponse(category)).ToList();
    }

    public async Task<CategoryResponse> GetByIdAsync(int id) => new(await FindAsync(id));

    public async Task<CategoryResponse> UpdateAsync(int id, SaveCategoryRequest request)
    {
        var category = await FindAsync(id);

        category.UpdateDetails(request.Name, request.Description);
        await unitOfWork.SaveChangesAsync();

        return new CategoryResponse(category);
    }

    public async Task DeleteAsync(int id)
    {
        categories.Remove(await FindAsync(id));
        await unitOfWork.SaveChangesAsync();
    }

    private async Task<Category> FindAsync(int id) =>
        await categories.FindByIdAsync(id) ?? throw new NotFoundException("Category not found");
}
