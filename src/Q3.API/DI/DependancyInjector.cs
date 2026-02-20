using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Refit;
using WC.Business.BusinessServices;
using WC.Business.CommandHandlers.Handlers;
using WC.Business.IBusinessServices;
using WC.Business.Mapper;
using WC.Business.Validators;
using WC.Data.Command.EFContext;
using WC.Data.Command.IRepository;
using WC.Data.Command.IRepository.ERP;
using WC.Data.Command.Repository;
using WC.Data.Command.Repository.ERP;
using WC.Data.Query.Dto.Admin;
using WC.Data.Query.EFContext;
using WC.Data.Query.IRepository;
using WC.Data.Query.Repository;
using WC.Integration.Command.Email;
using WC.Integration.ERP.ERPInterfaces;
using WC.Integration.IServices;
using WC.Integration.Query.Process;
using WC.Integration.RefitExtensions;
using WC.Integration.Sharepoint.Handlers;
using WC.Scheduler.ERP.BusinessServices;
using WC.Scheduler.ERP.Handlers;
using WC.Scheduler.ERP.IBusinessServices;
using WC.Scheduler.Orchestrator;
using WC.Scheduler.Orchestrator.TimeSheet;
using WC.Security.TokenProvider.ITokenServices;
using WC.Shared.CommonHelper;
using WC.Shared.Config;
using WC.Shared.DTO.Admin;
using WC.Shared.DTO.Erp;
using WC.Shared.DTO.Files;
using WC.Shared.DTO.Job;
using WC.Shared.DTO.Team;
using WC.Shared.Validators;

