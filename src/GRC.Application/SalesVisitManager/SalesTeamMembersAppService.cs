using GRC.Authorization.Users;
using GRC.SalesVisitManager;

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
    [AbpAuthorize(AppPermissions.Pages_SalesTeamMembers)]
    public class SalesTeamMembersAppService : GRCAppServiceBase, ISalesTeamMembersAppService
    {
        private readonly IRepository<SalesTeamMember> _salesTeamMemberRepository;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IRepository<SalesTeam, int> _lookup_salesTeamRepository;

        public SalesTeamMembersAppService(IRepository<SalesTeamMember> salesTeamMemberRepository, IRepository<User, long> lookup_userRepository, IRepository<SalesTeam, int> lookup_salesTeamRepository)
        {
            _salesTeamMemberRepository = salesTeamMemberRepository;
            _lookup_userRepository = lookup_userRepository;
            _lookup_salesTeamRepository = lookup_salesTeamRepository;

        }

        public async Task<PagedResultDto<GetSalesTeamMemberForViewDto>> GetAll(GetAllSalesTeamMembersInput input)
        {

            var filteredSalesTeamMembers = _salesTeamMemberRepository.GetAll()
                        .Include(e => e.UserFk)
                        .Include(e => e.SalesTeamFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Role.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.RoleFilter), e => e.Role == input.RoleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SalesTeamNameFilter), e => e.SalesTeamFk != null && e.SalesTeamFk.Name == input.SalesTeamNameFilter);

            var pagedAndFilteredSalesTeamMembers = filteredSalesTeamMembers
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var salesTeamMembers = from o in pagedAndFilteredSalesTeamMembers
                                   join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                                   from s1 in j1.DefaultIfEmpty()

                                   join o2 in _lookup_salesTeamRepository.GetAll() on o.SalesTeamId equals o2.Id into j2
                                   from s2 in j2.DefaultIfEmpty()

                                   select new
                                   {

                                       o.Role,
                                       Id = o.Id,
                                       UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                                       SalesTeamName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
                                   };

            var totalCount = await filteredSalesTeamMembers.CountAsync();

            var dbList = await salesTeamMembers.ToListAsync();
            var results = new List<GetSalesTeamMemberForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetSalesTeamMemberForViewDto()
                {
                    SalesTeamMember = new SalesTeamMemberDto
                    {

                        Role = o.Role,
                        Id = o.Id,
                    },
                    UserName = o.UserName,
                    SalesTeamName = o.SalesTeamName
                };

                results.Add(res);
            }

            return new PagedResultDto<GetSalesTeamMemberForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_SalesTeamMembers_Edit)]
        public async Task<GetSalesTeamMemberForEditOutput> GetSalesTeamMemberForEdit(EntityDto input)
        {
            var salesTeamMember = await _salesTeamMemberRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetSalesTeamMemberForEditOutput { SalesTeamMember = ObjectMapper.Map<CreateOrEditSalesTeamMemberDto>(salesTeamMember) };

            if (output.SalesTeamMember.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.SalesTeamMember.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            if (output.SalesTeamMember.SalesTeamId != null)
            {
                var _lookupSalesTeam = await _lookup_salesTeamRepository.FirstOrDefaultAsync((int)output.SalesTeamMember.SalesTeamId);
                output.SalesTeamName = _lookupSalesTeam?.Name?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditSalesTeamMemberDto input)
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

        [AbpAuthorize(AppPermissions.Pages_SalesTeamMembers_Create)]
        protected virtual async Task Create(CreateOrEditSalesTeamMemberDto input)
        {
            var salesTeamMember = ObjectMapper.Map<SalesTeamMember>(input);

            if (AbpSession.TenantId != null)
            {
                salesTeamMember.TenantId = (int?)AbpSession.TenantId;
            }

            await _salesTeamMemberRepository.InsertAsync(salesTeamMember);

        }

        [AbpAuthorize(AppPermissions.Pages_SalesTeamMembers_Edit)]
        protected virtual async Task Update(CreateOrEditSalesTeamMemberDto input)
        {
            var salesTeamMember = await _salesTeamMemberRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, salesTeamMember);

        }

        [AbpAuthorize(AppPermissions.Pages_SalesTeamMembers_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _salesTeamMemberRepository.DeleteAsync(input.Id);
        }
        [AbpAuthorize(AppPermissions.Pages_SalesTeamMembers)]
        public async Task<List<SalesTeamMemberUserLookupTableDto>> GetAllUserForTableDropdown()
        {
            return await _lookup_userRepository.GetAll()
                .Select(user => new SalesTeamMemberUserLookupTableDto
                {
                    Id = user.Id,
                    DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_SalesTeamMembers)]
        public async Task<List<SalesTeamMemberSalesTeamLookupTableDto>> GetAllSalesTeamForTableDropdown()
        {
            return await _lookup_salesTeamRepository.GetAll()
                .Select(salesTeam => new SalesTeamMemberSalesTeamLookupTableDto
                {
                    Id = salesTeam.Id,
                    DisplayName = salesTeam == null || salesTeam.Name == null ? "" : salesTeam.Name.ToString()
                }).ToListAsync();
        }

    }
}