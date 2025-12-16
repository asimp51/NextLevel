using Abp.AspNetZeroCore;
using Abp.AutoMapper;
using Abp.Configuration.Startup;
using Abp.Dependency;
using Abp.Modules;
using Abp.MultiTenancy;
using Abp.Reflection.Extensions;
using Abp.Runtime.Caching.Redis;
using Abp.Threading.BackgroundWorkers;
using Abp.Zero.Configuration;
using Castle.MicroKernel.Registration;
using DevExpress.AspNetCore.Reporting.QueryBuilder;
using DevExpress.AspNetCore.Reporting.ReportDesigner;
using DevExpress.AspNetCore.Reporting.WebDocumentViewer;
using DinkToPdf.Contracts;
using GRC.Auditing;
using GRC.Authorization.Users.Password;
using GRC.BackgroundJob;
using GRC.Common;
using GRC.Configuration;
using GRC.EntityFrameworkCore;
using GRC.MultiTenancy;
using GRC.Web.Areas.App;
using GRC.Web.Areas.App.Controllers;
using GRC.Web.Areas.App.Services;
using GRC.Web.Areas.App.Startup;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections;
using System.Globalization;
using System.Reflection;

namespace GRC.Web.Startup
{
    [DependsOn(
        typeof(GRCWebCoreModule),
        typeof(AbpRedisCacheModule)
    )]
    public class GRCWebMvcModule : AbpModule
    {
        private readonly IConfigurationRoot _appConfiguration;

        public GRCWebMvcModule(IWebHostEnvironment env)
        {
            _appConfiguration = env.GetAppConfiguration();
        }

        public override void PreInitialize()
        {
            Configuration.Modules.AbpWebCommon().MultiTenancy.DomainFormat = _appConfiguration["App:WebSiteRootAddress"] ?? "https://localhost:44302/";
            Configuration.Modules.AspNetZero().LicenseCode = _appConfiguration["AbpZeroLicenseCode"];
            Configuration.MultiTenancy.IgnoreFeatureCheckForHostUsers = true;
            Configuration.UnitOfWork.Timeout = TimeSpan.FromMinutes(2);
            Configuration.BackgroundJobs.IsJobExecutionEnabled = true;
          //  CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US");
          //  CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("en-US");
            //Configuration.Caching.UseRedis(options =>
            //{
            //    options.ConnectionString = _appConfiguration["RedisCache:ConnectionString"];
            //    options.DatabaseId = _appConfiguration.GetValue<int>("RedisCache:DatabaseId");
            //});

            //   Configuration.Modules.AbpWebCommon().SendAllExceptionsToClients = true;
            Configuration.Navigation.Providers.Add<AppNavigationProvider>();
         //   IocManager.Register(typeof(WebDocumentViewerController), DependencyLifeStyle.Transient);
            IocManager.Register(typeof(CustomQueryBuilderController), DependencyLifeStyle.Transient);
            IocManager.Register(typeof(CustomReportDesignerController), DependencyLifeStyle.Transient);
          //  IocManager.Register(typeof(CustomWebDocumentViewerReportResolver), DependencyLifeStyle.Transient);
          //  IocManager.Register(typeof(CustomObjectDataSourceConstructorFilterService), DependencyLifeStyle.Transient);
           // IocManager.Register(typeof(CustomReportStorageWebExtension), DependencyLifeStyle.Transient);
          //  IocManager.Register(typeof(ObjectDataSourceWizardCustomTypeProvider), DependencyLifeStyle.Transient);
            IocManager.Register(typeof(CustomWebDocumentViewerController), DependencyLifeStyle.Transient);
            IocManager.Register(typeof(DefaultDashboardController), DependencyLifeStyle.Transient);

            IocManager.Register(typeof(IDashboardsAppService), DependencyLifeStyle.Transient);

            // ELSA AutoMapper
            //Configuration.Modules.AbpAutoMapper().Configurators.Add(config =>
            //{
            //    // AutoMapperProfile
            //    config.CreateMap<IWorkflowBlueprint, WorkflowBlueprintModel>();
            //    config.CreateMap<IWorkflowBlueprint, WorkflowBlueprintSummaryModel>();
            //    config.CreateMap<IActivityBlueprint, ActivityBlueprintModel>().ConvertUsing<ActivityBlueprintConverter>();
            //    config.CreateMap<ICompositeActivityBlueprint, CompositeActivityBlueprintModel>();
            //    config.CreateMap<IConnection, ConnectionModel>().ConvertUsing<ConnectionConverter>();
            //    config.CreateMap<WorkflowInstance, WorkflowInstanceSummaryModel>();
            //    config.CreateMap<WorkflowDefinition, WorkflowDefinitionSummaryModel>();

            //    // CloningProfile
            //    config.CreateMap<WorkflowDefinition, WorkflowDefinition>();
            //    config.CreateMap<WorkflowInstance, WorkflowInstance>();
            //});

        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(GRCWebMvcModule).GetAssembly());
            IocManager.Register(typeof(WebEssentials.AspNetCore.Pwa.PwaController), DependencyLifeStyle.Transient);
         //   IocManager.Register(typeof(IConverter), DependencyLifeStyle.Transient);

