using PharmaKos.Application.Medicines;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Common;

/// <summary>The fields that reminders and reports have in common.</summary>
public abstract record CustomerEntryResponse
{
    protected CustomerEntryResponse(CustomerEntry entry)
    {
        var account = entry.Customer.User;

        Id = entry.Id;
        Description = entry.Description;
        CustomerId = entry.CustomerId;
        MedicineId = entry.MedicineId;
        Medicine = MedicineSummary.From(entry.Medicine);
        Customer = new CustomerSummary(entry.CustomerId, new PersonName(account.FirstName, account.LastName));
    }

    public int Id { get; }

    public string Description { get; }

    public int CustomerId { get; }

    public int? MedicineId { get; }

    public MedicineSummary? Medicine { get; }

    public CustomerSummary Customer { get; }
}

public record CustomerSummary(int CustomerId, PersonName User);

public record PersonName(string FirstName, string LastName);
