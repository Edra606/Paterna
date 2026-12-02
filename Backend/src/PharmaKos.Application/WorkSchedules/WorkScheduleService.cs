using System.Globalization;
using PharmaKos.Application.Abstractions;
using PharmaKos.Application.Common;
using PharmaKos.Domain.Entities;
using PharmaKos.Domain.Exceptions;

namespace PharmaKos.Application.WorkSchedules;

public class WorkScheduleService(
    IWorkScheduleRepository schedules,
    BranchAccessPolicy branchAccess,
    IUnitOfWork unitOfWork) : IWorkScheduleService
{
    public async Task<WorkScheduleResponse> CreateAsync(SaveWorkScheduleRequest request, CurrentUser user)
    {
        if (ParseTime(request.OpenHour) is not { } openHour ||
            ParseTime(request.ClosingHour) is not { } closingHour ||
            string.IsNullOrWhiteSpace(request.Day) ||
            request.BranchId is not { } branchId)
        {
            throw new ValidationException("All work schedule fields are required");
        }

        var branch = await branchAccess.GetManagedBranchAsync(branchId, user);
        var schedule = new WorkSchedule(branch, request.Day, openHour, closingHour);

        schedules.Add(schedule);
        await unitOfWork.SaveChangesAsync();

        return new WorkScheduleResponse(schedule);
    }

    public async Task<IReadOnlyList<WorkScheduleResponse>> GetAllAsync(CurrentUser user)
    {
        if (user.IsAdmin)
        {
            return ToResponses(await schedules.ListAsync());
        }

        var pharmacy = await branchAccess.GetOwnPharmacyAsync(user);

        return ToResponses(await schedules.ListByPharmacyAsync(pharmacy.LicenseId));
    }

    public async Task<IReadOnlyList<WorkScheduleResponse>> GetByBranchAsync(int branchId, CurrentUser user)
    {
        await branchAccess.GetManagedBranchAsync(branchId, user);

        return ToResponses(await schedules.ListByBranchAsync(branchId));
    }

    public async Task<WorkScheduleResponse> GetByIdAsync(int id, CurrentUser user) =>
        new(await FindManagedAsync(id, user));

    public async Task<WorkScheduleResponse> UpdateAsync(int id, SaveWorkScheduleRequest request, CurrentUser user)
    {
        var schedule = await FindManagedAsync(id, user);

        if (request.BranchId is { } branchId)
        {
            schedule.MoveTo(await branchAccess.GetManagedBranchAsync(branchId, user));
        }

        schedule.UpdateDetails(request.Day, ParseTime(request.OpenHour), ParseTime(request.ClosingHour));
        await unitOfWork.SaveChangesAsync();

        return new WorkScheduleResponse(schedule);
    }

    public async Task DeleteAsync(int id, CurrentUser user)
    {
        schedules.Remove(await FindManagedAsync(id, user));
        await unitOfWork.SaveChangesAsync();
    }

    private static List<WorkScheduleResponse> ToResponses(IEnumerable<WorkSchedule> items) =>
        items.Select(item => new WorkScheduleResponse(item)).ToList();

    private static TimeOnly? ParseTime(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return TimeOnly.TryParse(value, CultureInfo.InvariantCulture, out var time)
            ? time
            : throw new ValidationException($"'{value}' is not a valid time");
    }

    private async Task<WorkSchedule> FindManagedAsync(int id, CurrentUser user)
    {
        var schedule = await schedules.FindByIdAsync(id)
            ?? throw new NotFoundException("Work schedule not found");

        await branchAccess.EnsureCanManageAsync(schedule.Branch, user);

        return schedule;
    }
}
