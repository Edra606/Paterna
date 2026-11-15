namespace PharmaKos.Domain.Entities;

public class Pharmacist : UserProfile
{
    private Pharmacist()
    {
    }

    public Pharmacist(User user, Branch? branch, PharmacistStatus status = PharmacistStatus.Pending)
        : base(user, RoleNames.Pharmacist)
    {
        Status = status;

        if (branch is not null)
        {
            AssignToBranch(branch);
        }
    }

    public int PharmacistId { get; private set; }

    public int? BranchId { get; private set; }

    public Branch? Branch { get; private set; }

    public PharmacistStatus Status { get; private set; }

    public void AssignToBranch(Branch branch)
    {
        Branch = branch;
        BranchId = branch.BranchId;
    }

    public void ChangeStatus(PharmacistStatus status) => Status = status;
}
