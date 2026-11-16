using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Common;
using PharmaKos.Domain.Entities;
using PharmaKos.Domain.Exceptions;

namespace PharmaKos.Infrastructure.Persistence;

/// <summary>Maps the entities to the existing pharmkos MySQL tables.</summary>
public class PharmaKosDbContext(DbContextOptions<PharmaKosDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<User> Users => Set<User>();

    public DbSet<Role> Roles => Set<Role>();

    public DbSet<UserRole> UserRoles => Set<UserRole>();

    public DbSet<Administrator> Administrators => Set<Administrator>();

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Pharmacist> Pharmacists => Set<Pharmacist>();

    public DbSet<Pharmacy> Pharmacies => Set<Pharmacy>();

    public DbSet<Branch> Branches => Set<Branch>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Medicine> Medicines => Set<Medicine>();

    public DbSet<BranchMedicine> BranchMedicines => Set<BranchMedicine>();

    public DbSet<WorkSchedule> WorkSchedules => Set<WorkSchedule>();

    public DbSet<Favorite> Favorites => Set<Favorite>();

    public DbSet<Reminder> Reminders => Set<Reminder>();

    public DbSet<Report> Reports => Set<Report>();

    public DbSet<Contact> Contacts => Set<Contact>();

    async Task IUnitOfWork.SaveChangesAsync()
    {
        SetTimestamps();

        try
        {
            await SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (exception.InnerException is MySqlException mySqlException)
        {
            throw Translate(mySqlException) ?? (Exception)exception;
        }
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>()
            .HaveConversion<UtcDateTimeConverter>()
            .HaveColumnType("datetime");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PharmaKosDbContext).Assembly);

        UseExistingColumnNames(modelBuilder);
    }

    /// <summary>Columns are snake_case (first_name), except the two timestamps, which are camelCase (createdAt).</summary>
    private static void UseExistingColumnNames(ModelBuilder modelBuilder)
    {
        foreach (var property in modelBuilder.Model.GetEntityTypes().SelectMany(entity => entity.GetProperties()))
        {
            var isTimestamp = property.Name is nameof(AuditableEntity.CreatedAt) or nameof(AuditableEntity.UpdatedAt);
            var namingPolicy = isTimestamp ? JsonNamingPolicy.CamelCase : JsonNamingPolicy.SnakeCaseLower;

            property.SetColumnName(namingPolicy.ConvertName(property.Name));
        }
    }

    private static PharmaKosException? Translate(MySqlException exception) => exception.ErrorCode switch
    {
        MySqlErrorCode.DuplicateKeyEntry =>
            new ConflictException("A record with the same details already exists"),
        MySqlErrorCode.RowIsReferenced2 =>
            new ConflictException("This record cannot be deleted because other records still use it"),
        MySqlErrorCode.NoReferencedRow2 =>
            new ConflictException("A related record no longer exists"),
        _ => null
    };

    private void SetTimestamps()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.MarkCreated(now);
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.MarkUpdated(now);
            }
        }
    }
}
