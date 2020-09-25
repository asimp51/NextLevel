using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;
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
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(GRCApplicationModule).GetAssembly());
        }
    }
}