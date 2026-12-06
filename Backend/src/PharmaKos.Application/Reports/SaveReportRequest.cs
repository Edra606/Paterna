namespace PharmaKos.Application.Reports;

/// <summary>Used to create and to update a report. On update, missing fields keep their current value.</summary>
public record SaveReportRequest
{
    public string? ReportType { get; init; }

    public string? Description { get; init; }

    public int? MedicineId { get; init; }
}
