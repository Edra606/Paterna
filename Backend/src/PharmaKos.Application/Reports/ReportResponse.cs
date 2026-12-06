using PharmaKos.Application.Common;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Reports;

public record ReportResponse : CustomerEntryResponse
{
    public ReportResponse(Report report)
        : base(report)
    {
        ReportType = report.ReportType;
    }

    public string ReportType { get; }
}
