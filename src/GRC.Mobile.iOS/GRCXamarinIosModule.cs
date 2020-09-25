using Abp.Modules;
using Abp.Reflection.Extensions;

namespace GRC
{
    [DependsOn(typeof(GRCXamarinSharedModule))]
    public class GRCXamarinIosModule : AbpModule
    {
        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(GRCXamarinIosModule).GetAssembly());
        }
    }
}