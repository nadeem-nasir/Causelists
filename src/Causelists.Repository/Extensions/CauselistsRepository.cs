using Microsoft.Extensions.DependencyInjection;
using Causelists.Common.Interfaces;

namespace Causelists.Repository
{
   public static class CauselistsRepository
    {
        
        public static IServiceCollection AddCauselistsRepository(this IServiceCollection services)
        {
            services.AddTransient<IRepositoryBase, RepositoryBase>();
            services.AddTransient<IAddressRepository, AddressRepository>();
            services.AddTransient<ICaseHearingHistoryRepository, CaseHearingHistoryRepository>();
            services.AddTransient<ICasePaymentRepository, CasePaymentRepository>();
            services.AddTransient<ICaseRepository, CaseRepository>();
            services.AddTransient<ICaseStatusRepository, CaseStatusRepository>();
            services.AddTransient<ICaseTypeRepository, CaseTypeRepository>();
            services.AddTransient<ICityRepository, CityRepository>();
            services.AddTransient<IClerckRepository, ClerckRepository>();
            services.AddTransient<IClientRepository, ClientRepository>();
            services.AddTransient<IClientTypeRepository, ClientTypeRepository>();
            services.AddTransient<ICountryRepository, CountryRepository>();
            services.AddTransient<ICourtRepository, CourtRepository>();
            services.AddTransient<IEmailRepository, EmailRepository>();

            services.AddTransient<ILawyerRepository, LawyerRepository>();
            services.AddTransient<ILawyerCaseRepository, LawyerCaseRepository>();
            services.AddTransient<ILawyerCityRepository, LawyerCityRepository>();
            services.AddTransient<ILawyerCourtRepository, LawyerCourtRepository>();
            services.AddTransient<ILawyerToDoListRepository, LawyerToDoListRepository>();

            services.AddTransient<ILegalFormRepository, LegalFormRepository>();
            services.AddTransient<INewsLetterSubscription, NewsLetterSubscriptionRepository>();
            services.AddTransient<INewsRepository, NewsRepository>();
            services.AddTransient<INotePictureRepository, NotePictureRepository>();
            services.AddTransient<INoteRepository, NoteRepository>();
            services.AddTransient<IOrganizationLawyerRepository, OrganizationLawyerRepository>();
            services.AddTransient<IOrganizationRepository, OrganizationRepository>();
            services.AddTransient<IPhoneRepository, PhoneRepository>();
            services.AddTransient<IPhoneTypeRepository, PhoneTypeRepository>();
            services.AddTransient<IPictureRepository, PictureRepository>();
            services.AddTransient<IProvinceRepository, ProvinceRepository>();
            services.AddTransient<IToDoListRepository, ToDoListRepository>();
            services.AddTransient<ITypeOfCaseRepository, TypeOfCaseRepository>();

            services.AddTransient<ICodeStatusRepository, CodeStatusRepository>();
            services.AddTransient<ISecurityCodeRepository, SecurityCodeRepository>();
            services.AddTransient<IClientDepartmentRepository, ClientDepartmentRepository>();

            services.AddTransient<IIdentityUserTokensRepository, IdentityUserTokensRepository>();

            services.AddTransient<ILawyerClientRepository, LawyerClientRepository>();

            //CorporateDepartment

            services.AddTransient<ICorporateDepartmentRepository, CorporateDepartmentRepository>();
            services.AddTransient<ICorporateDepartmentContactRepository, CorporateDepartmentContactRepository>();

            //case schedule 

            services.AddTransient<ICaseScheduleTypeRepository, CaseScheduleTypeRepository>();
            services.AddTransient<ICaseScheduleRepository, CaseScheduleRepository>();

            //user device 

            services.AddTransient<IUserDeviceRepository, UserDeviceRepository>();
            services.AddTransient<IUserPurchaseHistoryRepository, UserPurchaseHistoryRepository>();
            

            //identity 
            //services.AddTransient<IUserRepository, UserRepository>();
            //services.AddTransient<IApplicationRole, RolesTable>();
            //services.AddTransient<IUserClaim, UsersClaimsTable>();
            //services.AddTransient<IUserLogin, UsersLoginsTable>();
            //services.AddTransient<IUserRoles, UsersRolesTable>();
            //services.AddTransient<IApplicationUser, UsersTable>();
            //…add other Repositories

            return services;
        }
    }

    //public static class Connections
    //{

    //    private static string _connectionString;

    //    public static string GetConnectionString()
    //    {
    //        if (string.IsNullOrEmpty(_connectionString))
    //        {
    //            var builder = new ConfigurationBuilder()
    //           .AddJsonFile("appsettings.json");
    //            Configuration = builder.Build();
    //            var appSettings = Configuration.GetSection("AppSettings");
    //            _connectionString = Configuration.GetSection("Data:MyDb:ConnectionString");
    //        }
    //        return _connectionString;
    //    }

    //    public static IConfigurationRoot Configuration { get; set; }
    //}
}
