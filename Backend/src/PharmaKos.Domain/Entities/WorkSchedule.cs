using PharmaKos.Domain.Common;
using PharmaKos.Domain.Exceptions;

namespace PharmaKos.Domain.Entities;

/// <summary>The opening hours of a branch on one day of the week.</summary>
public class WorkSchedule : AuditableEntity
{
    private WorkSchedule()
    {
    }

    public WorkSchedule(Branch branch, string? day, TimeOnly openHour, TimeOnly closingHour)
    {
        Branch = branch;
        BranchId = branch.BranchId;
        Day = Guard.Required(day, "Day", 255);
        SetHours(openHour, closingHour);
    }

    public int ScheduleId { get; private set; }

    public TimeOnly OpenHour { get; private set; }

    public TimeOnly ClosingHour { get; private set; }

    public string Day { get; private set; } = string.Empty;

    public int BranchId { get; private set; }

    public Branch Branch { get; private set; } = null!;

    /// <summary>Changes the schedule. A null value keeps the current one.</summary>
    public void UpdateDetails(string? day, TimeOnly? openHour, TimeOnly? closingHour)
    {
        Day = Guard.Required(day ?? Day, "Day", 255);
        SetHours(openHour ?? OpenHour, closingHour ?? ClosingHour);
    }

    public void MoveTo(Branch branch)
    {
        Branch = branch;
        BranchId = branch.BranchId;
    }

    private void SetHours(TimeOnly openHour, TimeOnly closingHour)
    {
        if (openHour >= closingHour)
        {
            throw new ValidationException("Opening hour must be earlier than closing hour");
        }

        OpenHour = openHour;
        ClosingHour = closingHour;
    }
}
