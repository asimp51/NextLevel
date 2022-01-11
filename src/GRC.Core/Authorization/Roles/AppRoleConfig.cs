using Abp.MultiTenancy;
using Abp.Zero.Configuration;

namespace GRC.Authorization.Roles
{
    public static class AppRoleConfig
    {
        public static void Configure(IRoleManagementConfig roleManagementConfig)
        {
            //Static host roles

            roleManagementConfig.StaticRoles.Add(
                new StaticRoleDefinition(
                    StaticRoleNames.Host.Admin,
                    MultiTenancySides.Host,
                    grantAllPermissionsByDefault: true)
                );

            //Static tenant roles

            roleManagementConfig.StaticRoles.Add(
                new StaticRoleDefinition(
                    StaticRoleNames.Tenants.Admin,
                    MultiTenancySides.Tenant,
                    grantAllPermissionsByDefault: true)
                );

            roleManagementConfig.StaticRoles.Add(
                new StaticRoleDefinition(
                    StaticRoleNames.Tenants.User,
                    MultiTenancySides.Tenant)
                );

            roleManagementConfig.StaticRoles.Add(
               new StaticRoleDefinition(
                   StaticRoleNames.Tenants.Auditor,
                   MultiTenancySides.Tenant)
               );

            roleManagementConfig.StaticRoles.Add(
              new StaticRoleDefinition(
                  StaticRoleNames.Tenants.Inspector,
                  MultiTenancySides.Tenant)
              );

            roleManagementConfig.StaticRoles.Add(
              new StaticRoleDefinition(
                  StaticRoleNames.Tenants.Investigator,
                  MultiTenancySides.Tenant)
              );

            roleManagementConfig.StaticRoles.Add(
              new StaticRoleDefinition(
                  StaticRoleNames.Tenants.ManagementRepresentative,
                  MultiTenancySides.Tenant)
              );

            roleManagementConfig.StaticRoles.Add(
              new StaticRoleDefinition(
                  StaticRoleNames.Tenants.DocumentController,
                  MultiTenancySides.Tenant)
              );
            roleManagementConfig.StaticRoles.Add(
              new StaticRoleDefinition(
                  StaticRoleNames.Tenants.Trainer,
                  MultiTenancySides.Tenant)
              );
            roleManagementConfig.StaticRoles.Add(
            new StaticRoleDefinition(
                StaticRoleNames.Tenants.IncidentCrisisTeam,
                MultiTenancySides.Tenant)
            );
            roleManagementConfig.StaticRoles.Add(
            new StaticRoleDefinition(
                StaticRoleNames.Tenants.HSEGroup,
                MultiTenancySides.Tenant)
            );
         
        }
    }
}
