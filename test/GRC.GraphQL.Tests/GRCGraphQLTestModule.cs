using Abp.Modules;
using Abp.Reflection.Extensions;
using Castle.Windsor.MsDependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using GRC.Configure;
using GRC.Startup;
using GRC.Test.Base;

namespace GRC.GraphQL.Tests
{
    [DependsOn(
        typeof(GRCGraphQLModule),
        typeof(GRCTestBaseModule))]
    public class GRCGraphQLTestModule : AbpModule
    {
        public override void PreInitialize()
        {
            IServiceCollection services = new ServiceCollection();
            
            services.AddAndConfigureGraphQL();

            WindsorRegistrationHelper.CreateServiceProvider(IocManager.IocContainer, services);
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(GRCGraphQLTestModule).GetAssembly());
        }
    }
}