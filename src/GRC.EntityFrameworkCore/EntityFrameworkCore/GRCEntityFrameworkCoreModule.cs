using Abp;
using Abp.Dapper;
using Abp.Dependency;
using Abp.EntityFrameworkCore.Configuration;
using Abp.IdentityServer4;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Abp.Zero.EntityFrameworkCore;
using GRC.Configuration;
using GRC.EntityHistory;
using GRC.Migrations.Seed;
using System.Collections.Generic;
using System.Reflection;

namespace GRC.EntityFrameworkCore
{
    [DependsOn(
        typeof(AbpZeroCoreEntityFrameworkCoreModule),
        typeof(AbpDapperModule),
        typeof(GRCCoreModule),
        typeof(AbpZeroCoreIdentityServerEntityFrameworkCoreModule)
        )]
    public class GRCEntityFrameworkCoreModule : AbpModule
    {
        /* Used it tests to skip dbcontext registration, in order to use in-memory database of EF Core */
        public bool SkipDbContextRegistration { get; set; }

        public bool SkipDbSeed { get; set; }

        public override void PreInitialize()
        {
            if (!SkipDbContextRegistration)
            {
                Configuration.Modules.AbpEfCore().AddDbContext<GRCDbContext>(options =>
                {
                    if (options.ExistingConnection != null)
                    {
                        GRCDbContextConfigurer.Configure(options.DbContextOptions, options.ExistingConnection);
                    }
                    else
                    {
                        GRCDbContextConfigurer.Configure(options.DbContextOptions, options.ConnectionString);
                    }
                });
            }

            // Set this setting to true for enabling entity history.
            Configuration.EntityHistory.IsEnabled = true;

            // Uncomment below line to write change logs for the entities below:
             Configuration.EntityHistory.Selectors.Add("GRCEntities", EntityHistoryHelper.TrackedTypes);
             Configuration.CustomConfigProviders.Add(new EntityHistoryConfigProvider(Configuration));

            Configuration.UnitOfWork.RegisterFilter("MayHaveOrganizationUnit", false);
			Configuration.UnitOfWork.RegisterFilter("MayHaveLocation", false);
            Configuration.UnitOfWork.RegisterFilter("MayHaveOrganizationUnits", false);


        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(GRCEntityFrameworkCoreModule).GetAssembly());
            DapperExtensions.DapperExtensions.SetMappingAssemblies(new List<Assembly> { typeof(GRCEntityFrameworkCoreModule).GetAssembly() });

        }

        public override void PostInitialize()
        {
            var configurationAccessor = IocManager.Resolve<IAppConfigurationAccessor>();

            using (var scope = IocManager.CreateScope())
            {
                if (!SkipDbSeed && scope.Resolve<DatabaseCheckHelper>().Exist(configurationAccessor.Configuration["ConnectionStrings:Default"]))
                {
                    SeedHelper.SeedHostDb(IocManager);
                   // SeedHelper.SeedTenantDb(IocManager);

                }
            }
        }
    }
}
