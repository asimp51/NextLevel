using Abp.Modules;
using Abp.Reflection.Extensions;

namespace GRC
{
    public class GRCFileStorageModule : AbpModule
    {
        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(GRCFileStorageModule).GetAssembly());
        }
    }
}