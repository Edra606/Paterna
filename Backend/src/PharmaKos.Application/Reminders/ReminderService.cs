using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;
using PharmaKos.Domain.Exceptions;

namespace PharmaKos.Application.Reminders;

public class ReminderService(
    IReminderRepository reminders,
    ICustomerRepository customers,
    IMedicineRepository medicines,
    IUnitOfWork unitOfWork) : IReminderService
{
    public async Task<ReminderResponse> CreateAsync(SaveReminderRequest request, int userId)
    {
        if (string.IsNullOrWhiteSpace(request.Description) || request.MedicineId is not { } medicineId)
        {
            throw new ValidationException("Description and medicine are required");
        }

        var customer = await FindCustomerAsync(userId);
        var reminder = new Reminder(customer, await FindMedicineAsync(medicineId), request.Description);

        reminders.Add(reminder);
        await unitOfWork.SaveChangesAsync();

        return new ReminderResponse(reminder);
    }

    public async Task<IReadOnlyList<ReminderResponse>> GetAllAsync() =>
        ToResponses(await reminders.ListAsync());

    public async Task<IReadOnlyList<ReminderResponse>> GetMineAsync(int userId)
    {
        var customer = await FindCustomerAsync(userId);

        return ToResponses(await reminders.ListByCustomerAsync(customer.CustomerId));
    }

    public async Task<ReminderResponse> GetByIdAsync(int id) => new(await FindAsync(id));

    public async Task<ReminderResponse> UpdateAsync(int id, SaveReminderRequest request, int userId)
    {
        var reminder = await FindOwnAsync(id, userId);

        if (request.MedicineId is { } medicineId)
        {
            reminder.ChangeMedicine(await FindMedicineAsync(medicineId));
        }

        reminder.ChangeDescription(request.Description ?? reminder.Description);
        await unitOfWork.SaveChangesAsync();

        return new ReminderResponse(reminder);
    }

    public async Task DeleteAsync(int id, int userId)
    {
        reminders.Remove(await FindOwnAsync(id, userId));
        await unitOfWork.SaveChangesAsync();
    }

    private static List<ReminderResponse> ToResponses(IEnumerable<Reminder> items) =>
        items.Select(item => new ReminderResponse(item)).ToList();

    private async Task<Reminder> FindAsync(int id) =>
        await reminders.FindByIdAsync(id) ?? throw new NotFoundException("Reminder not found");

    private async Task<Reminder> FindOwnAsync(int id, int userId)
    {
        var reminder = await FindAsync(id);
        var customer = await FindCustomerAsync(userId);

        // Someone else's reminder is reported as missing, so its ID is not confirmed.
        return reminder.BelongsTo(customer) ? reminder : throw new NotFoundException("Reminder not found");
    }

    private async Task<Customer> FindCustomerAsync(int userId) =>
        await customers.FindByUserIdAsync(userId) ?? throw new NotFoundException("Customer profile not found");

    private async Task<Medicine> FindMedicineAsync(int id) =>
        await medicines.FindByIdAsync(id) ?? throw new NotFoundException("Medicine not found");
}
