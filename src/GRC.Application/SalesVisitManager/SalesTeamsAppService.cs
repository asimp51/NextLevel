using GRC.Authorization.Users;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.SalesVisitManager.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.SalesVisitManager
{
    [AbpAuthorize(AppPermissions.Pages_SalesTeams)]
    public class SalesTeamsAppService : GRCAppServiceBase, ISalesTeamsAppService
    {
        private readonly IRepository<SalesTeam> _salesTeamRepository;
        private readonly IRepository<SalesTeamMember> _salesTeamMemberRepository;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IRepository<SalesArea> _salesAreaRepository;

        public SalesTeamsAppService(IRepository<SalesTeam> salesTeamRepository, IRepository<SalesTeamMember> salesTeamMemberRepository, IRepository<User, long> lookup_userRepository, IRepository<SalesArea> salesAreaRepository)
        {
            _salesTeamRepository = salesTeamRepository;
            _salesTeamMemberRepository = salesTeamMemberRepository;
            _lookup_userRepository = lookup_userRepository;
            _salesAreaRepository = salesAreaRepository;

        }

        public async Task<PagedResultDto<GetSalesTeamForViewDto>> GetAll(GetAllSalesTeamsInput input)
        {

            var filteredSalesTeams = _salesTeamRepository.GetAll()
                        .Include(e => e.ManagerFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.Name == input.NameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(input.IsActiveFilter.HasValue && input.IsActiveFilter > -1, e => (input.IsActiveFilter == 1 && e.IsActive) || (input.IsActiveFilter == 0 && !e.IsActive))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.ManagerFk != null && e.ManagerFk.Name == input.UserNameFilter);

            var pagedAndFilteredSalesTeams = filteredSalesTeams
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var salesTeams = from o in pagedAndFilteredSalesTeams
                             join o1 in _lookup_userRepository.GetAll() on o.ManagerId equals o1.Id into j1
                             from s1 in j1.DefaultIfEmpty()

                             select new
                             {

                                 o.Name,
                                 o.Description,
                                 o.IsActive,
                                 o.IsTeam,
                                 Id = o.Id,
                                 o.ManagerId,
                                 o.CreationTime,
                                 UserName = s1 == null ? "" : ((s1.Name ?? "") + " " + (s1.Surname ?? "")).Trim()
                             };

            var totalCount = await filteredSalesTeams.CountAsync();

            var dbList = await salesTeams.ToListAsync();

            // Collect all area IDs from Description fields to resolve names in one query
            var allAreaIds = dbList
                .Where(o => !string.IsNullOrWhiteSpace(o.Description))
                .SelectMany(o => o.Description.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => { int.TryParse(s.Trim(), out var id); return id; })
                    .Where(id => id > 0))
                .Distinct()
                .ToList();

            var areaNameMap = allAreaIds.Any()
                ? await _salesAreaRepository.GetAll()
                    .Where(a => allAreaIds.Contains(a.Id))
                    .ToDictionaryAsync(a => a.Id, a => a.Name)
                : new Dictionary<int, string>();

            var results = new List<GetSalesTeamForViewDto>();

            foreach (var o in dbList)
            {
                // Resolve comma-separated area IDs to area names
                var areaNames = "";
                if (!string.IsNullOrWhiteSpace(o.Description))
                {
                    var ids = o.Description.Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => { int.TryParse(s.Trim(), out var id); return id; })
                        .Where(id => id > 0);
                    areaNames = string.Join(", ", ids.Select(id => areaNameMap.ContainsKey(id) ? areaNameMap[id] : ""));
                }

                var res = new GetSalesTeamForViewDto()
                {
                    SalesTeam = new SalesTeamDto
                    {

                        Name = o.Name,
                        Description = o.Description,
                        IsActive = o.IsActive,
                        IsTeam = o.IsTeam,
                        Id = o.Id,
                        CreationTime = o.CreationTime,
                    },
                    UserName = o.UserName,
                    ManagerUserId = o.ManagerId,
                    AreaNames = areaNames
                };

                results.Add(res);
            }

            return new PagedResultDto<GetSalesTeamForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_SalesTeams_Edit)]
        public async Task<GetSalesTeamForEditOutput> GetSalesTeamForEdit(EntityDto input)
        {
            var salesTeam = await _salesTeamRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetSalesTeamForEditOutput { SalesTeam = ObjectMapper.Map<CreateOrEditSalesTeamDto>(salesTeam) };

            if (output.SalesTeam.ManagerId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.SalesTeam.ManagerId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            // Load member IDs
            output.SalesTeam.MemberUserIds = await _salesTeamMemberRepository.GetAll()
                .Where(m => m.SalesTeamId == input.Id)
                .Select(m => m.UserId)
                .ToListAsync();

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditSalesTeamDto input)
        {
            if (input.Id == null)
            {
                await Create(input);
            }
            else
            {
                await Update(input);
            }
        }

        [AbpAuthorize(AppPermissions.Pages_SalesTeams_Create)]
        protected virtual async Task Create(CreateOrEditSalesTeamDto input)
        {
            var salesTeam = ObjectMapper.Map<SalesTeam>(input);

            if (AbpSession.TenantId != null)
            {
                salesTeam.TenantId = (int?)AbpSession.TenantId;
            }

            var teamId = await _salesTeamRepository.InsertAndGetIdAsync(salesTeam);

            // Create team members if Team mode
            if (input.IsTeam && input.MemberUserIds != null)
            {
                foreach (var userId in input.MemberUserIds)
                {
                    await _salesTeamMemberRepository.InsertAsync(new SalesTeamMember
                    {
                        SalesTeamId = teamId,
                        UserId = userId,
                        Role = "Member",
                        TenantId = AbpSession.TenantId.HasValue ? (int?)AbpSession.TenantId.Value : null
                    });
                }
            }
        }

        [AbpAuthorize(AppPermissions.Pages_SalesTeams_Edit)]
        protected virtual async Task Update(CreateOrEditSalesTeamDto input)
        {
            var salesTeam = await _salesTeamRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, salesTeam);

            // Update team members
            if (input.MemberUserIds != null)
            {
                // Delete existing members
                var existingMembers = await _salesTeamMemberRepository.GetAll()
                    .Where(m => m.SalesTeamId == input.Id)
                    .ToListAsync();

                foreach (var member in existingMembers)
                {
                    await _salesTeamMemberRepository.DeleteAsync(member);
                }

                // Re-create members if Team mode
                if (input.IsTeam)
                {
                    foreach (var userId in input.MemberUserIds)
                    {
                        await _salesTeamMemberRepository.InsertAsync(new SalesTeamMember
                        {
                            SalesTeamId = (int)input.Id,
                            UserId = userId,
                            Role = "Member",
                            TenantId = AbpSession.TenantId.HasValue ? (int?)AbpSession.TenantId.Value : null
                        });
                    }
                }
            }
        }

        [AbpAuthorize(AppPermissions.Pages_SalesTeams_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _salesTeamRepository.DeleteAsync(input.Id);
        }
        [AbpAuthorize(AppPermissions.Pages_SalesTeams)]
        public async Task<List<SalesTeamUserLookupTableDto>> GetAllUserForTableDropdown()
        {
            // Only return users registered as Individual sales persons (IsTeam = false)
            var individuals = await _salesTeamRepository.GetAll()
                .Where(t => !t.IsTeam && t.ManagerId.HasValue)
                .Select(t => new { t.ManagerId, t.Description })
                .ToListAsync();

            var managerIdToAreas = individuals
                .Where(t => t.ManagerId.HasValue)
                .ToDictionary(t => t.ManagerId.Value, t => t.Description ?? "");

            // Resolve all area IDs to names in one query
            var allAreaIds = managerIdToAreas.Values
                .SelectMany(d => d.Split(',', System.StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => { int.TryParse(s.Trim(), out var id); return id; })
                    .Where(id => id > 0))
                .Distinct()
                .ToList();

            var areaNameMap = allAreaIds.Any()
                ? await _salesAreaRepository.GetAll()
                    .Where(a => allAreaIds.Contains(a.Id))
                    .ToDictionaryAsync(a => a.Id, a => a.Name)
                : new Dictionary<int, string>();

            var managerIds = managerIdToAreas.Keys.ToList();

            var users = await _lookup_userRepository.GetAll()
                .Where(user => managerIds.Contains(user.Id))
                .Select(user => new { user.Id, user.Name, user.Surname })
                .ToListAsync();

            return users.Select(user =>
            {
                var areaNames = "";
                if (managerIdToAreas.TryGetValue(user.Id, out var desc) && !string.IsNullOrWhiteSpace(desc))
                {
                    var ids = desc.Split(',', System.StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => { int.TryParse(s.Trim(), out var id); return id; })
                        .Where(id => id > 0);
                    areaNames = string.Join(", ", ids.Select(id => areaNameMap.ContainsKey(id) ? areaNameMap[id] : "").Where(n => n != ""));
                }

                return new SalesTeamUserLookupTableDto
                {
                    Id = user.Id,
                    DisplayName = ((user.Name ?? "") + " " + (user.Surname ?? "")).Trim(),
                    AreaNames = areaNames
                };
            }).ToList();
        }

    }
}