            // Register controllers inside ELSA
            // Register(typeof(Elsa.Server.Api.Endpoints.WorkflowDefinitions.List).GetAssembly());
            // Register(typeof(Elsa.Server.Api.Endpoints.WorkflowDefinitions.Save).GetAssembly());

        }

        private void Register(Assembly assembly)
        {
            //Controller
            IocManager.IocContainer.Register(
                Classes.FromAssembly(assembly)
                    .BasedOn<Controller>()
                    .If(type => !type.GetTypeInfo().IsGenericTypeDefinition && !type.IsAbstract)
                    .LifestyleTransient()
            );

            IocManager.IocContainer.Register(
                Classes.FromAssembly(assembly)
                    .BasedOn<ControllerBase>()
                    .If(type => !type.GetTypeInfo().IsGenericTypeDefinition && !type.IsAbstract)
                    .LifestyleTransient()
            );

            //Razor Pages
            IocManager.IocContainer.Register(
                Classes.FromAssembly(assembly)
                    .BasedOn<PageModel>()
                    .If(type => !type.GetTypeInfo().IsGenericTypeDefinition && !type.IsAbstract)
                    .LifestyleTransient()
            );

            //ViewComponents
            IocManager.IocContainer.Register(
                Classes.FromAssembly(assembly)
                    .BasedOn<ViewComponent>()
                    .If(type => !type.GetTypeInfo().IsGenericTypeDefinition)
                    .LifestyleTransient()
            );
        }
        public override void PostInitialize()
        {
            if (!IocManager.Resolve<IMultiTenancyConfig>().IsEnabled)
            {
                return;
            }
            // Override Arabic culture to use Gregorian calendar
            //var arabicCulture = CultureInfo.GetCultureInfo("ar");

            //// Create a custom culture provider
            //var gregorianArabicCulture = (CultureInfo)arabicCulture.Clone();
            //gregorianArabicCulture.DateTimeFormat.Calendar = new GregorianCalendar();

            //// Replace the culture in the CultureInfo cache
            //var cultureInfoField = typeof(CultureInfo).GetField("s_cachedCultures",
            //    System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);

            //if (cultureInfoField != null)
            //{
            //    var cachedCultures = cultureInfoField.GetValue(null) as Hashtable;
            //    cachedCultures["ar"] = gregorianArabicCulture;
            //}

            using (var scope = IocManager.CreateScope())
            {
                if (!scope.Resolve<DatabaseCheckHelper>().Exist(_appConfiguration["ConnectionStrings:Default"]))
                {
                    return;
                }
            }

            var workManager = IocManager.Resolve<IBackgroundWorkerManager>();
            workManager.Add(IocManager.Resolve<SubscriptionExpirationCheckWorker>());
            workManager.Add(IocManager.Resolve<SubscriptionExpireEmailNotifierWorker>());
            workManager.Add(IocManager.Resolve<OverdueTaskStatus>());
            workManager.Add(IocManager.Resolve<QuizMaker>());
            workManager.Add(IocManager.Resolve<AuditDueDate>());
            workManager.Add(IocManager.Resolve<RiskOverDueDate>());
            workManager.Add(IocManager.Resolve<TenentSubscriptionOverDueDate>());
            workManager.Add(IocManager.Resolve<InitialIncident>());
            workManager.Add(IocManager.Resolve<DocumentManagement>());
            workManager.Add(IocManager.Resolve<ObjectiveTargetDate>());

            
            if (Configuration.Auditing.IsEnabled && ExpiredAuditLogDeleterWorker.IsEnabled)
            {
                workManager.Add(IocManager.Resolve<ExpiredAuditLogDeleterWorker>());
            }

            workManager.Add(IocManager.Resolve<PasswordExpirationBackgroundWorker>());

        }
    }
}