namespace WC.API.DI
{
    public static class DependancyInjector
    {
        public static void RegisterServices(IServiceCollection services, ConfigurationOptions config)
        {
            RegisterMediatr(services);

            RegisterBusinessServices(services);

            RegisterJobServices(services);

            RegisterRepositories(services);

            RegisterModelValidators(services);

            RegisterMappers(services);

            RegisterSharePointApiClients(services, config);

            RegisterErpRefitClients(services, config);

            RegisterGraphApiClients(services, config);
        }

      
        private static void RegisterMediatr(IServiceCollection services)
        {
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssemblies(
                    typeof(SaveDescriptionCommandHandler).Assembly,
                    typeof(SyncJobCommandHandler).Assembly
                );
            });
        }

        internal static void UseAppSettingsToFetchSensitiveInformation(IServiceCollection services, ConfigurationOptions config)
        {
            services.AddDbContext<WcEdmsCommandContext>(option =>
            {
                option.UseSqlServer(MethodHelper.Unzip(config.ConnectionStrings.DatabaseConnection), 
                sqlOp => sqlOp.CommandTimeout(config.ConnectionStrings.CommandTimeout))
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
                
            });

            services.AddDbContext<WcEdmsQueriesContext>(option =>
            {
                option.UseSqlServer(MethodHelper.Unzip(config.ConnectionStrings.DatabaseConnection))
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            });

            services.AddDataProtection();

            config.TenantDetails.TenantId = MethodHelper.Unzip(config.TenantDetails.TenantId);

            config.TenantDetails.AppOnlyFlow.AppClientId = MethodHelper.Unzip(config.TenantDetails.AppOnlyFlow.AppClientId);
            config.TenantDetails.AppOnlyFlow.X509CertificatePassword = MethodHelper.Unzip(config.TenantDetails.AppOnlyFlow.X509CertificatePassword);
            config.TenantDetails.AppOnlyFlow.Scope = MethodHelper.Unzip(config.TenantDetails.AppOnlyFlow.Scope);
            config.TenantDetails.AppOnlyFlow.GraphScope = MethodHelper.Unzip(config.TenantDetails.AppOnlyFlow.GraphScope);
            config.TenantDetails.AppOnlyFlow.FrontEndUrl = MethodHelper.Unzip(config.TenantDetails.AppOnlyFlow.FrontEndUrl);


            config.TenantDetails.ObeFlow.AppClientId = MethodHelper.Unzip(config.TenantDetails.ObeFlow.AppClientId);
            config.TenantDetails.ObeFlow.X509CertificatePassword = MethodHelper.Unzip(config.TenantDetails.ObeFlow.X509CertificatePassword);
            config.TenantDetails.ObeFlow.Scope = MethodHelper.Unzip(config.TenantDetails.ObeFlow.Scope);

            config.Security.ApiKey = MethodHelper.Unzip(config.Security.ApiKey);
        }
        private static void RegisterBusinessServices(IServiceCollection services)
        {
            services.AddScoped<ISessionService, SessionService>();

            //registrations for command
            services.AddScoped<Business.CommandHandlers.IBusinessServices.ISharePointService, Business.CommandHandlers.BusinessServices.SharePointService>();

            //registrations for queries
            services.AddScoped<Business.Query.IBusinessServices.ISharePointService, Business.Query.BusinessServices.SharePointService>();
            services.AddScoped<IErpEmployeeService, ErpEmployeeService>();
            services.AddScoped<IErpJobService, ErpJobService>();
            services.AddScoped<IEmailNotificationService, Integration.Services.EmailNotificationService>();
            services.AddScoped<IErpJobRoleAccessService, ErpJobRoleAccessService>();


            services.AddHttpContextAccessor();
            services.AddScoped<ITokenProvider, SharePointOnlineTokenProvider>();
            services.AddScoped<IErpJobEmployeeTimesheetService, ErpJobEmployeeTimesheetService>();
        }

        private static void RegisterJobServices(IServiceCollection services)
        {
            services.AddScoped<SharePointJobService>(); 
            services.AddScoped<Integration.Services.EmailNotificationService>();
            services.AddScoped<IJobTimeSheetSchedular, JobTimesheetScheduler>();
        }

        private static void RegisterRepositories(IServiceCollection services)
        {
            services.AddScoped<ISystemQueryRepository, SystemQueryRepository>();
            services.AddScoped<IAdminQueryRepository, AdminQueryRepository>();
            services.AddScoped<IUserQueryRepository, UserQueryRepository>();
            services.AddScoped<IJobQueryRepository, JobQueryRepository>();
            services.AddScoped<IJobCommandRepository, JobCommandRepository>();
            services.AddScoped<IAdminCommandRepository, AdminCommandRepository>();
            services.AddScoped<IFileQueryRepository, FileQueryRepository>();
            services.AddScoped<IFileCommandRepository, FileCommandRepository>();
            services.AddScoped<IDashboardQueryRepository, DashboardQueryRepository>();
            services.AddScoped<ITeamCommandRepository, TeamCommandRepository>();
            services.AddScoped<IAuditLogRepository, AuditLogRepository>();

            services.AddScoped<ITeamsQueryRepository, TeamsQueryRepository>();
            services.AddScoped<IJobSyncRepository, JobSyncRespository>();
            services.AddScoped<IEmployeeSyncRepository, EmployeeSyncRepository>();
            services.AddScoped<IErpQueryRepository, ErpQueryRepository>();
            services.AddScoped<ITimeSheetSyncRepository, TimeSheetSyncRepository>();
            services.AddScoped<IJobRoleAccessSyncRespository, JobRoleAccessSyncRespository>();
            services.AddScoped<IAutoArchiveStatusRepository, AutoArchiveStatusRepository>();
            services.AddScoped<IJobSyncFailureNotificationRepository, JobSyncFailureNotificationRepository>();
        
        }

        private static void RegisterModelValidators(IServiceCollection services)
        {
            services.AddScoped<IValidator<SaveJobSectionDescriptionDto>, SaveJobSectionDescriptionDtoValidator>();
            services.AddScoped<IValidator<CommentDto>, CommentDtoValidator>();
            services.AddScoped<IValidator<ViewDocumentDetailsRequestDto>, ViewDocumentDetailsRequestDtoValidator>();
            services.AddScoped<IValidator<SearchUserRequestDto>, SearchUserRequestDtoValidator>();
            services.AddScoped<IValidator<SignOffRequestDto>, SignOffRequestDtoValidator>();
            services.AddScoped<IValidator<ChangeTeamMemberStatusRequestDto>, ChangeTeamMemberStatusRequestDtoValidator>();
            services.AddScoped<IValidator<UploadFilesRequestDto>, UploadFilesRequestDtoValidator>();
            services.AddScoped<IValidator<SaveUserWithRoleRequestDto>, SaveUserWithRoleRequestDtoValidator>();
            services.AddScoped<IValidator<AddTeamMemberRequestDto>, AddTeamMemberRequestDtoValidator>();
            services.AddScoped<IValidator<EditTeamMemberRequestDto>, EditTeamMemberRequestDtoValidator>();
            services.AddScoped<IValidator<GetSignOffDetailsRequestDto>, GetSignOffDetailsRequestDtoValidator>();
            services.AddScoped<IValidator<JobStatusRequestDto>, JobStatusRequestDtoValidator>();
        }

        private static void RegisterMappers(IServiceCollection services)
        {
            services.AddAutoMapper(typeof(MappingProfile).Assembly);
        }

        private static void RegisterSharePointApiClients(IServiceCollection services, ConfigurationOptions config)
        {
            RegisterRefitForSharePointObeFlow<Integration.Command.Sharepoint.ISharePointApi >(services, config.TenantDetails.SiteUrl);
            RegisterRefitForSharePointObeFlow<Integration.Query.Sharepoint.ISharePointApi>(services, config.TenantDetails.SiteUrl);

            RegisterRefitForSharePointAppFlow<Integration.Command.Sharepoint.ISharePointJobApi>(services, config.TenantDetails.SiteUrl, config.TenantDetails.AppOnlyFlow.Scope);

            RegisterRefitForSharePointAppFlow<Integration.Query.Sharepoint.ISharePointJobApi>(services, config.TenantDetails.SiteUrl, config.TenantDetails.AppOnlyFlow.Scope);
            services.AddScoped<IAdminSharepointSync, SharePointJobService>();

        }

        private static void RegisterErpRefitClients(IServiceCollection services, ConfigurationOptions config)
        {
            var refitSettings = new RefitSettings
            {
                ContentSerializer = new NewtonsoftJsonContentSerializer(new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore,
                    DateFormatHandling = DateFormatHandling.IsoDateFormat,
                    ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver()
                })
            };

            services.AddRefitClient<IErpEmployeSyncApi>(refitSettings).ConfigureHttpClient(c => c.BaseAddress = new Uri(config.ERP.UatClientUrl));
            RegisterRefitWithStaticHeaders<IErpJobSyncApi>(services, config.ERP.UatClientUrl, // base URL
            new Dictionary<string, string>
            {
                { "API-KEY", config.ERP.ApiKey } // static API key
            },
            refitSettings
            );

            RegisterRefitWithStaticHeaders<IErpJobEmployeeTimeSheetApi>(services, config.ERP.UatClientUrl, // base URL
            new Dictionary<string, string>
            {
                { "API-KEY", config.ERP.ApiKey } // static API key
            },
            refitSettings
            );
            RegisterRefitWithStaticHeaders<IErpRoleSyncApi>(services, config.ERP.UatClientUrl, // base URL
            new Dictionary<string, string>
            {
                  { "API-KEY", config.ERP.ApiKey } // static API key
            },
            refitSettings
            );
            RegisterRefitWithStaticHeaders<IErpEmployeSyncApi>(services, config.ERP.UatClientUrl, // base URL
            new Dictionary<string, string>
            {
                  { "API-KEY", config.ERP.ApiKey } // static API key
            },
            refitSettings
            );

        }

        private static void RegisterGraphApiClients(IServiceCollection services, ConfigurationOptions config)
        {
            RegisterRefitForSharePointAppFlow<IGraphApi>(services, config.TenantDetails.AppOnlyFlow.GraphUrl,config.TenantDetails.AppOnlyFlow.GraphScope);
        }

        private static void RegisterRefitWithStaticHeaders<T>(IServiceCollection services,
            string url,
            Dictionary<string, string> staticHeaders,
            RefitSettings? refitSettings = default) where T : class
        {
            if (!string.IsNullOrEmpty(url))
            {

                services.AddRefitClient<T>(refitSettings).ConfigureHttpClient(c =>
                c.BaseAddress = new Uri(url)).AddStaticHeaders(staticHeaders);
            }
        }
        private static void RegisterRefitWithDynamicBearerHeader<TClient, THandler>(
               IServiceCollection services,
               string url,
               RefitSettings? refitSettings = default)
               where TClient : class
               where THandler : DelegatingHandler
        {
            if (!string.IsNullOrEmpty(url))
            {
                services.AddTransient<THandler>();

                services.AddRefitClient<TClient>(refitSettings)
                    .ConfigureHttpClient(c => c.BaseAddress = new Uri(url))
                    .AddHttpMessageHandler<THandler>();
            }
        }

        private static void RegisterRefitForSharePointAppFlow<TClient>(
               IServiceCollection services,
               string url,
               string scope,
               RefitSettings? refitSettings = default)
               where TClient : class
        {
            refitSettings ??= new RefitSettings
            {
                ContentSerializer = new NewtonsoftJsonContentSerializer(
                new JsonSerializerSettings
                {
                    ContractResolver = new DefaultContractResolver(), // keep PascalCase
                    Formatting = Formatting.None
                })
            };

            if (!string.IsNullOrEmpty(url))
            {
                services.AddRefitClient<TClient>(refitSettings)
                    .ConfigureHttpClient(c => {
                        c.BaseAddress = new Uri(url);
                        c.DefaultRequestHeaders.Add("Accept", "application/json;odata=verbose");
                    }).AddHttpMessageHandler(sp=>new SharePointAuthHandler(sp.GetRequiredService<ITokenProvider>(), null,false, scope));
            }
        }

        private static void RegisterRefitForSharePointObeFlow<TClient>(
               IServiceCollection services,
               string url,
               RefitSettings? refitSettings = default)
               where TClient : class
        {
            if (!string.IsNullOrEmpty(url))
            {
                services.AddRefitClient<TClient>(refitSettings)
                    .ConfigureHttpClient(c => c.BaseAddress = new Uri(url))
                    .AddHttpMessageHandler(sp =>
                    {
                        var tokenProvider = sp.GetRequiredService<ITokenProvider>();
                        var httpContextAccessor = sp.GetRequiredService<IHttpContextAccessor>();
                        var config = sp.GetRequiredService<ConfigurationOptions>();

                        // Build a delegate that reads the cookie from the current HttpContext at runtime
                        Func<Task<(string, string)>> userAccessTokenProvider = () =>
                        {
                            // read the cookie on-demand from IHttpContextAccessor.HttpContext
                            var ctx = httpContextAccessor.HttpContext;
                            var token = ctx == null ? string.Empty : ApiUtils.ApiHelper.GetAccessToken(ctx, config.ToggleSettings.CookieEnabled) ?? string.Empty;
                            var email = ApiUtils.ApiHelper.GetEmailFromClaims(token);
                            
                            return Task.FromResult((token, email));
                        };

                        // Pass the delegate into the shared handler
                        return new SharePointAuthHandler(tokenProvider, userAccessTokenProvider, true);
                    });
            }
        }
    }
}
