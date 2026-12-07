namespace PharmaKos.Application.Reminders;

/// <summary>Used to create and to update a reminder. On update, missing fields keep their current value.</summary>
public record SaveReminderRequest
{
    public string? Description { get; init; }

    public int? MedicineId { get; init; }
}
