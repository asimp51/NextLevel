using System;
using System.Linq;
using System.Threading.Tasks;
using Abp.Dependency;
using Abp.Domain.Uow;
using Abp.MultiTenancy;
using Abp.Zero.Configuration;
using GRC.Authorization.Roles;
using GRC.MultiTenancy;
using Microsoft.EntityFrameworkCore;


namespace GRC.Authorization.Roles
{
    public class StaticRoleCreator : ITransientDependency
    {
        private readonly RoleManager _roleManager;
        private readonly TenantManager _tenantManager;
        private readonly IUnitOfWorkManager _unitOfWorkManager;

        public StaticRoleCreator(
            RoleManager roleManager,
            TenantManager tenantManager,
            IUnitOfWorkManager unitOfWorkManager)
        {
            _roleManager = roleManager;
            _tenantManager = tenantManager;
            _unitOfWorkManager = unitOfWorkManager;
        }

        public async Task CreateRolesForExistingTenantsAsync()
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                var tenants = await _tenantManager.Tenants.ToListAsync();
                foreach (var tenant in tenants)
                {
                    using (_unitOfWorkManager.Current.SetTenantId(tenant.Id))
                    {
                        await CreateRoleIfNotExistsAsync(StaticRoleNames.Tenants.QHSEReviewer, tenant.Id);
                    }
                }
                await uow.CompleteAsync();
            }
        }

        private async Task CreateRoleIfNotExistsAsync(string roleName, int tenantId)
        {
            var role = await _roleManager.FindByNameAsync(roleName);
            if (role == null)
            {
                role = new Role(tenantId, roleName, roleName) { IsStatic = true };
                var result = await _roleManager.CreateAsync(role);
                if (!result.Succeeded)
                {
                    throw new Exception("Failed to create role: " + string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }
    }
}