namespace PharmaKos.Domain.Entities;

public class Reminder : CustomerEntry
{
    private Reminder()
    {
    }

    public Reminder(Customer customer, Medicine medicine, string? description)
        : base(customer, medicine, description)
    {
    }
}
