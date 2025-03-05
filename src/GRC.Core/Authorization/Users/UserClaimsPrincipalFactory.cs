using Abp.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using GRC.Authorization.Roles;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Abp.Authorization.Users;
using Abp.Domain.Repositories;
using Abp.Organizations;
using System.Collections.Generic;
using System.Linq.Dynamic.Core;
using System;
using Abp.Domain.Entities;

namespace GRC.Authorization.Users
{
    public class UserClaimsPrincipalFactory : AbpUserClaimsPrincipalFactory<User, Role>
    {
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<UserOrganizationUnit, long> _userOrganizationUnitRepository;
        public UserClaimsPrincipalFactory(IRepository<OrganizationUnit, long> organizationUnitRepository,
            IRepository<UserOrganizationUnit, long> userOrganizationUnitRepository,
            UserManager userManager,
            RoleManager roleManager,
            IOptions<IdentityOptions> optionsAccessor)
            : base(
                  userManager,
                  roleManager,
                  optionsAccessor)
        {
            _organizationUnitRepository = organizationUnitRepository;
            _userOrganizationUnitRepository = userOrganizationUnitRepository;
        }

        public override async Task<ClaimsPrincipal> CreateAsync(User user)
        {
            var userWithOrgUnits = await GetUserWithOrganizationUnitsAsync(user.Id);
            //   var principal = await base.CreateAsync(userWithOrgUnits);
            var pOU = await GetOrganizationUnitsAsync(user.Id) ?? new List<long>();
            
            var Ou = await GetAllChildAndInnerChildIds(pOU);
            if (userWithOrgUnits.OrganizationUnitId !=null)
            {
                Ou.Add((long)userWithOrgUnits.OrganizationUnitId);
                Ou.AddRange(userWithOrgUnits.OrganizationUnits.Select(c=>c.OrganizationUnitId));

            }
            string organizationUnitsJson = JsonSerializer.Serialize(Ou);
            string parentOrganizationUnitsJson = JsonSerializer.Serialize(pOU);

            var claim = await base.CreateAsync(userWithOrgUnits);


            // Serialize the organization units to JSON and add as a claim
            if (userWithOrgUnits.OrganizationUnitId != null )
            {
                string organizationUnitJson = JsonSerializer.Serialize(userWithOrgUnits.OrganizationUnitId);
                var rootParentId = GetUserRootParentId(user.OrganizationUnitId);
                user.ParentOrganizationUnitId = rootParentId;
                if (user.ParentOrganizationUnitId == null)
                {
                    await UserManager.UpdateAsync(user);
                }
                string UserParentorganizationUnitJson = JsonSerializer.Serialize(rootParentId);

                claim.Identities.First().AddClaim(new Claim("Application_UserParentOrganizationUnit", UserParentorganizationUnitJson));

                claim.Identities.First().AddClaim(new Claim("Application_OrganizationUnit", organizationUnitJson));
            }
                claim.Identities.First().AddClaim(new Claim("Application_OrganizationUnits", organizationUnitsJson));
                claim.Identities.First().AddClaim(new Claim("Application_ParentOrganizationUnits", parentOrganizationUnitsJson));

            
            //	claim.Identities.First().AddClaim(new Claim("Application_LocationId", user.LocationId.HasValue ? user.LocationId.Value.ToString() : ""));

            return claim;
        }


        public async Task<List<long>> GetAllChildAndInnerChildIds(List<long> parentIds)
        {
            var allChildIds = new List<long>();

            // Recursive function to get all child and inner child Ids
            async Task GetChildIds(List<long> parentIds)
            {
                var childIds = await _organizationUnitRepository.GetAll()
                    .Where(c => parentIds.Contains((long)c.ParentId))
                    .Select(c => c.Id)
                    .ToListAsync();

                if (childIds.Any())
                {
                    allChildIds.AddRange(childIds);
                    await GetChildIds(childIds); // Recursively get child Ids of the current child Ids
                }
            }

            await GetChildIds(parentIds);
            return allChildIds;
        }

        private async Task<User> GetUserWithOrganizationUnitsAsync(long userId)
        {
            // return await UserManager.Users.Where(x => x.Id == userId).FirstOrDefaultAsync();

            return await UserManager.Users
         .Include(u => u.OrganizationUnits)
         .Where(x => x.Id == userId)
         .FirstOrDefaultAsync();

            //return await UserManager.Users
            //    .Include(u => u.OrganizationUnits)
            //    .FirstOrDefaultAsync(u => u.Id == userId);
        }

        private async Task<List<long>> GetOrganizationUnitsAsync(long userId)
        {
            return await (from uo in _userOrganizationUnitRepository.GetAll()
                          join ou in _organizationUnitRepository.GetAll() on uo.OrganizationUnitId equals ou.Id
                          where ou.ParentId == null && uo.UserId == userId
                          select ou.Id).ToListAsync();

          
                //return await UserManager.Users
            //    .Include(u => u.OrganizationUnits)
            //    .FirstOrDefaultAsync(u => u.Id == userId);
        }

        public long? GetRootParentId(long? organizationUnitId)
        {
            var organizationUnit = _organizationUnitRepository.FirstOrDefault(c=>c.Id== organizationUnitId);
            if (organizationUnit == null || organizationUnit.ParentId == null)
            {
                return organizationUnit?.Id;
            }

            return GetRootParentId(organizationUnit.ParentId.Value);
        }
        public long? GetUserRootParentId(long? OrganizationUnitId)
        {
          
          return GetRootParentId(OrganizationUnitId);
           
        }

    }
}
