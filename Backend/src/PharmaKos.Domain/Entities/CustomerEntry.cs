using PharmaKos.Domain.Common;

namespace PharmaKos.Domain.Entities;

/// <summary>
/// Base class for what a customer writes down about a medicine: a <see cref="Reminder"/> or a <see cref="Report"/>.
/// </summary>
public abstract class CustomerEntry
{
    protected CustomerEntry()
    {
    }

    protected CustomerEntry(Customer customer, Medicine? medicine, string? description)
    {
        Customer = customer;
        CustomerId = customer.CustomerId;
        Description = Guard.Required(description, "Description", 255);

        if (medicine is not null)
        {
            ChangeMedicine(medicine);
        }
    }

    public int Id { get; private set; }

    public string Description { get; private set; } = string.Empty;

    public int CustomerId { get; private set; }

    public Customer Customer { get; private set; } = null!;

    public int? MedicineId { get; private set; }

    public Medicine? Medicine { get; private set; }

    public bool BelongsTo(Customer customer) => CustomerId == customer.CustomerId;

    public void ChangeDescription(string? description) =>
        Description = Guard.Required(description, "Description", 255);

    public void ChangeMedicine(Medicine medicine)
    {
        Medicine = medicine;
        MedicineId = medicine.MedicineId;
    }
}
