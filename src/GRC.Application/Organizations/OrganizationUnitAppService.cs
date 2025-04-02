using System.Linq;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Authorization.Users;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Abp.Organizations;
using GRC.Authorization;
using GRC.Organizations.Dto;
using System.Linq.Dynamic.Core;
using Abp.Extensions;
using Microsoft.EntityFrameworkCore;
using GRC.Authorization.Roles;
using GRC.Authorization.Users;
using System.Collections.Generic;
using GRC.WorkManagement;
using Abp.Linq;
using GRC.EntityFrameworkCore;
using GRC.RiskManagement;
using Abp.Dapper;
using Abp.IdentityServer4;
using Abp.Modules;
using Abp.Zero.EntityFrameworkCore;
using GRC.Migrations.Seed;
using Microsoft.AspNetCore.Http;
using Abp.Dependency;
using GRC.StoreProcedure;
using GRC.MRM.Dtos;
using Microsoft.Data.SqlClient;
using Abp.BackgroundJobs;
using GRC.Authorization.Users.Dto;
using GRC.Authorization.Users.Importing;
using Abp.Runtime.Session;
using GRC.RiskManagement.RiskTypeSeedingJob;
using GRC.Storage;
using System;

namespace GRC.Organizations
{
    [AbpAuthorize(AppPermissions.Pages_Administration_OrganizationUnits)]
    public class OrganizationUnitAppService : GRCAppServiceBase, IOrganizationUnitAppService
    {
        private readonly OrganizationUnitManager _organizationUnitManager;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<OrganizationUnitExtended, long> _organizationUnitExtendedRepository;
        private readonly IRepository<BinaryObject, Guid> _binaryObjectRepository;
        private readonly IRepository<UserOrganizationUnit, long> _userOrganizationUnitRepository;
        private readonly IRepository<OrganizationUnitRole, long> _organizationUnitRoleRepository;
        private readonly RoleManager _roleManager;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<Project> _projectRepository;
        protected readonly IBackgroundJobManager BackgroundJobManager;
        private readonly IBinaryObjectManager _binaryObjectManager;

        private readonly IStoreProcedureRepository _storeProcedureRepository;

        public OrganizationUnitAppService(
            OrganizationUnitManager organizationUnitManager,
            IRepository<OrganizationUnit, long> organizationUnitRepository,
            IRepository<OrganizationUnitExtended, long> organizationUnitExtendedRepository,
            IRepository<UserOrganizationUnit, long> userOrganizationUnitRepository,
            RoleManager roleManager,
            IRepository<OrganizationUnitRole, long> organizationUnitRoleRepository,
            IRepository<User, long> userRepository,
            IRepository<Project> projectRepository,
            IStoreProcedureRepository storeProcedureRepository,
            IBackgroundJobManager backgroundJobManager,
            IRepository<BinaryObject, Guid> binaryObjectRepository,
            IBinaryObjectManager binaryObjectManager)
        {
            _organizationUnitManager = organizationUnitManager;
            _organizationUnitRepository = organizationUnitRepository;
                _organizationUnitExtendedRepository = organizationUnitExtendedRepository;
            _userOrganizationUnitRepository = userOrganizationUnitRepository;
            _roleManager = roleManager;
            _organizationUnitRoleRepository = organizationUnitRoleRepository;
            _userRepository = userRepository;
            _projectRepository = projectRepository;
            _storeProcedureRepository = storeProcedureRepository;
            _binaryObjectRepository = binaryObjectRepository;
            BackgroundJobManager = backgroundJobManager;
            _binaryObjectManager = binaryObjectManager;
        }
        public IAsyncQueryableExecuter AsyncQueryableExecuter
        {
            get;
            set;
        }

        public async Task<List<OrganizationUnitDto>> GetOrganizationUnit()
        {
          

            var organizationUnits = await (from ou in _organizationUnitRepository.GetAll().OfType<OrganizationUnitExtended>()
                                           join bo in _binaryObjectRepository.GetAll() on ou.LogoId equals bo.Id into oubo
                                           from bo in oubo.DefaultIfEmpty() // Left join to include organization units without binary objects  
                                         where ou.ParentId==null
                                           select new OrganizationUnitDto
                                           {
                                               Id = ou.Id,
                                               DisplayName = ou.DisplayName,
                                               ParentId = ou.ParentId,
                                               LogoId = ou.LogoId,
                                               LogoFileType = ou.LogoFileType,
                                               Image = bo.Bytes == null ? null : Convert.ToBase64String(bo.Bytes),
                                               Bytes = bo.Bytes,
                                               Code = ou.Code
                                           }).ToListAsync();
            return organizationUnits;


        }


