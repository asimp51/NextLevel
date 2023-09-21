using System.Linq;
using Abp;
using Abp.Authorization;
using Abp.Authorization.Roles;
using Abp.Authorization.Users;
using Abp.MultiTenancy;
using Abp.Notifications;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using GRC.Authorization;
using GRC.Authorization.Roles;
using GRC.Authorization.Users;
using GRC.EntityFrameworkCore;
using GRC.Notifications;
using Castle.MicroKernel.Registration;
using GRC.RiskManagement;

namespace GRC.Migrations.Seed.Tenants
{
    public class TenantRoleAndUserBuilder
    {
        private readonly GRCDbContext _context;
        private readonly int _tenantId;

        public TenantRoleAndUserBuilder(GRCDbContext context, int tenantId)
        {
            _context = context;
            _tenantId = tenantId;
        }

        public void Create()
        {
            CreateRolesAndUsers();
        }

        public void CreateSetup()
        {
            CreateRolesAndUsers();
        }

        private void CreateRiskAppetite()
        {
            var riskType = new RiskType
            {
                Title = "Strategic Risk",
                Description = "Risks related to achieving long-term objectives and the alignment of business strategies with goals.",
                IsStatic = true,
                TenantId = _tenantId,
                LowAppetiteTitle = "Low",
                LowAppetiteDescription = "Strongly prefers stability, avoiding significant strategic risks, and maintaining a conservative approach to business strategies to ensure long-term objectives are met with minimal deviation",
                LowAppetiteExample = "A well-established financial institution remains focused on conservative investment strategies, avoiding high-risk ventures.",
                LowMediumAppetiteTitle = "Low-Medium",
                LowMediumAppetiteDescription = "Prefers stability but is open to cautiously exploring new strategic opportunities, ensuring that risk mitigation strategies align with the organization's long-term goals.",
                LowMediumAppetiteExample = "An automotive manufacturer cautiously explores diversification into electric vehicle production while maintaining a strong risk mitigation strategy.",
                ModerateAppetiteTitle = "Medium",
                ModerateAppetiteDescription = "Adopts a balanced approach, carefully assessing strategic risks before pursuing new opportunities, with a commitment to risk management that aligns with the organization's long-term objectives.",
                ModerateAppetiteExample = "A technology company expands into new markets through acquisitions, conducting a thorough strategic risk analysis to ensure alignment with long-term goals.",
                ModerateHighAppetiteTitle = "Medium-High",
                ModerateHighAppetiteDescription = "Demonstrates a strong desire to pursue strategic growth opportunities while maintaining comprehensive risk assessment and mitigation strategies that align with the organization's long-term objectives.",
                ModerateHighAppetiteExample = "A global retail giant aggressively expands into e-commerce and international markets, with a robust strategic risk management framework to ensure alignment with long-term goals.",
                HighAppetiteTitle = "High",
                HighAppetiteDescription = "Willingly accepts substantial strategic risks to aggressively pursue transformative opportunities that align with long-term objectives, prioritizing potential high returns while managing associated risks.",
                HighAppetiteExample = "A pharmaceutical company takes high strategic risks by investing heavily in research and development for groundbreaking therapies that align with its long-term mission and goals."
            };

            riskType.RiskAppetites.Add(
                new RiskAppetite
                {
                    TenantId= _tenantId,
                    AppetiteId = 1,
                    Qualitative = "Qualitative: Willing to accept only minimal strategic risk, prioritizing stability over innovation.\r\n",
                    Quantitative= "Quantitative: Accepts no more than a 0% variation in annual revenue due to strategic initiatives.\r\n",
                    RiskTypeId= riskType.Id
                });
            riskType.RiskAppetites.Add(
                 new RiskAppetite
                 {
                     TenantId = _tenantId,
                     AppetiteId = 2,
                     Qualitative = "Qualitative: Prepared to withstand moderate strategic uncertainties with a focus on stable growth.\r\n",
                     Quantitative = "Quantitative: Accepts a 0% variation in annual revenue due to strategic initiatives.\r\n",
                     RiskTypeId = riskType.Id
                 });
            riskType.RiskAppetites.Add(
                new RiskAppetite
                {
                    TenantId = _tenantId,
                    AppetiteId = 3,
                    Qualitative = "Qualitative: Open to moderate strategic risks while actively managing potential challenges.\r\n",
                    Quantitative = "Quantitative: Accepts a 0% variation in annual revenue due to strategic initiatives.\r\n",
                    RiskTypeId = riskType.Id
                });
            riskType.RiskAppetites.Add(
                new RiskAppetite
                {
                    TenantId = _tenantId,
                    AppetiteId = 4,
                    Qualitative = "Qualitative: Strongly motivated to pursue strategic innovation while maintaining comprehensive risk management.\r\n",
                    Quantitative = "Quantitative: Accepts a 0% variation in annual revenue due to strategic initiatives.\r\n",
                    RiskTypeId = riskType.Id
                });
            riskType.RiskAppetites.Add(
                new RiskAppetite
                {
                    TenantId = _tenantId,
                    AppetiteId = 5,
                    Qualitative = "Qualitative: Willingly accepts substantial strategic risks to aggressively innovate and disrupt.\r\n",
                    Quantitative = "Quantitative: Accepts a 0% variation in annual revenue due to strategic initiatives.\r\n",
                    RiskTypeId = riskType.Id
                });


        }


