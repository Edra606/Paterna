namespace PharmaKos.Domain.Common;

/// <summary>Base class for every entity that records when it was created and last changed.</summary>
public abstract class AuditableEntity
{
    public DateTime CreatedAt { get; private set; }

    public DateTime UpdatedAt { get; private set; }

    public void MarkCreated(DateTime utcNow)
    {
        CreatedAt = utcNow;
        UpdatedAt = utcNow;
    }

    public void MarkUpdated(DateTime utcNow) => UpdatedAt = utcNow;
}
