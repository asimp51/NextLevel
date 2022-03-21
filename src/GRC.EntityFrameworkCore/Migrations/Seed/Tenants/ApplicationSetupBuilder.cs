using GRC.Authorization.Roles;
using GRC.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GRC.Migrations.Seed.Tenants
{
    public class ApplicationSetupBuilder
    {
        private readonly GRCDbContext _context;
        private readonly int _tenantId;

        public ApplicationSetupBuilder(GRCDbContext context, int tenantId)
        {
            _context = context;
            _tenantId = tenantId;
        }

        public void Create()
        {
            CreateApplicationSetup();
        }
        private void CreateApplicationSetup()
        {
            //Admin role

            //var adminRole = _context.Roles.IgnoreQueryFilters().FirstOrDefault(r => r.TenantId == _tenantId && r.Name == StaticRoleNames.Tenants.Admin);
            //if (adminRole == null)
            //{
            //    adminRole = _context.Roles.Add(new Role(_tenantId, StaticRoleNames.Tenants.Admin, StaticRoleNames.Tenants.Admin) { IsStatic = true }).Entity;
            //    _context.SaveChanges();
            //}

            ////User role

            //var userRole = _context.Roles.IgnoreQueryFilters().FirstOrDefault(r => r.TenantId == _tenantId && r.Name == StaticRoleNames.Tenants.User);
            //if (userRole == null)
            //{
            //    _context.Roles.Add(new Role(_tenantId, StaticRoleNames.Tenants.User, StaticRoleNames.Tenants.User) { IsStatic = true, IsDefault = true });
            //    _context.SaveChanges();
            //}

            ////admin user

            //var adminUser = _context.Users.IgnoreQueryFilters().FirstOrDefault(u => u.TenantId == _tenantId && u.UserName == AbpUserBase.AdminUserName);
            //if (adminUser == null)
            //{
            //    adminUser = User.CreateTenantAdminUser(_tenantId, "admin@defaulttenant.com");
            //    adminUser.Password = new PasswordHasher<User>(new OptionsWrapper<PasswordHasherOptions>(new PasswordHasherOptions())).HashPassword(adminUser, "123qwe");
            //    adminUser.IsEmailConfirmed = true;
            //    adminUser.ShouldChangePasswordOnNextLogin = false;
            //    adminUser.IsActive = true;

            //    _context.Users.Add(adminUser);
            //    _context.SaveChanges();

            //    //Assign Admin role to admin user
            //    _context.UserRoles.Add(new UserRole(_tenantId, adminUser.Id, adminRole.Id));
            //    _context.SaveChanges();

            //    //User account of admin user
            //    if (_tenantId == 1)
            //    {
            //        _context.UserAccounts.Add(new UserAccount
            //        {
            //            TenantId = _tenantId,
            //            UserId = adminUser.Id,
            //            UserName = AbpUserBase.AdminUserName,
            //            EmailAddress = adminUser.EmailAddress
            //        });
            //        _context.SaveChanges();
            //    }

            //    //Notification subscription
            //    _context.NotificationSubscriptions.Add(new NotificationSubscriptionInfo(SequentialGuidGenerator.Instance.Create(), _tenantId, adminUser.Id, AppNotificationNames.NewUserRegistered));
            //    _context.SaveChanges();
            //}
        }

    }
}
