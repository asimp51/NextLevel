using Abp.Modules;
using Abp.Reflection.Extensions;

namespace GRC
{
    public class GRCClientModule : AbpModule
    {
        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(GRCClientModule).GetAssembly());
        }
    }
}
