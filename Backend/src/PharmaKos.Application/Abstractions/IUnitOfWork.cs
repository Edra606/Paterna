namespace PharmaKos.Application.Abstractions;

/// <summary>Saves everything that changed during a request in one transaction.</summary>
public interface IUnitOfWork
{
    Task SaveChangesAsync();
}
