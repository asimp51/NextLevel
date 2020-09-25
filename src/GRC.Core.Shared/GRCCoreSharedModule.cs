using Abp.Modules;
using Abp.Reflection.Extensions;

namespace GRC
{
    public class GRCCoreSharedModule : AbpModule
    {
        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(GRCCoreSharedModule).GetAssembly());
        }
    }
}