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
    [AbpAuthorize(AppPermissions.Pages_SalesTargets)]
    public class SalesTargetsAppService : GRCAppServiceBase, ISalesTargetsAppService
    {
        private readonly IRepository<SalesTarget> _salesTargetRepository;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IRepository<SalesTeam, int> _lookup_salesTeamRepository;

        public SalesTargetsAppService(IRepository<SalesTarget> salesTargetRepository, IRepository<User, long> lookup_userRepository, IRepository<SalesTeam, int> lookup_salesTeamRepository)
        {
            _salesTargetRepository = salesTargetRepository;
            _lookup_userRepository = lookup_userRepository;
            _lookup_salesTeamRepository = lookup_salesTeamRepository;

        }

        public async Task<PagedResultDto<GetSalesTargetForViewDto>> GetAll(GetAllSalesTargetsInput input)
        {

            var filteredSalesTargets = _salesTargetRepository.GetAll()
                        .Include(e => e.UserFk)
                        .Include(e => e.SalesTeamFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Notes.Contains(input.Filter))
                        .WhereIf(input.MinToFilter != null, e => e.To >= input.MinToFilter)
                        .WhereIf(input.MaxToFilter != null, e => e.To <= input.MaxToFilter)
                        .WhereIf(input.MinFromFilter != null, e => e.From >= input.MinFromFilter)
                        .WhereIf(input.MaxFromFilter != null, e => e.From <= input.MaxFromFilter)
                        .WhereIf(input.MinPeriodFilter != null, e => e.Period >= input.MinPeriodFilter)
                        .WhereIf(input.MaxPeriodFilter != null, e => e.Period <= input.MaxPeriodFilter)
                        .WhereIf(input.MinTargetTypeFilter != null, e => e.TargetType >= input.MinTargetTypeFilter)
                        .WhereIf(input.MaxTargetTypeFilter != null, e => e.TargetType <= input.MaxTargetTypeFilter)
                        .WhereIf(input.MinVisitTargetFilter != null, e => e.VisitTarget >= input.MinVisitTargetFilter)
                        .WhereIf(input.MaxVisitTargetFilter != null, e => e.VisitTarget <= input.MaxVisitTargetFilter)
                        .WhereIf(input.MinLeadTargetFilter != null, e => e.LeadTarget >= input.MinLeadTargetFilter)
                        .WhereIf(input.MaxLeadTargetFilter != null, e => e.LeadTarget <= input.MaxLeadTargetFilter)
                        .WhereIf(input.MinRevenueTargetFilter != null, e => e.RevenueTarget >= input.MinRevenueTargetFilter)
                        .WhereIf(input.MaxRevenueTargetFilter != null, e => e.RevenueTarget <= input.MaxRevenueTargetFilter)
                        .WhereIf(input.MinVisitAchievedFilter != null, e => e.VisitAchieved >= input.MinVisitAchievedFilter)
                        .WhereIf(input.MaxVisitAchievedFilter != null, e => e.VisitAchieved <= input.MaxVisitAchievedFilter)
                        .WhereIf(input.MinLeadAchievedFilter != null, e => e.LeadAchieved >= input.MinLeadAchievedFilter)
                        .WhereIf(input.MaxLeadAchievedFilter != null, e => e.LeadAchieved <= input.MaxLeadAchievedFilter)
                        .WhereIf(input.MinRevenueAchievedFilter != null, e => e.RevenueAchieved >= input.MinRevenueAchievedFilter)
                        .WhereIf(input.MaxRevenueAchievedFilter != null, e => e.RevenueAchieved <= input.MaxRevenueAchievedFilter)
                        .WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
                        .WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NotesFilter), e => e.Notes == input.NotesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SalesTeamNameFilter), e => e.SalesTeamFk != null && e.SalesTeamFk.Name == input.SalesTeamNameFilter);

            var pagedAndFilteredSalesTargets = filteredSalesTargets
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var salesTargets = from o in pagedAndFilteredSalesTargets
                               join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                               from s1 in j1.DefaultIfEmpty()

                               join o2 in _lookup_salesTeamRepository.GetAll() on o.SalesTeamId equals o2.Id into j2
                               from s2 in j2.DefaultIfEmpty()

                               select new
                               {

                                   o.To,
                                   o.From,
                                   o.Period,
                                   o.TargetType,
                                   o.VisitTarget,
                                   o.LeadTarget,
                                   o.RevenueTarget,
                                   o.VisitAchieved,
                                   o.LeadAchieved,
                                   o.RevenueAchieved,
                                   o.Status,
                                   o.Notes,
                                   Id = o.Id,
                                   UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                                   SalesTeamName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
                               };

            var totalCount = await filteredSalesTargets.CountAsync();

            var dbList = await salesTargets.ToListAsync();
            var results = new List<GetSalesTargetForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetSalesTargetForViewDto()
                {
                    SalesTarget = new SalesTargetDto
                    {

                        To = o.To,
                        From = o.From,
                        Period = o.Period,
                        TargetType = o.TargetType,
                        VisitTarget = o.VisitTarget,
                        LeadTarget = o.LeadTarget,
                        RevenueTarget = o.RevenueTarget,
                        VisitAchieved = o.VisitAchieved,
                        LeadAchieved = o.LeadAchieved,
                        RevenueAchieved = o.RevenueAchieved,
                        Status = o.Status,
                        Notes = o.Notes,
                        Id = o.Id,
                    },
                    UserName = o.UserName,
                    SalesTeamName = o.SalesTeamName
                };

                results.Add(res);
            }

            return new PagedResultDto<GetSalesTargetForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_SalesTargets_Edit)]
        public async Task<GetSalesTargetForEditOutput> GetSalesTargetForEdit(EntityDto input)
        {
            var salesTarget = await _salesTargetRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetSalesTargetForEditOutput { SalesTarget = ObjectMapper.Map<CreateOrEditSalesTargetDto>(salesTarget) };

            if (output.SalesTarget.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.SalesTarget.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            if (output.SalesTarget.SalesTeamId != null)
            {
                var _lookupSalesTeam = await _lookup_salesTeamRepository.FirstOrDefaultAsync((int)output.SalesTarget.SalesTeamId);
                output.SalesTeamName = _lookupSalesTeam?.Name?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditSalesTargetDto input)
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

        [AbpAuthorize(AppPermissions.Pages_SalesTargets_Create)]
        protected virtual async Task Create(CreateOrEditSalesTargetDto input)
        {
            var salesTarget = ObjectMapper.Map<SalesTarget>(input);

            if (AbpSession.TenantId != null)
            {
                salesTarget.TenantId = (int?)AbpSession.TenantId;
            }

            await _salesTargetRepository.InsertAsync(salesTarget);

        }

        [AbpAuthorize(AppPermissions.Pages_SalesTargets_Edit)]
        protected virtual async Task Update(CreateOrEditSalesTargetDto input)
        {
            var salesTarget = await _salesTargetRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, salesTarget);

        }

        [AbpAuthorize(AppPermissions.Pages_SalesTargets_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _salesTargetRepository.DeleteAsync(input.Id);
        }
        [AbpAuthorize(AppPermissions.Pages_SalesTargets)]
        public async Task<List<SalesTargetUserLookupTableDto>> GetAllUserForTableDropdown()
        {
            return await _lookup_userRepository.GetAll()
                .Select(user => new SalesTargetUserLookupTableDto
                {
                    Id = user.Id,
                    DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_SalesTargets)]
        public async Task<List<SalesTargetSalesTeamLookupTableDto>> GetAllSalesTeamForTableDropdown()
        {
            return await _lookup_salesTeamRepository.GetAll()
                .Select(salesTeam => new SalesTargetSalesTeamLookupTableDto
                {
                    Id = salesTeam.Id,
                    DisplayName = salesTeam == null || salesTeam.Name == null ? "" : salesTeam.Name.ToString()
                }).ToListAsync();
        }

    }
}