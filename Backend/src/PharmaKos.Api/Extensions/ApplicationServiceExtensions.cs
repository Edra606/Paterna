using PharmaKos.Application.Branches;
using PharmaKos.Application.BranchMedicines;
using PharmaKos.Application.Categories;
using PharmaKos.Application.Common;
using PharmaKos.Application.Contacts;
using PharmaKos.Application.Customers;
using PharmaKos.Application.Favorites;
using PharmaKos.Application.Medicines;
using PharmaKos.Application.Pharmacies;
using PharmaKos.Application.Pharmacists;
using PharmaKos.Application.Profiles;
using PharmaKos.Application.Reminders;
using PharmaKos.Application.Reports;
using PharmaKos.Application.Users;
using PharmaKos.Application.WorkSchedules;

namespace PharmaKos.Api.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<BranchAccessPolicy>();
        services.AddScoped<UserAccountFactory>();

        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IPharmacistService, PharmacistService>();
        services.AddScoped<IPharmacyService, PharmacyService>();
        services.AddScoped<IBranchService, BranchService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IMedicineService, MedicineService>();
        services.AddScoped<IBranchMedicineService, BranchMedicineService>();
        services.AddScoped<IWorkScheduleService, WorkScheduleService>();
        services.AddScoped<IFavoriteService, FavoriteService>();
        services.AddScoped<IReminderService, ReminderService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IContactService, ContactService>();

        return services;
    }
}
