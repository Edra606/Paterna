namespace PharmaKos.Application.Reminders;

/// <summary>The <c>userId</c> arguments are the signed-in customer, who can only change their own reminders.</summary>
public interface IReminderService
{
    Task<ReminderResponse> CreateAsync(SaveReminderRequest request, int userId);

    Task<IReadOnlyList<ReminderResponse>> GetAllAsync();

    Task<IReadOnlyList<ReminderResponse>> GetMineAsync(int userId);

    Task<ReminderResponse> GetByIdAsync(int id);

    Task<ReminderResponse> UpdateAsync(int id, SaveReminderRequest request, int userId);

    Task DeleteAsync(int id, int userId);
}
