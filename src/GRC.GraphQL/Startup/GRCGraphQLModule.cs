using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;

namespace GRC.Startup
{
    [DependsOn(typeof(GRCCoreModule))]
    public class GRCGraphQLModule : AbpModule
    {
        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(GRCGraphQLModule).GetAssembly());
        }

        public override void PreInitialize()
        {
            base.PreInitialize();

            //Adding custom AutoMapper configuration
            Configuration.Modules.AbpAutoMapper().Configurators.Add(CustomDtoMapper.CreateMappings);
        }
    }
}