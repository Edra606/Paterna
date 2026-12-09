using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;
using PharmaKos.Domain.Exceptions;

namespace PharmaKos.Application.Reports;

public class ReportService(
    IReportRepository reports,
    ICustomerRepository customers,
    IMedicineRepository medicines,
    IUnitOfWork unitOfWork) : IReportService
{
    public async Task<ReportResponse> CreateAsync(SaveReportRequest request, int userId)
    {
        var customer = await FindCustomerAsync(userId);

        // A report can be about a medicine, but it does not have to be.
        var medicine = request.MedicineId is { } medicineId ? await FindMedicineAsync(medicineId) : null;
        var report = new Report(customer, medicine, request.ReportType, request.Description);

        reports.Add(report);
        await unitOfWork.SaveChangesAsync();

        return new ReportResponse(report);
    }

    public async Task<IReadOnlyList<ReportResponse>> GetAllAsync() => ToResponses(await reports.ListAsync());

    public async Task<IReadOnlyList<ReportResponse>> GetMineAsync(int userId)
    {
        var customer = await FindCustomerAsync(userId);

        return ToResponses(await reports.ListByCustomerAsync(customer.CustomerId));
    }

    public async Task<ReportResponse> GetByIdAsync(int id) => new(await FindAsync(id));

    public async Task<ReportResponse> UpdateAsync(int id, SaveReportRequest request)
    {
        var report = await FindAsync(id);

        if (request.MedicineId is { } medicineId)
        {
            report.ChangeMedicine(await FindMedicineAsync(medicineId));
        }

        if (!string.IsNullOrWhiteSpace(request.ReportType))
        {
            report.ChangeType(request.ReportType);
        }

        if (!string.IsNullOrWhiteSpace(request.Description))
        {
            report.ChangeDescription(request.Description);
        }

        await unitOfWork.SaveChangesAsync();

        return new ReportResponse(report);
    }

    public async Task DeleteAsync(int id)
    {
        reports.Remove(await FindAsync(id));
        await unitOfWork.SaveChangesAsync();
    }

    private static List<ReportResponse> ToResponses(IEnumerable<Report> items) =>
        items.Select(item => new ReportResponse(item)).ToList();

    private async Task<Report> FindAsync(int id) =>
        await reports.FindByIdAsync(id) ?? throw new NotFoundException("Report not found");

    private async Task<Customer> FindCustomerAsync(int userId) =>
        await customers.FindByUserIdAsync(userId) ?? throw new NotFoundException("Customer profile not found");

    private async Task<Medicine> FindMedicineAsync(int id) =>
        await medicines.FindByIdAsync(id) ?? throw new NotFoundException("Medicine not found");
}
