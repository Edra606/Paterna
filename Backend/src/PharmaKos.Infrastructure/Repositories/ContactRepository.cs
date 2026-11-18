using System.Linq.Expressions;
using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Repositories;

public class ContactRepository(PharmaKosDbContext context) : Repository<Contact>(context), IContactRepository
{
    protected override Expression<Func<Contact, int>> Id => contact => contact.ContactId;
}
