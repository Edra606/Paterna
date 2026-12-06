namespace PharmaKos.Application.Reports;

public interface IReportService
{
    Task<ReportResponse> CreateAsync(SaveReportRequest request, int userId);

    Task<IReadOnlyList<ReportResponse>> GetAllAsync();

    Task<IReadOnlyList<ReportResponse>> GetMineAsync(int userId);

    Task<ReportResponse> GetByIdAsync(int id);

    Task<ReportResponse> UpdateAsync(int id, SaveReportRequest request);

    Task DeleteAsync(int id);
}