        public async Task<ListResultDto<OrganizationUnitDto>> GetOrganizationUnits()
        {
            //var organizationUnits =  await _organizationUnitRepository.GetAll()
            //                .OfType<OrganizationUnitExtended>().ToListAsync();

            var organizationUnits = await (from ou in _organizationUnitRepository.GetAll().OfType<OrganizationUnitExtended>()
                                           join bo in _binaryObjectRepository.GetAll() on ou.LogoId equals bo.Id into oubo
                                           from bo in oubo.DefaultIfEmpty() // Left join to include organization units without binary objects  
                                           select new OrganizationUnitDto
                                           {
                                               Id = ou.Id,
                                               DisplayName = ou.DisplayName,
                                               ParentId = ou.ParentId,
                                               LogoId=ou.LogoId,
                                               LogoFileType=ou.LogoFileType,
                                               Image = bo.Bytes==null ? null : Convert.ToBase64String(bo.Bytes),
                                               Bytes= bo.Bytes,
                                               Code =ou.Code
                                           }).ToListAsync();
            var data = (from ouUser in _userOrganizationUnitRepository.GetAll()
                                               join ou in _organizationUnitRepository.GetAll() on ouUser.OrganizationUnitId equals ou.Id
                                             //  join user in UserManager.Users on ouUser.UserId equals user.Id
                                               where ou.ParentId == null
                                               select ou.Id).ToList();

            //var OrganizationUnitUserCount= organizationUnits.Where(c => data.Contains((long)c.ParentId)).ToList()
            //  .GroupBy(x => x.ParentId)
            //  .Select(groupedUsers => new
            //  {
            //      organizationUnitId = groupedUsers.Key,
            //      count = groupedUsers.Count()
            //  }).ToDictionary(x => x.organizationUnitId, y => y.count);


            //this section need to fixed
            //Dictionary<long?, int> organizationUnitMemberCounts = new Dictionary<long?, int>();
            //Dictionary<long, int> organizationUnitRoleCounts = new Dictionary<long, int>();
            //if (organizationUnits.Count() != 0)
            //{
            //    organizationUnitMemberCounts = await _userRepository.GetAll()
            //        .GroupBy(x => x.OrganizationUnitId)
            //        .Select(groupedUsers => new
            //        {
            //            organizationUnitId = groupedUsers.Key,
            //            count = groupedUsers.Count()
            //        }).ToDictionaryAsync(x => x.organizationUnitId, y => y.count);

            //    organizationUnitRoleCounts = await _organizationUnitRoleRepository.GetAll()
            //       .GroupBy(x => x.OrganizationUnitId)
            //       .Select(groupedRoles => new
            //       {
            //           organizationUnitId = groupedRoles.Key,
            //           count = groupedRoles.Count()
            //       }).ToDictionaryAsync(x => x.organizationUnitId, y => y.count);
            //}

            var organizationUnitMemberCounts = await _userOrganizationUnitRepository.GetAll()
              .GroupBy(x => x.OrganizationUnitId)
              .Select(groupedUsers => new
              {
                  organizationUnitId = groupedUsers.Key,
                  count = groupedUsers.Count()
              }).ToDictionaryAsync(x => x.organizationUnitId, y => y.count);

            var organizationUnitRoleCounts = await _organizationUnitRoleRepository.GetAll()
                .GroupBy(x => x.OrganizationUnitId)
                .Select(groupedRoles => new
                {
                    organizationUnitId = groupedRoles.Key,
                    count = groupedRoles.Count()
                }).ToDictionaryAsync(x => x.organizationUnitId, y => y.count);

            return new ListResultDto<OrganizationUnitDto>(
                organizationUnits.Select(ou =>
                {
                    var organizationUnitDto = ObjectMapper.Map<OrganizationUnitDto>(ou);
                    organizationUnitDto.MemberCount = organizationUnitMemberCounts.ContainsKey(ou.Id) ? organizationUnitMemberCounts[ou.Id] : 0;
                    organizationUnitDto.RoleCount = organizationUnitRoleCounts.ContainsKey(ou.Id) ? organizationUnitRoleCounts[ou.Id] : 0;
                    //     organizationUnitDto.UserCount = OrganizationUnitUserCount.ContainsKey(ou.Id) ? OrganizationUnitUserCount[ou.Id] : 0;
                    return organizationUnitDto;
                }).ToList());
        }

