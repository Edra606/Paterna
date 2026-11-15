using PharmaKos.Domain.Common;

namespace PharmaKos.Domain.Entities;

public class Administrator : UserProfile
{
    private Administrator()
    {
    }

    public Administrator(User user, string? department)
        : base(user, RoleNames.Admin)
    {
        Department = Guard.Required(department, "Department", 100);
    }

    public int AdministratorId { get; private set; }

    public string Department { get; private set; } = string.Empty;
}
