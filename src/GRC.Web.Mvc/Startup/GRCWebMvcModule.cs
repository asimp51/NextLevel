using Abp.AspNetZeroCore;
using Abp.Configuration.Startup;
using Abp.Dependency;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Abp.Threading.BackgroundWorkers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Castle.MicroKernel.Registration;
using GRC.Auditing;
using GRC.Configuration;
using GRC.EntityFrameworkCore;
using GRC.MultiTenancy;
using GRC.Web.Areas.App.Startup;
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GRC.Web.Startup
{
    [DependsOn(
        typeof(GRCWebCoreModule)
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
            //   Configuration.Modules.AspNetZero().LicenseCode = _appConfiguration["AbpZeroLicenseCode"];
         //   Configuration.Modules.AbpWebCommon().SendAllExceptionsToClients = true;
            Configuration.Navigation.Providers.Add<AppNavigationProvider>();
             
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(GRCWebMvcModule).GetAssembly());
            IocManager.Register(typeof(WebEssentials.AspNetCore.Pwa.PwaController), DependencyLifeStyle.Transient);

            //Register(typeof(Elsa.Dashboard.Areas.Elsa.Controllers.HomeController).GetAssembly());

            //Register(typeof(Elsa.Dashboard.Areas.Elsa.Controllers.HomeController).GetAssembly());
            //Register(typeof(Elsa.WorkflowDesigner.ViewComponents.WorkflowDesignerViewComponent).GetAssembly());
        }

        //private void Register(Assembly assembly)
        //{
        //    //Controller
        //    IocManager.IocContainer.Register(
        //        Classes.FromAssembly(assembly)
        //            .BasedOn<Controller>()
        //            .If(type => !type.GetTypeInfo().IsGenericTypeDefinition && !type.IsAbstract)
        //            .LifestyleTransient()
        //    );

        //    //Razor Pages
        //    IocManager.IocContainer.Register(
        //        Classes.FromAssembly(assembly)
        //            .BasedOn<PageModel>()
        //            .If(type => !type.GetTypeInfo().IsGenericTypeDefinition && !type.IsAbstract)
        //            .LifestyleTransient()
        //    );

        //    //ViewComponents
        //    IocManager.IocContainer.Register(
        //        Classes.FromAssembly(assembly)
        //            .BasedOn<ViewComponent>()
        //            .If(type => !type.GetTypeInfo().IsGenericTypeDefinition)
        //            .LifestyleTransient()
        //    );
        //}


        public override void PostInitialize()
        {
            if (!IocManager.Resolve<IMultiTenancyConfig>().IsEnabled)
            {
                return;
            }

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

            if (Configuration.Auditing.IsEnabled && ExpiredAuditLogDeleterWorker.IsEnabled)
            {
                workManager.Add(IocManager.Resolve<ExpiredAuditLogDeleterWorker>());
            }
        }
    }
}