        public async Task<PagedResultDto<OrganizationUnitUserListDto>> GetOrganizationUnitUsers(GetOrganizationUnitUsersInput input)
        {
            if (input.Id == 0)
            {
                var query = from ouUser in _userOrganizationUnitRepository.GetAll()
                            join ou in _organizationUnitRepository.GetAll() on ouUser.OrganizationUnitId equals ou.Id
                            join user in UserManager.Users on ouUser.UserId equals user.Id
                            where ouUser.OrganizationUnitId == input.ParentId
                            select new
                            {
                                ouUser,
                                user
                            };

                var totalCount = await query.CountAsync();
                var items = await query.OrderBy(input.Sorting).PageBy(input).ToListAsync();

                return new PagedResultDto<OrganizationUnitUserListDto>(
                    totalCount,
                    items.Select(item =>
                    {
                        var organizationUnitUserDto = ObjectMapper.Map<OrganizationUnitUserListDto>(item.user);
                        organizationUnitUserDto.AddedTime = item.ouUser.CreationTime;
                        return organizationUnitUserDto;
                    }).ToList());
            }
            else
            {
                var query = from ouUser in _userOrganizationUnitRepository.GetAll()
                            join ou in _organizationUnitRepository.GetAll() on ouUser.OrganizationUnitId equals ou.Id
                            join user in UserManager.Users on ouUser.UserId equals user.Id
                            where ouUser.OrganizationUnitId == input.Id
                            select new
                            {
                                ouUser,
                                user
                            };

                var totalCount = await query.CountAsync();
                var items = await query.OrderBy(input.Sorting).PageBy(input).ToListAsync();

                return new PagedResultDto<OrganizationUnitUserListDto>(
                    totalCount,
                    items.Select(item =>
                    {
                        var organizationUnitUserDto = ObjectMapper.Map<OrganizationUnitUserListDto>(item.user);
                        organizationUnitUserDto.AddedTime = item.ouUser.CreationTime;
                        return organizationUnitUserDto;
                    }).ToList());
            }
        }

        public async Task<PagedResultDto<OrganizationUnitRoleListDto>> GetOrganizationUnitRoles(GetOrganizationUnitRolesInput input)
        {
            var query = from ouRole in _organizationUnitRoleRepository.GetAll()
                        join ou in _organizationUnitRepository.GetAll() on ouRole.OrganizationUnitId equals ou.Id
                        join role in _roleManager.Roles on ouRole.RoleId equals role.Id
                        where ouRole.OrganizationUnitId == input.Id
                        select new
                        {
                            ouRole,
                            role
                        };

            var totalCount = await query.CountAsync();
            var items = await query.OrderBy(input.Sorting).PageBy(input).ToListAsync();

            return new PagedResultDto<OrganizationUnitRoleListDto>(
                totalCount,
                items.Select(item =>
                {
                    var organizationUnitRoleDto = ObjectMapper.Map<OrganizationUnitRoleListDto>(item.role);
                    organizationUnitRoleDto.AddedTime = item.ouRole.CreationTime;
                    return organizationUnitRoleDto;
                }).ToList());
        }

