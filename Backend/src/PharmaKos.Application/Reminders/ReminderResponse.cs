using PharmaKos.Application.Common;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Reminders;

public record ReminderResponse : CustomerEntryResponse
{
    public ReminderResponse(Reminder reminder)
        : base(reminder)
    {
    }
}
