using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;
using PharmaKos.Domain.Exceptions;

namespace PharmaKos.Application.Medicines;

public class MedicineService(
    IMedicineRepository medicines,
    ICategoryRepository categories,
    IUnitOfWork unitOfWork) : IMedicineService
{
    public async Task<MedicineResponse> CreateAsync(SaveMedicineRequest request)
    {
        var category = await FindCategoryAsync(
            request.CategoryId ?? throw new ValidationException("Category is required"));

        var medicine = new Medicine(request.Name, request.Miligrams, request.Description, category);

        medicines.Add(medicine);
        await unitOfWork.SaveChangesAsync();

        return new MedicineResponse(medicine);
    }

    public async Task<IReadOnlyList<MedicineResponse>> GetAllAsync()
    {
        var all = await medicines.ListAsync();

        return all.Select(medicine => new MedicineResponse(medicine)).ToList();
    }

    public async Task<MedicineResponse> GetByIdAsync(int id) => new(await FindAsync(id));

    public async Task<MedicineResponse> UpdateAsync(int id, SaveMedicineRequest request)
    {
        var medicine = await FindAsync(id);

        if (request.CategoryId is { } categoryId)
        {
            medicine.MoveToCategory(await FindCategoryAsync(categoryId));
        }

        medicine.UpdateDetails(request.Name, request.Miligrams, request.Description);
        await unitOfWork.SaveChangesAsync();

        return new MedicineResponse(medicine);
    }

    public async Task DeleteAsync(int id)
    {
        medicines.Remove(await FindAsync(id));
        await unitOfWork.SaveChangesAsync();
    }

    private async Task<Medicine> FindAsync(int id) =>
        await medicines.FindByIdAsync(id) ?? throw new NotFoundException("Medicine not found");

    private async Task<Category> FindCategoryAsync(int id) =>
        await categories.FindByIdAsync(id) ?? throw new NotFoundException("Category not found");
}
