using System;
using System.Transactions;
using Abp.Dependency;
using Abp.Domain.Uow;
using Abp.EntityFrameworkCore.Uow;
using Abp.MultiTenancy;
using Microsoft.EntityFrameworkCore;
using GRC.EntityFrameworkCore;
using GRC.Migrations.Seed.Host;
using GRC.Migrations.Seed.Tenants;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Http;

namespace GRC.Migrations.Seed
{
    public static class SeedHelper
    {
        public static void SeedHostDb(IIocResolver iocResolver)
        {
            WithDbContext<GRCDbContext>(iocResolver, SeedHostDb);

        }
    

        public static void SeedHostDb(GRCDbContext context)
        {
            context.SuppressAutoSetTenantId = true;

            //Host seed
            new InitialHostDbBuilder(context).Create();

            //Default tenant seed (in host database).
            new DefaultTenantBuilder(context).Create();
            new TenantRoleAndUserBuilder(context, 1).Create();
          //  new TenantSetupBuilder(context).Create();

        }

        public static void SeedTenantDb(IIocResolver iocResolver)
        {
            TenantWithDbContext<GRCDbContext>(iocResolver, SeedTenantDb);

        }

        public static void SeedTenantDb(GRCDbContext context)
        {
           new TenantSetupBuilder(context).Create();
        }
        //public static void SeedTenantDb(GRCDbContext context)
        //{
        //    context.SuppressAutoSetTenantId = true;
        //    new TenantSetupBuilder(context).Create();

        //}

        private static void WithDbContext<TDbContext>(IIocResolver iocResolver, Action<TDbContext> contextAction)
            where TDbContext : DbContext
        {
            using (var uowManager = iocResolver.ResolveAsDisposable<IUnitOfWorkManager>())
            {
                using (var uow = uowManager.Object.Begin(TransactionScopeOption.Suppress))
                {
                    var context = uowManager.Object.Current.GetDbContext<TDbContext>(MultiTenancySides.Host);

                    contextAction(context);

                    uow.Complete();
                }
            }
        }

        private static void TenantWithDbContext<TDbContext>(IIocResolver iocResolver1, Action<TDbContext> contextAction)
    where TDbContext : DbContext
        {
            using (var uowManager = iocResolver1.ResolveAsDisposable<IUnitOfWorkManager>())
            {
                using (var uow = uowManager.Object.Begin(TransactionScopeOption.Suppress))
                {
                    var context = uowManager.Object.Current.GetDbContext<TDbContext>(MultiTenancySides.Host);

                    contextAction(context);

                    uow.Complete();
                }
            }
        }

    }
}
