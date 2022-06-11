using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Abp.Threading.BackgroundWorkers;
using GRC.BackgroundJob;
using GRC.Authorization;

namespace GRC
{
    /// <summary>
    /// Application layer module of the application.
    /// </summary>
    [DependsOn(
        typeof(GRCApplicationSharedModule),
        typeof(GRCCoreModule)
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

        }
        public override void PostInitialize()
        {
            var workManager = IocManager.Resolve<IBackgroundWorkerManager>();
            workManager.Add(IocManager.Resolve<OverdueTaskStatus>());
        }
        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(GRCApplicationModule).GetAssembly());
        }
    }
}