        [AbpAuthorize(AppPermissions.Pages_Administration_OrganizationUnits_ManageOrganizationTree)]
        public async Task<OrganizationUnitDto> CreateOrganizationUnit(CreateOrganizationUnitInput input)
        {
            var organizationUnit = new OrganizationUnit(AbpSession.TenantId, input.DisplayName, input.ParentId);
            await _organizationUnitManager.CreateAsync(organizationUnit);
            await CurrentUnitOfWork.SaveChangesAsync();

            if (input.ParentId != null)
            {
                var project = new Project();
                project.Name = input.DisplayName;
                project.Description = "This is Departmental Space for" + input.DisplayName + " _ " + organizationUnit.Id;
                project.OrganizationUnitId = organizationUnit.Id;
                project.Icon = "fas fa-door-closed";
                if (AbpSession.TenantId != null)
                {
                    project.TenantId = (int?)AbpSession.TenantId;
                }

                project.Code = await GetNextChildCodeAsync(project.ParentId);
                project.AccessType = 2;
                project.Type = 1;
                var Pid = await _projectRepository.InsertAndGetIdAsync(project);

                var project1 = new Project();
                project1.Name = "Draft Documents";
                project1.Icon = "fas fa-folder text-warning";
                project1.ParentId = Pid;
                if (AbpSession.TenantId != null)
                {
                    project1.TenantId = (int?)AbpSession.TenantId;
                }

                project1.Code = await GetNextChildCodeAsync(project1.ParentId);
                project1.AccessType = 2;
                project1.Type = 3;
                await _projectRepository.InsertAsync(project1);
                await CurrentUnitOfWork.SaveChangesAsync();

                var project2 = new Project();
                project2.Name = "Approved Documents";
                project2.Icon = "fas fa-folder text-warning";
                project2.ParentId = Pid;

                if (AbpSession.TenantId != null)
                {
                    project2.TenantId = (int?)AbpSession.TenantId;
                }

                project2.Code = await GetNextChildCodeAsync(project2.ParentId);
                project2.AccessType = 2;
                project2.Type = 3;
                await _projectRepository.InsertAsync(project2);
            }
            else
            {
                //SeedHelper

                await BackgroundJobManager.EnqueueAsync<RiskTypeSeedingJob, RiskTypeSeedingJobArgs>(new RiskTypeSeedingJobArgs
                {
                    TenantId = (int?)AbpSession.TenantId,
                    OrganizationUnitId = organizationUnit.Id,
                    User = AbpSession.ToUserIdentifier(),
                    UserId= AbpSession.UserId
                });
                //    var parameters = new SqlParameter[] {
                //    new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0),
                //    new  SqlParameter("@OrganizationId", organizationUnit.Id)
                //};
                //    var dat
                //    a = ObjectMapper.Map<List<Employee>>(await _storeProcedureRepository.GetStoreProcedureService("SeedRiskTypeData", parameters));

            }

            return ObjectMapper.Map<OrganizationUnitDto>(organizationUnit);
        }

        [AbpAuthorize(AppPermissions.Pages_Administration_OrganizationUnits_ManageOrganizationTree)]
        public async Task<OrganizationUnitDto> UpdateOrganizationUnit(UpdateOrganizationUnitInput input)
        {
            var organizationUnit = await _organizationUnitRepository.GetAsync(input.Id);
           
                var project = await _projectRepository.FirstOrDefaultAsync(c => c.OrganizationUnitId == input.Id);
                organizationUnit.DisplayName = input.DisplayName;
               await _organizationUnitManager.UpdateAsync(organizationUnit);
            if (project != null)
            {
                project.Name = input.DisplayName;
                await _projectRepository.UpdateAsync(project);
            }
            return await CreateOrganizationUnitDto(organizationUnit);
        }

        [AbpAuthorize(AppPermissions.Pages_Administration_OrganizationUnits_ManageOrganizationTree)]
        public async Task<OrganizationUnitDto> MoveOrganizationUnit(MoveOrganizationUnitInput input)
        {
            await _organizationUnitManager.MoveAsync(input.Id, input.NewParentId);

            return await CreateOrganizationUnitDto(
                await _organizationUnitRepository.GetAsync(input.Id)
                );
        }
        public virtual async Task<string> GetNextChildCodeAsync(int? parentId)
        {
            Project project = await GetLastChildOrNullAsync(parentId);
            if (project == null)
            {
                string parentCode = (!parentId.HasValue) ? null : (await GetCodeAsync(parentId.Value));
                return Project.AppendCode(parentCode, Project.CreateCode(1));
            }

            return Project.CalculateNextCode(project.Code);
        }
        public virtual async Task<Project> GetLastChildOrNullAsync(int? parentId)
        {
            IOrderedQueryable<Project> queryable = from ou in _projectRepository.GetAll()
                                                   where ou.ParentId == parentId
                                                   orderby ou.Code descending
                                                   select ou;
            return await AsyncQueryableExecuter.FirstOrDefaultAsync(queryable);
        }

        public virtual async Task<string> GetCodeAsync(int id)
        {
            return (await _projectRepository.GetAsync(id)).Code;
        }
        [AbpAuthorize(AppPermissions.Pages_Administration_OrganizationUnits_ManageOrganizationTree)]
        public async Task DeleteOrganizationUnit(EntityDto<long> input)
        {
            await _userOrganizationUnitRepository.DeleteAsync(x => x.OrganizationUnitId == input.Id);
            await _organizationUnitRoleRepository.DeleteAsync(x => x.OrganizationUnitId == input.Id);
            await _organizationUnitManager.DeleteAsync(input.Id);
        }


