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
        private readonly IRepository<User, long> _lookup_userRepository;

        public SalesTeamsAppService(IRepository<SalesTeam> salesTeamRepository, IRepository<User, long> lookup_userRepository)
        {
            _salesTeamRepository = salesTeamRepository;
            _lookup_userRepository = lookup_userRepository;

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
                                 Id = o.Id,
                                 UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
                             };

            var totalCount = await filteredSalesTeams.CountAsync();

            var dbList = await salesTeams.ToListAsync();
            var results = new List<GetSalesTeamForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetSalesTeamForViewDto()
                {
                    SalesTeam = new SalesTeamDto
                    {

                        Name = o.Name,
                        Description = o.Description,
                        IsActive = o.IsActive,
                        Id = o.Id,
                    },
                    UserName = o.UserName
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

            await _salesTeamRepository.InsertAsync(salesTeam);

        }

        [AbpAuthorize(AppPermissions.Pages_SalesTeams_Edit)]
        protected virtual async Task Update(CreateOrEditSalesTeamDto input)
        {
            var salesTeam = await _salesTeamRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, salesTeam);

        }

        [AbpAuthorize(AppPermissions.Pages_SalesTeams_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _salesTeamRepository.DeleteAsync(input.Id);
        }
        [AbpAuthorize(AppPermissions.Pages_SalesTeams)]
        public async Task<List<SalesTeamUserLookupTableDto>> GetAllUserForTableDropdown()
        {
            return await _lookup_userRepository.GetAll()
                .Select(user => new SalesTeamUserLookupTableDto
                {
                    Id = user.Id,
                    DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
                }).ToListAsync();
        }

    }
}