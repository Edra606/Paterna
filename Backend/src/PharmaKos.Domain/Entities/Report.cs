using PharmaKos.Domain.Common;

namespace PharmaKos.Domain.Entities;

public class Report : CustomerEntry
{
    private Report()
    {
    }

    public Report(Customer customer, Medicine? medicine, string? reportType, string? description)
        : base(customer, medicine, description)
    {
        ChangeType(reportType);
    }

    public string ReportType { get; private set; } = string.Empty;

    public void ChangeType(string? reportType) =>
        ReportType = Guard.Required(reportType, "Report type", 255);
}
