using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Abp.Threading.BackgroundWorkers;
using GRC.BackgroundJob;
using GRC.Authorization;
using Castle.MicroKernel.Registration;
using GRC.FileStorage;
using Abp.Dependency;

namespace GRC
{
    /// <summary>
    /// Application layer module of the application.
    /// </summary>
    [DependsOn(
        typeof(GRCApplicationSharedModule),
        typeof(GRCCoreModule),
        typeof(GRCFileStorageModule)

        )]
    public class GRCApplicationModule : AbpModule
    {
        public override void PreInitialize()
        {
            //Adding authorization providers
            Configuration.Authorization.Providers.Add<AppAuthorizationProvider>();

            //Adding custom AutoMapper configuration
            Configuration.Modules.AbpAutoMapper().Configurators.Add(CustomDtoMapper.CreateMappings);
            Configuration.BackgroundJobs.IsJobExecutionEnabled = true;

            Configuration.ReplaceService(typeof(IBlobMethods), () =>
            {
                IocManager.IocContainer.Register(
                    Component.For(typeof(IBlobMethods))
                        .ImplementedBy(typeof(GRC.FileStorage.BlobMethods))
                        .LifestyleTransient()
                    );
            });

        }
        public override void PostInitialize()
        {
            var workManager = IocManager.Resolve<IBackgroundWorkerManager>();
            workManager.Add(IocManager.Resolve<OverdueTaskStatus>());
           // workManager.Add(IocManager.Resolve<OverdueTaskStatus>());

        }
        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(GRCApplicationModule).GetAssembly());
         //   IocManager.Register(typeof(GRC.FileStorage.BlobMethods), DependencyLifeStyle.Transient);

        }
    }
}