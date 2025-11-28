using GRC.KPIManagement;
using GRC.RiskManagement;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Common.Exporting;
using GRC.Common.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.Common
{
    public class KPIRisksAppService : GRCAppServiceBase, IKPIRisksAppService
    {
        private readonly IRepository<KPIRisk> _kpiRiskRepository;
        private readonly IKPIRisksExcelExporter _kpiRisksExcelExporter;
        private readonly IRepository<KPI, int> _lookup_kpiRepository;
        private readonly IRepository<Risk, int> _lookup_riskRepository;

        public KPIRisksAppService(IRepository<KPIRisk> kpiRiskRepository, IKPIRisksExcelExporter kpiRisksExcelExporter, IRepository<KPI, int> lookup_kpiRepository, IRepository<Risk, int> lookup_riskRepository)
        {
            _kpiRiskRepository = kpiRiskRepository;
            _kpiRisksExcelExporter = kpiRisksExcelExporter;
            _lookup_kpiRepository = lookup_kpiRepository;
            _lookup_riskRepository = lookup_riskRepository;

        }

        public async Task<PagedResultDto<GetKPIRiskForViewDto>> GetAll(GetAllKPIRisksInput input)
        {

            var filteredKPIRisks = _kpiRiskRepository.GetAll()
                        .Include(e => e.KPIFk)
                        .Include(e => e.RiskFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.KPIKPINameFilter), e => e.KPIFk != null && e.KPIFk.KPIName == input.KPIKPINameFilter);
            var pagedAndFilteredKPIRisks = filteredKPIRisks
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var kpiRisks = from o in pagedAndFilteredKPIRisks
                           join o1 in _lookup_kpiRepository.GetAll() on o.KPIId equals o1.Id into j1
                           from s1 in j1.DefaultIfEmpty()

                           join o2 in _lookup_riskRepository.GetAll() on o.RiskId equals o2.Id into j2
                           from s2 in j2.DefaultIfEmpty()

                           select new
                           {

                               Id = o.Id,
                               KPIKPIName = s1 == null || s1.KPIName == null ? "" : s1.KPIName.ToString(),
                               RiskTitle = s2 == null || s2.Title == null ? "" : s2.Title.ToString()
                           };

            var totalCount = await filteredKPIRisks.CountAsync();

            var dbList = await kpiRisks.ToListAsync();
            var results = new List<GetKPIRiskForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetKPIRiskForViewDto()
                {
                    KPIRisk = new KPIRiskDto
                    {

                        Id = o.Id,
                    },
                    KPIKPIName = o.KPIKPIName,
                    RiskTitle = o.RiskTitle
                };

                results.Add(res);
            }

            return new PagedResultDto<GetKPIRiskForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetKPIRiskForViewDto> GetKPIRiskForView(int id)
        {
            var kpiRisk = await _kpiRiskRepository.GetAsync(id);

            var output = new GetKPIRiskForViewDto { KPIRisk = ObjectMapper.Map<KPIRiskDto>(kpiRisk) };

            if (output.KPIRisk.KPIId != null)
            {
                var _lookupKPI = await _lookup_kpiRepository.FirstOrDefaultAsync((int)output.KPIRisk.KPIId);
                output.KPIKPIName = _lookupKPI?.KPIName?.ToString();
            }

            if (output.KPIRisk.RiskId != null)
            {
                var _lookupRisk = await _lookup_riskRepository.FirstOrDefaultAsync((int)output.KPIRisk.RiskId);
                output.RiskTitle = _lookupRisk?.Title?.ToString();
            }

            return output;
        }

        public async Task<GetKPIRiskForEditOutput> GetKPIRiskForEdit(EntityDto input)
        {
            var kpiRisk = await _kpiRiskRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetKPIRiskForEditOutput { KPIRisk = ObjectMapper.Map<CreateOrEditKPIRiskDto>(kpiRisk) };

            //if (output.KPIRisk.KPIId != null)
            //{
            //    var _lookupKPI = await _lookup_kpiRepository.FirstOrDefaultAsync((int)output.KPIRisk.KPIId);
            //    output.KPIKPIName = _lookupKPI?.KPIName?.ToString();
            //}

            //if (output.KPIRisk.RiskId != null)
            //{
            //    var _lookupRisk = await _lookup_riskRepository.FirstOrDefaultAsync((int)output.KPIRisk.RiskId);
            //    output.RiskTitle = _lookupRisk?.Title?.ToString();
            //}

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditKPIRiskDto input)
        {
            if(input.RiskId!=null)
            {
              //  await _kpiRiskRepository.HardDeleteAsync(c => c.RiskId == input.RiskId);

                foreach (var itm in input.KPIIds)
                {
                    var kpiRisk = new KPIRisk();
                    kpiRisk.RiskId = input.RiskId;
                    kpiRisk.KPIId = itm;
                    if (AbpSession.TenantId != null)
                    {
                        kpiRisk.TenantId = (int?)AbpSession.TenantId;
                    }

                    await _kpiRiskRepository.InsertAsync(kpiRisk);
                }
            }
            else if(input.KPIId!=null)
            {
            //    await _kpiRiskRepository.HardDeleteAsync(c => c.KPIId == input.KPIId);

                foreach (var itm in input.KPIIds)
                {
                    var kpiRisk = new KPIRisk();
                    kpiRisk.RiskId = itm;
                    kpiRisk.KPIId = input.KPIId;
                    if (AbpSession.TenantId != null)
                    {
                        kpiRisk.TenantId = (int?)AbpSession.TenantId;
                    }

                    await _kpiRiskRepository.InsertAsync(kpiRisk);
                }
            }
            //if (input.Id == null)
            //{
            //    await Create(input);
            //}
            //else
            //{
            //    await Update(input);
            //}
        }

        protected virtual async Task Create(CreateOrEditKPIRiskDto input)
        {
            var kpiRisk = ObjectMapper.Map<KPIRisk>(input);

            if (AbpSession.TenantId != null)
            {
                kpiRisk.TenantId = (int?)AbpSession.TenantId;
            }

            await _kpiRiskRepository.InsertAsync(kpiRisk);

        }

        protected virtual async Task Update(CreateOrEditKPIRiskDto input)
        {
            var kpiRisk = await _kpiRiskRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, kpiRisk);

        }

        public async Task Delete(EntityDto input)
        {
            await _kpiRiskRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetKPIRisksToExcel(GetAllKPIRisksForExcelInput input)
        {

            var filteredKPIRisks = _kpiRiskRepository.GetAll()
                        .Include(e => e.KPIFk)
                        .Include(e => e.RiskFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.KPIKPINameFilter), e => e.KPIFk != null && e.KPIFk.KPIName == input.KPIKPINameFilter);

            var query = (from o in filteredKPIRisks
                         join o1 in _lookup_kpiRepository.GetAll() on o.KPIId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         join o2 in _lookup_riskRepository.GetAll() on o.RiskId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()

                         select new GetKPIRiskForViewDto()
                         {
                             KPIRisk = new KPIRiskDto
                             {
                                 Id = o.Id
                             },
                             KPIKPIName = s1 == null || s1.KPIName == null ? "" : s1.KPIName.ToString(),
                             RiskTitle = s2 == null || s2.Title == null ? "" : s2.Title.ToString()
                         });

            var kpiRiskListDtos = await query.ToListAsync();

            return _kpiRisksExcelExporter.ExportToFile(kpiRiskListDtos);
        }

        public async Task<List<KPIRiskKPILookupTableDto>> GetAllKPIForTableDropdown()
        {
            return await _lookup_kpiRepository.GetAll()
                .Select(kpi => new KPIRiskKPILookupTableDto
                {
                    Id = kpi.Id,
                    DisplayName = kpi == null || kpi.KPIName == null ? "" : kpi.KPIName.ToString()
                }).ToListAsync();
        }

        public async Task<List<KPIRiskRiskLookupTableDto>> GetAllRiskForTableDropdown()
        {
            return await _lookup_riskRepository.GetAll()
                .Select(risk => new KPIRiskRiskLookupTableDto
                {
                    Id = risk.Id,
                    DisplayName = risk == null || risk.Title == null ? "" : risk.Title.ToString()
                }).ToListAsync();
        }

    }
}