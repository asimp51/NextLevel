using Abp.Modules;
using Abp.Reflection.Extensions;

namespace GRC
{
    [DependsOn(typeof(GRCXamarinSharedModule))]
    public class GRCXamarinAndroidModule : AbpModule
    {
        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(GRCXamarinAndroidModule).GetAssembly());
        }
    }
}