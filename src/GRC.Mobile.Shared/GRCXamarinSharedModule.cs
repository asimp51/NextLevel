using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;

namespace GRC
{
    [DependsOn(typeof(GRCClientModule), typeof(AbpAutoMapperModule))]
    public class GRCXamarinSharedModule : AbpModule
    {
        public override void PreInitialize()
        {
            Configuration.Localization.IsEnabled = false;
            Configuration.BackgroundJobs.IsJobExecutionEnabled = false;
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(GRCXamarinSharedModule).GetAssembly());
        }
    }
}