        private void CreateRolesAndUsers()
        {
            //Admin role

            var adminRole = _context.Roles.IgnoreQueryFilters().FirstOrDefault(r => r.TenantId == _tenantId && r.Name == StaticRoleNames.Tenants.Admin);
            if (adminRole == null)
            {
                adminRole = _context.Roles.Add(new Role(_tenantId, StaticRoleNames.Tenants.Admin, StaticRoleNames.Tenants.Admin) { IsStatic = true }).Entity;
                _context.SaveChanges();
            }

            //User role

            var userRole = _context.Roles.IgnoreQueryFilters().FirstOrDefault(r => r.TenantId == _tenantId && r.Name == StaticRoleNames.Tenants.User);
            if (userRole == null)
            {
                _context.Roles.Add(new Role(_tenantId, StaticRoleNames.Tenants.User, StaticRoleNames.Tenants.User) { IsStatic = true, IsDefault = true });
                _context.SaveChanges();
            }

            //admin user

            var adminUser = _context.Users.IgnoreQueryFilters().FirstOrDefault(u => u.TenantId == _tenantId && u.UserName == AbpUserBase.AdminUserName);
            if (adminUser == null)
            {
                adminUser = User.CreateTenantAdminUser(_tenantId, "admin@defaulttenant.com");
                adminUser.Password = new PasswordHasher<User>(new OptionsWrapper<PasswordHasherOptions>(new PasswordHasherOptions())).HashPassword(adminUser, "123qwe");
                adminUser.IsEmailConfirmed = true;
                adminUser.ShouldChangePasswordOnNextLogin = false;
                adminUser.IsActive = true;

                _context.Users.Add(adminUser);
                _context.SaveChanges();

                //Assign Admin role to admin user
                _context.UserRoles.Add(new UserRole(_tenantId, adminUser.Id, adminRole.Id));
                _context.SaveChanges();

                //User account of admin user
                if (_tenantId == 1)
                {
                    _context.UserAccounts.Add(new UserAccount
                    {
                        TenantId = _tenantId,
                        UserId = adminUser.Id,
                        UserName = AbpUserBase.AdminUserName,
                        EmailAddress = adminUser.EmailAddress
                    });
                    _context.SaveChanges();
                }

                //Notification subscription
                _context.NotificationSubscriptions.Add(new NotificationSubscriptionInfo(SequentialGuidGenerator.Instance.Create(), _tenantId, adminUser.Id, AppNotificationNames.NewUserRegistered));
                _context.SaveChanges();
            }
        }
    }
}