        [AbpAuthorize(AppPermissions.Pages_Administration_OrganizationUnits_ManageMembers)]
        public async Task RemoveUserFromOrganizationUnit(UserToOrganizationUnitInput input)
        {
            await UserManager.RemoveFromOrganizationUnitAsync(input.UserId, input.OrganizationUnitId);
        }

        [AbpAuthorize(AppPermissions.Pages_Administration_OrganizationUnits_ManageRoles)]
        public async Task RemoveRoleFromOrganizationUnit(RoleToOrganizationUnitInput input)
        {
            await _roleManager.RemoveFromOrganizationUnitAsync(input.RoleId, input.OrganizationUnitId);
        }

        [AbpAuthorize(AppPermissions.Pages_Administration_OrganizationUnits_ManageMembers)]
        public async Task AddUsersToOrganizationUnit(UsersToOrganizationUnitInput input)
        {
            foreach (var userId in input.UserIds)
            {
                await UserManager.AddToOrganizationUnitAsync(userId, input.OrganizationUnitId);
            }
        }

        [AbpAuthorize(AppPermissions.Pages_Administration_OrganizationUnits_ManageRoles)]
        public async Task AddRolesToOrganizationUnit(RolesToOrganizationUnitInput input)
        {
            foreach (var roleId in input.RoleIds)
            {
                await _roleManager.AddToOrganizationUnitAsync(roleId, input.OrganizationUnitId, AbpSession.TenantId);
            }
        }

        [AbpAuthorize(AppPermissions.Pages_Administration_OrganizationUnits_ManageMembers)]
        public async Task<PagedResultDto<NameValueDto>> FindUsers(FindOrganizationUnitUsersInput input)
        {
            var userIdsInOrganizationUnit = _userOrganizationUnitRepository.GetAll()
                .Where(uou => uou.OrganizationUnitId == input.OrganizationUnitId)
                .Select(uou => uou.UserId);

            var query = UserManager.Users
                .Where(u => !userIdsInOrganizationUnit.Contains(u.Id))
                .WhereIf(
                    !input.Filter.IsNullOrWhiteSpace(),
                    u =>
                        u.Name.Contains(input.Filter) ||
                        u.Surname.Contains(input.Filter) ||
                        u.UserName.Contains(input.Filter) ||
                        u.EmailAddress.Contains(input.Filter)
                );

            var userCount = await query.CountAsync();
            var users = await query
                .OrderBy(u => u.Name)
                .ThenBy(u => u.Surname)
                .PageBy(input)
                .ToListAsync();

            return new PagedResultDto<NameValueDto>(
                userCount,
                users.Select(u =>
                    new NameValueDto(
                        u.FullName + " (" + u.EmailAddress + ")",
                        u.Id.ToString()
                    )
                ).ToList()
            );
        }

        [AbpAuthorize(AppPermissions.Pages_Administration_OrganizationUnits_ManageRoles)]
        public async Task<PagedResultDto<NameValueDto>> FindRoles(FindOrganizationUnitRolesInput input)
        {
            var roleIdsInOrganizationUnit = _organizationUnitRoleRepository.GetAll()
                .Where(uou => uou.OrganizationUnitId == input.OrganizationUnitId)
                .Select(uou => uou.RoleId);

            var query = _roleManager.Roles
                .Where(u => !roleIdsInOrganizationUnit.Contains(u.Id))
                .WhereIf(
                    !input.Filter.IsNullOrWhiteSpace(),
                    u =>
                        u.DisplayName.Contains(input.Filter) ||
                        u.Name.Contains(input.Filter)
                );

            var roleCount = await query.CountAsync();
            var users = await query
                .OrderBy(u => u.DisplayName)
                .PageBy(input)
                .ToListAsync();

            return new PagedResultDto<NameValueDto>(
                roleCount,
                users.Select(u =>
                    new NameValueDto(
                        u.DisplayName,
                        u.Id.ToString()
                    )
                ).ToList()
            );
        }

        private async Task<OrganizationUnitDto> CreateOrganizationUnitDto(OrganizationUnit organizationUnit)
        {
            var dto = ObjectMapper.Map<OrganizationUnitDto>(organizationUnit);
            dto.MemberCount = await _userOrganizationUnitRepository.CountAsync(uou => uou.OrganizationUnitId == organizationUnit.Id);
            return dto;
        }



    }
}