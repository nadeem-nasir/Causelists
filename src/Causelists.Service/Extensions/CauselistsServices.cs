using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using Causelists.Service.Interfaces;
using Causelists.Service.Services;
using Causelists.Repository;

namespace Causelists.Service.Extensions
{
    public static class CauselistsServices
    {
        public static IServiceCollection AddCauselistsServices(this IServiceCollection services)
        {
            services.AddCauselistsRepository();

            services.AddTransient<IAddressService, AddressService>();

            services.AddTransient<ICaseHearingHistoryService, CaseHearingHistoryService>();

            services.AddTransient<ICasePaymentService, CasePaymentService>();
            services.AddTransient<ICaseService, CaseService>();

            services.AddTransient<ICaseStatusService, CaseStatusService>();

            services.AddTransient<ICaseTypeService, CaseTypeService>();

            services.AddTransient<ICityService, CityService>();

            services.AddTransient<IClerckService, ClerckService>();


            services.AddTransient<IClientService, ClientService>();

            services.AddTransient<IClientTypeService, ClientTypeService>();
            services.AddTransient<ICountryService, CountryService>();

            services.AddTransient<ICourtService, CourtService>();


            services.AddTransient<IEmailService, EmailService>();
            services.AddTransient<ILawyerCaseService, LawyerCaseService>();


            services.AddTransient<ILawyerCityService, LawyerCityService>();

            services.AddTransient<ILawyerCourtService, LawyerCourtService>();

            

            services.AddTransient<ILawyerCaseService, LawyerCaseService>();
            services.AddTransient<ILawyerService, LawyerService>();



            services.AddTransient<ILawyerToDoListService, LawyerToDoListService>();


            services.AddTransient<ILegalFormService, LegalFormService>();

            services.AddTransient<INewsLetterSubscriptionService, NewsLetterSubscriptionService>();

            services.AddTransient<INewsService, NewsService>();

            services.AddTransient<INotePictureService, NotePictureService>();


            services.AddTransient<INoteService, NoteService>();

            services.AddTransient<IOrganizationLawyerService, OrganizationLawyerService>();

            services.AddTransient<IOrganizationService, OrganizationService>();


            services.AddTransient<IPhoneService, PhoneService>();

            services.AddTransient<IPhoneTypeService, PhoneTypeService>();

            
            services.AddTransient<IPictureService, PictureService>();

            services.AddTransient<IProvinceService, ProvinceService>();

            services.AddTransient<ISecurityCodeService, SecurityCodeService>();

            
            services.AddTransient<IToDoListService, ToDoListService>();

            services.AddTransient<ITypeOfCaseService, TypeOfCaseService>();

            services.AddTransient<IIdentityUserTokensService, IdentityUserTokensService>();
            //…add other services

            //Corporate

            services.AddTransient<ICorporateDepartmentService, CorporateDepartmentService>();

            services.AddTransient<ICorporateDepartmentContactService, CorporateDepartmentContactService>();

            //case schedule 


            services.AddTransient<ICaseScheduleTypeService, CaseScheduleTypeService>();

            services.AddTransient<ICaseScheduleService, CaseScheduleService>();

            //UserDevice
            services.AddTransient<IUserDeviceService, UserDeviceService>();


            services.AddTransient<IUserPurchaseHistoryService, UserPurchaseHistoryService>();



            return services;
        }
    }
}
