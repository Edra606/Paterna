using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.WorkSchedules;

public record WorkScheduleResponse
{
    private const string TimeFormat = "HH\\:mm\\:ss";

    public WorkScheduleResponse(WorkSchedule schedule)
    {
        ScheduleId = schedule.ScheduleId;
        OpenHour = schedule.OpenHour.ToString(TimeFormat);
        ClosingHour = schedule.ClosingHour.ToString(TimeFormat);
        Day = schedule.Day;
        BranchId = schedule.BranchId;
    }

    public int ScheduleId { get; }

    public string OpenHour { get; }

    public string ClosingHour { get; }

    public string Day { get; }

    public int BranchId { get; }
}
