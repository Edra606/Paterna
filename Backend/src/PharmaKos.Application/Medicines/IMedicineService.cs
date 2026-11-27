namespace PharmaKos.Application.Medicines;

public interface IMedicineService
{
    Task<MedicineResponse> CreateAsync(SaveMedicineRequest request);

    Task<IReadOnlyList<MedicineResponse>> GetAllAsync();

    Task<MedicineResponse> GetByIdAsync(int id);

    Task<MedicineResponse> UpdateAsync(int id, SaveMedicineRequest request);

    Task DeleteAsync(int id);
}
