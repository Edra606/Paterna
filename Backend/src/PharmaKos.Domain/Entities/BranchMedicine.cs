using PharmaKos.Domain.Common;
using PharmaKos.Domain.Exceptions;

namespace PharmaKos.Domain.Entities;

/// <summary>How much of a medicine a branch has in stock.</summary>
public class BranchMedicine : AuditableEntity
{
    private BranchMedicine()
    {
    }

    public BranchMedicine(Branch branch, Medicine medicine, int quantity)
    {
        Branch = branch;
        BranchId = branch.BranchId;
        Medicine = medicine;
        MedicineId = medicine.MedicineId;
        ChangeQuantity(quantity);
    }

    public int Id { get; private set; }

    public int BranchId { get; private set; }

    public Branch Branch { get; private set; } = null!;

    public int MedicineId { get; private set; }

    public Medicine Medicine { get; private set; } = null!;

    public int Quantity { get; private set; }

    public void ChangeQuantity(int quantity)
    {
        if (quantity < 0)
        {
            throw new ValidationException("Quantity must be a non-negative integer");
        }

        Quantity = quantity;
    }
}
