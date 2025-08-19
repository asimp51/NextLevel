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
    [AbpAuthorize(AppPermissions.Pages_SalesWeeklyPlanItems)]
    public class SalesWeeklyPlanItemsAppService : GRCAppServiceBase, ISalesWeeklyPlanItemsAppService
    {
        private readonly IRepository<SalesWeeklyPlanItem> _salesWeeklyPlanItemRepository;
        private readonly IRepository<SalesVisit, int> _lookup_salesVisitRepository;
        private readonly IRepository<SalesWeeklyPlan, int> _lookup_salesWeeklyPlanRepository;
        private readonly IRepository<SalesCompany, int> _lookup_salesCompanyRepository;

        public SalesWeeklyPlanItemsAppService(IRepository<SalesWeeklyPlanItem> salesWeeklyPlanItemRepository, IRepository<SalesVisit, int> lookup_salesVisitRepository, IRepository<SalesWeeklyPlan, int> lookup_salesWeeklyPlanRepository, IRepository<SalesCompany, int> lookup_salesCompanyRepository)
        {
            _salesWeeklyPlanItemRepository = salesWeeklyPlanItemRepository;
            _lookup_salesVisitRepository = lookup_salesVisitRepository;
            _lookup_salesWeeklyPlanRepository = lookup_salesWeeklyPlanRepository;
            _lookup_salesCompanyRepository = lookup_salesCompanyRepository;

        }

        public async Task<PagedResultDto<GetSalesWeeklyPlanItemForViewDto>> GetAll(GetAllSalesWeeklyPlanItemsInput input)
        {

            var filteredSalesWeeklyPlanItems = _salesWeeklyPlanItemRepository.GetAll()
                        .Include(e => e.SalesVisitFk)
                        .Include(e => e.SalesWeeklyPlanFk)
                        .Include(e => e.SalesCompanyFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Notes.Contains(input.Filter))
                        .WhereIf(input.MinPlannedDateFilter != null, e => e.PlannedDate >= input.MinPlannedDateFilter)
                        .WhereIf(input.MaxPlannedDateFilter != null, e => e.PlannedDate <= input.MaxPlannedDateFilter)
                        .WhereIf(input.MinPlannedTimeFilter != null, e => e.PlannedTime >= input.MinPlannedTimeFilter)
                        .WhereIf(input.MaxPlannedTimeFilter != null, e => e.PlannedTime <= input.MaxPlannedTimeFilter)
                        .WhereIf(input.MinVisitTypeFilter != null, e => e.VisitType >= input.MinVisitTypeFilter)
                        .WhereIf(input.MaxVisitTypeFilter != null, e => e.VisitType <= input.MaxVisitTypeFilter)
                        .WhereIf(input.IsCompletedFilter.HasValue && input.IsCompletedFilter > -1, e => (input.IsCompletedFilter == 1 && e.IsCompleted) || (input.IsCompletedFilter == 0 && !e.IsCompleted))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NotesFilter), e => e.Notes == input.NotesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SalesVisitNotesFilter), e => e.SalesVisitFk != null && e.SalesVisitFk.Notes == input.SalesVisitNotesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SalesWeeklyPlanNotesFilter), e => e.SalesWeeklyPlanFk != null && e.SalesWeeklyPlanFk.Notes == input.SalesWeeklyPlanNotesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SalesCompanyNameFilter), e => e.SalesCompanyFk != null && e.SalesCompanyFk.Name == input.SalesCompanyNameFilter);

            var pagedAndFilteredSalesWeeklyPlanItems = filteredSalesWeeklyPlanItems
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var salesWeeklyPlanItems = from o in pagedAndFilteredSalesWeeklyPlanItems
                                       join o1 in _lookup_salesVisitRepository.GetAll() on o.SalesVisitId equals o1.Id into j1
                                       from s1 in j1.DefaultIfEmpty()

                                       join o2 in _lookup_salesWeeklyPlanRepository.GetAll() on o.SalesWeeklyPlanId equals o2.Id into j2
                                       from s2 in j2.DefaultIfEmpty()

                                       join o3 in _lookup_salesCompanyRepository.GetAll() on o.SalesCompanyId equals o3.Id into j3
                                       from s3 in j3.DefaultIfEmpty()

                                       select new
                                       {

                                           o.PlannedDate,
                                           o.PlannedTime,
                                           o.VisitType,
                                           o.IsCompleted,
                                           o.Notes,
                                           Id = o.Id,
                                           SalesVisitNotes = s1 == null || s1.Notes == null ? "" : s1.Notes.ToString(),
                                           SalesWeeklyPlanNotes = s2 == null || s2.Notes == null ? "" : s2.Notes.ToString(),
                                           SalesCompanyName = s3 == null || s3.Name == null ? "" : s3.Name.ToString()
                                       };

            var totalCount = await filteredSalesWeeklyPlanItems.CountAsync();

            var dbList = await salesWeeklyPlanItems.ToListAsync();
            var results = new List<GetSalesWeeklyPlanItemForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetSalesWeeklyPlanItemForViewDto()
                {
                    SalesWeeklyPlanItem = new SalesWeeklyPlanItemDto
                    {

                        PlannedDate = o.PlannedDate,
                        PlannedTime = o.PlannedTime,
                        VisitType = o.VisitType,
                        IsCompleted = o.IsCompleted,
                        Notes = o.Notes,
                        Id = o.Id,
                    },
                    SalesVisitNotes = o.SalesVisitNotes,
                    SalesWeeklyPlanNotes = o.SalesWeeklyPlanNotes,
                    SalesCompanyName = o.SalesCompanyName
                };

                results.Add(res);
            }

            return new PagedResultDto<GetSalesWeeklyPlanItemForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_SalesWeeklyPlanItems_Edit)]
        public async Task<GetSalesWeeklyPlanItemForEditOutput> GetSalesWeeklyPlanItemForEdit(EntityDto input)
        {
            var salesWeeklyPlanItem = await _salesWeeklyPlanItemRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetSalesWeeklyPlanItemForEditOutput { SalesWeeklyPlanItem = ObjectMapper.Map<CreateOrEditSalesWeeklyPlanItemDto>(salesWeeklyPlanItem) };

            if (output.SalesWeeklyPlanItem.SalesVisitId != null)
            {
                var _lookupSalesVisit = await _lookup_salesVisitRepository.FirstOrDefaultAsync((int)output.SalesWeeklyPlanItem.SalesVisitId);
                output.SalesVisitNotes = _lookupSalesVisit?.Notes?.ToString();
            }

            if (output.SalesWeeklyPlanItem.SalesWeeklyPlanId != null)
            {
                var _lookupSalesWeeklyPlan = await _lookup_salesWeeklyPlanRepository.FirstOrDefaultAsync((int)output.SalesWeeklyPlanItem.SalesWeeklyPlanId);
                output.SalesWeeklyPlanNotes = _lookupSalesWeeklyPlan?.Notes?.ToString();
            }

            if (output.SalesWeeklyPlanItem.SalesCompanyId != null)
            {
                var _lookupSalesCompany = await _lookup_salesCompanyRepository.FirstOrDefaultAsync((int)output.SalesWeeklyPlanItem.SalesCompanyId);
                output.SalesCompanyName = _lookupSalesCompany?.Name?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditSalesWeeklyPlanItemDto input)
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

        [AbpAuthorize(AppPermissions.Pages_SalesWeeklyPlanItems_Create)]
        protected virtual async Task Create(CreateOrEditSalesWeeklyPlanItemDto input)
        {
            var salesWeeklyPlanItem = ObjectMapper.Map<SalesWeeklyPlanItem>(input);

            if (AbpSession.TenantId != null)
            {
                salesWeeklyPlanItem.TenantId = (int?)AbpSession.TenantId;
            }

            await _salesWeeklyPlanItemRepository.InsertAsync(salesWeeklyPlanItem);

        }

        [AbpAuthorize(AppPermissions.Pages_SalesWeeklyPlanItems_Edit)]
        protected virtual async Task Update(CreateOrEditSalesWeeklyPlanItemDto input)
        {
            var salesWeeklyPlanItem = await _salesWeeklyPlanItemRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, salesWeeklyPlanItem);

        }

        [AbpAuthorize(AppPermissions.Pages_SalesWeeklyPlanItems_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _salesWeeklyPlanItemRepository.DeleteAsync(input.Id);
        }
        [AbpAuthorize(AppPermissions.Pages_SalesWeeklyPlanItems)]
        public async Task<List<SalesWeeklyPlanItemSalesVisitLookupTableDto>> GetAllSalesVisitForTableDropdown()
        {
            return await _lookup_salesVisitRepository.GetAll()
                .Select(salesVisit => new SalesWeeklyPlanItemSalesVisitLookupTableDto
                {
                    Id = salesVisit.Id,
                    DisplayName = salesVisit == null || salesVisit.Notes == null ? "" : salesVisit.Notes.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_SalesWeeklyPlanItems)]
        public async Task<List<SalesWeeklyPlanItemSalesWeeklyPlanLookupTableDto>> GetAllSalesWeeklyPlanForTableDropdown()
        {
            return await _lookup_salesWeeklyPlanRepository.GetAll()
                .Select(salesWeeklyPlan => new SalesWeeklyPlanItemSalesWeeklyPlanLookupTableDto
                {
                    Id = salesWeeklyPlan.Id,
                    DisplayName = salesWeeklyPlan == null || salesWeeklyPlan.Notes == null ? "" : salesWeeklyPlan.Notes.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_SalesWeeklyPlanItems)]
        public async Task<List<SalesWeeklyPlanItemSalesCompanyLookupTableDto>> GetAllSalesCompanyForTableDropdown()
        {
            return await _lookup_salesCompanyRepository.GetAll()
                .Select(salesCompany => new SalesWeeklyPlanItemSalesCompanyLookupTableDto
                {
                    Id = salesCompany.Id,
                    DisplayName = salesCompany == null || salesCompany.Name == null ? "" : salesCompany.Name.ToString()
                }).ToListAsync();
        }

    }
}