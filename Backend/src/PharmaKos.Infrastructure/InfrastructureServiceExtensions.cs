using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MySqlConnector;
using PharmaKos.Application.Abstractions;
using PharmaKos.Infrastructure.Persistence;
using PharmaKos.Infrastructure.Persistence.Repositories;
using PharmaKos.Infrastructure.Security;

namespace PharmaKos.Infrastructure;

public static class InfrastructureServiceExtensions
{
    private const string ConnectionStringName = "PharmaKos";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddPersistence(configuration);
        services.AddSecurity(configuration);

        return services;
    }

    private static void AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException($"ConnectionStrings:{ConnectionStringName} is not set");
        var serverVersion = DetectServerVersion(connectionString);

        services.AddDbContext<PharmaKosDbContext>(options => options.UseMySql(connectionString, serverVersion));
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<PharmaKosDbContext>());

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IAdministratorRepository, AdministratorRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IPharmacistRepository, PharmacistRepository>();
        services.AddScoped<IPharmacyRepository, PharmacyRepository>();
        services.AddScoped<IBranchRepository, BranchRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IMedicineRepository, MedicineRepository>();
        services.AddScoped<IBranchMedicineRepository, BranchMedicineRepository>();
        services.AddScoped<IWorkScheduleRepository, WorkScheduleRepository>();
        services.AddScoped<IFavoriteRepository, FavoriteRepository>();
        services.AddScoped<IReminderRepository, ReminderRepository>();
        services.AddScoped<IReportRepository, ReportRepository>();
        services.AddScoped<IContactRepository, ContactRepository>();
    }

    private static void AddSecurity(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(
                options => options.HasValidSecrets(),
                "Jwt:AccessTokenSecret and Jwt:RefreshTokenSecret must be two different values of at least 32 characters")
            .ValidateOnStart();

        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();
    }

    /// <summary>Connects once at startup, which also stops the app early when the database is not available.</summary>
    private static ServerVersion DetectServerVersion(string connectionString)
    {
        try
        {
            return ServerVersion.AutoDetect(connectionString);
        }
        catch (MySqlException exception)
        {
            throw new InvalidOperationException(
                "Could not connect to MySQL. Check that it is running, that the database exists, " +
                $"and that ConnectionStrings:{ConnectionStringName} in appsettings.json is correct.",
                exception);
        }
    }
}
