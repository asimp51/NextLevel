using GRC.KPIManagement;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.KPIManagement.Exporting;
using GRC.KPIManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.KPIManagement
{
    [AbpAuthorize(AppPermissions.Pages_Administration_KPIEntries)]
    public class KPIEntriesAppService : GRCAppServiceBase, IKPIEntriesAppService
    {
        private readonly IRepository<KPIEntry> _kpiEntryRepository;
        private readonly IKPIEntriesExcelExporter _kpiEntriesExcelExporter;
        private readonly IRepository<KPI, int> _lookup_kpiRepository;

        public KPIEntriesAppService(IRepository<KPIEntry> kpiEntryRepository, IKPIEntriesExcelExporter kpiEntriesExcelExporter, IRepository<KPI, int> lookup_kpiRepository)
        {
            _kpiEntryRepository = kpiEntryRepository;
            _kpiEntriesExcelExporter = kpiEntriesExcelExporter;
            _lookup_kpiRepository = lookup_kpiRepository;

        }

        public async Task<PagedResultDto<GetKPIEntryForViewDto>> GetAll(GetAllKPIEntriesInput input)
        {

            var filteredKPIEntries = _kpiEntryRepository.GetAll()
                        .Include(e => e.KPIFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Frequency.Contains(input.Filter))
                        .WhereIf(input.MinDataValueFilter != null, e => e.DataValue >= input.MinDataValueFilter)
                        .WhereIf(input.MaxDataValueFilter != null, e => e.DataValue <= input.MaxDataValueFilter)
                        .WhereIf(input.MinEntryDateFilter != null, e => e.EntryDate >= input.MinEntryDateFilter)
                        .WhereIf(input.MaxEntryDateFilter != null, e => e.EntryDate <= input.MaxEntryDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FrequencyFilter), e => e.Frequency == input.FrequencyFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.KPIKPINameFilter), e => e.KPIFk != null && e.KPIFk.KPIName == input.KPIKPINameFilter);

            var pagedAndFilteredKPIEntries = filteredKPIEntries
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var kpiEntries = from o in pagedAndFilteredKPIEntries
                             join o1 in _lookup_kpiRepository.GetAll() on o.KPIId equals o1.Id into j1
                             from s1 in j1.DefaultIfEmpty()

                             select new
                             {

                                 o.DataValue,
                                 o.EntryDate,
                                 o.Frequency,
                                 Id = o.Id,
                                 KPIKPIName = s1 == null || s1.KPIName == null ? "" : s1.KPIName.ToString()
                             };

            var totalCount = await filteredKPIEntries.CountAsync();

            var dbList = await kpiEntries.ToListAsync();
            var results = new List<GetKPIEntryForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetKPIEntryForViewDto()
                {
                    KPIEntry = new KPIEntryDto
                    {

                        DataValue = o.DataValue,
                        EntryDate = o.EntryDate,
                        Frequency = o.Frequency,
                        Id = o.Id,
                    },
                    KPIKPIName = o.KPIKPIName
                };

                results.Add(res);
            }

            return new PagedResultDto<GetKPIEntryForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetKPIEntryForViewDto> GetKPIEntryForView(int id)
        {
            var kpiEntry = await _kpiEntryRepository.GetAsync(id);

            var output = new GetKPIEntryForViewDto { KPIEntry = ObjectMapper.Map<KPIEntryDto>(kpiEntry) };

            if (output.KPIEntry.KPIId != null)
            {
                var _lookupKPI = await _lookup_kpiRepository.FirstOrDefaultAsync((int)output.KPIEntry.KPIId);
                output.KPIKPIName = _lookupKPI?.KPIName?.ToString();
            }

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_Administration_KPIEntries_Edit)]
        public async Task<GetKPIEntryForEditOutput> GetKPIEntryForEdit(EntityDto input)
        {
            var kpiEntry = await _kpiEntryRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetKPIEntryForEditOutput { KPIEntry = ObjectMapper.Map<CreateOrEditKPIEntryDto>(kpiEntry) };

            if (output.KPIEntry.KPIId != null)
            {
                var _lookupKPI = await _lookup_kpiRepository.FirstOrDefaultAsync((int)output.KPIEntry.KPIId);
                output.KPIKPIName = _lookupKPI?.KPIName?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditKPIEntryDto input)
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

        [AbpAuthorize(AppPermissions.Pages_Administration_KPIEntries_Create)]
        protected virtual async Task Create(CreateOrEditKPIEntryDto input)
        {
            var kpiEntry = ObjectMapper.Map<KPIEntry>(input);

            if (AbpSession.TenantId != null)
            {
                kpiEntry.TenantId = (int?)AbpSession.TenantId;
            }

            await _kpiEntryRepository.InsertAsync(kpiEntry);

        }

        [AbpAuthorize(AppPermissions.Pages_Administration_KPIEntries_Edit)]
        protected virtual async Task Update(CreateOrEditKPIEntryDto input)
        {
            var kpiEntry = await _kpiEntryRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, kpiEntry);

        }

        [AbpAuthorize(AppPermissions.Pages_Administration_KPIEntries_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _kpiEntryRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetKPIEntriesToExcel(GetAllKPIEntriesForExcelInput input)
        {

            var filteredKPIEntries = _kpiEntryRepository.GetAll()
                        .Include(e => e.KPIFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Frequency.Contains(input.Filter))
                        .WhereIf(input.MinDataValueFilter != null, e => e.DataValue >= input.MinDataValueFilter)
                        .WhereIf(input.MaxDataValueFilter != null, e => e.DataValue <= input.MaxDataValueFilter)
                        .WhereIf(input.MinEntryDateFilter != null, e => e.EntryDate >= input.MinEntryDateFilter)
                        .WhereIf(input.MaxEntryDateFilter != null, e => e.EntryDate <= input.MaxEntryDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FrequencyFilter), e => e.Frequency == input.FrequencyFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.KPIKPINameFilter), e => e.KPIFk != null && e.KPIFk.KPIName == input.KPIKPINameFilter);

            var query = (from o in filteredKPIEntries
                         join o1 in _lookup_kpiRepository.GetAll() on o.KPIId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         select new GetKPIEntryForViewDto()
                         {
                             KPIEntry = new KPIEntryDto
                             {
                                 DataValue = o.DataValue,
                                 EntryDate = o.EntryDate,
                                 Frequency = o.Frequency,
                                 Id = o.Id
                             },
                             KPIKPIName = s1 == null || s1.KPIName == null ? "" : s1.KPIName.ToString()
                         });

            var kpiEntryListDtos = await query.ToListAsync();

            return _kpiEntriesExcelExporter.ExportToFile(kpiEntryListDtos);
        }

        [AbpAuthorize(AppPermissions.Pages_Administration_KPIEntries)]
        public async Task<List<KPIEntryKPILookupTableDto>> GetAllKPIForTableDropdown()
        {
            return await _lookup_kpiRepository.GetAll()
                .Select(kpi => new KPIEntryKPILookupTableDto
                {
                    Id = kpi.Id,
                    DisplayName = kpi == null || kpi.KPIName == null ? "" : kpi.KPIName.ToString()
                }).ToListAsync();
        }

    }
}