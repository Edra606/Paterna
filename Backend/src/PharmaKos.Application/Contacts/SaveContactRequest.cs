namespace PharmaKos.Application.Contacts;

/// <summary>Used to create and to update a message. On update, missing fields keep their current value.</summary>
public record SaveContactRequest
{
    public string? Name { get; init; }

    public string? Email { get; init; }

    public string? Message { get; init; }
}
