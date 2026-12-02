namespace PharmaKos.Application.WorkSchedules;

/// <summary>Used to create and to update a schedule. On update, missing fields keep their current value.</summary>
public record SaveWorkScheduleRequest
{
    /// <summary>A time such as "08:00" or "08:00:00".</summary>
    public string? OpenHour { get; init; }

    /// <summary>A time such as "17:30" or "17:30:00".</summary>
    public string? ClosingHour { get; init; }

    public string? Day { get; init; }

    public int? BranchId { get; init; }
}
