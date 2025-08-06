using GRC.KPIManagement;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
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
    [AbpAuthorize(AppPermissions.Pages_KPIFormulaDependencies)]
    public class KPIFormulaDependenciesAppService : GRCAppServiceBase, IKPIFormulaDependenciesAppService
    {
        private readonly IRepository<KPIFormulaDependency> _kpiFormulaDependencyRepository;
        private readonly IRepository<KPI, int> _lookup_kpiRepository;

        public KPIFormulaDependenciesAppService(IRepository<KPIFormulaDependency> kpiFormulaDependencyRepository, IRepository<KPI, int> lookup_kpiRepository)
        {
            _kpiFormulaDependencyRepository = kpiFormulaDependencyRepository;
            _lookup_kpiRepository = lookup_kpiRepository;

        }

        public async Task<PagedResultDto<GetKPIFormulaDependencyForViewDto>> GetAll(GetAllKPIFormulaDependenciesInput input)
        {

            var filteredKPIFormulaDependencies = _kpiFormulaDependencyRepository.GetAll()
                        .Include(e => e.ParentKPIFk)
                        .Include(e => e.DependentKPIFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.KPIKPINameFilter), e => e.ParentKPIFk != null && e.ParentKPIFk.KPIName == input.KPIKPINameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.KPIKPIName2Filter), e => e.DependentKPIFk != null && e.DependentKPIFk.KPIName == input.KPIKPIName2Filter);

            var pagedAndFilteredKPIFormulaDependencies = filteredKPIFormulaDependencies
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var kpiFormulaDependencies = from o in pagedAndFilteredKPIFormulaDependencies
                                         join o1 in _lookup_kpiRepository.GetAll() on o.ParentKPIId equals o1.Id into j1
                                         from s1 in j1.DefaultIfEmpty()

                                         join o2 in _lookup_kpiRepository.GetAll() on o.DependentKPIId equals o2.Id into j2
                                         from s2 in j2.DefaultIfEmpty()

                                         select new
                                         {

                                             Id = o.Id,
                                             KPIKPIName = s1 == null || s1.KPIName == null ? "" : s1.KPIName.ToString(),
                                             KPIKPIName2 = s2 == null || s2.KPIName == null ? "" : s2.KPIName.ToString()
                                         };

            var totalCount = await filteredKPIFormulaDependencies.CountAsync();

            var dbList = await kpiFormulaDependencies.ToListAsync();
            var results = new List<GetKPIFormulaDependencyForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetKPIFormulaDependencyForViewDto()
                {
                    KPIFormulaDependency = new KPIFormulaDependencyDto
                    {

                        Id = o.Id,
                    },
                    KPIKPIName = o.KPIKPIName,
                    KPIKPIName2 = o.KPIKPIName2
                };

                results.Add(res);
            }

            return new PagedResultDto<GetKPIFormulaDependencyForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_KPIFormulaDependencies_Edit)]
        public async Task<GetKPIFormulaDependencyForEditOutput> GetKPIFormulaDependencyForEdit(EntityDto input)
        {
            var kpiFormulaDependency = await _kpiFormulaDependencyRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetKPIFormulaDependencyForEditOutput { KPIFormulaDependency = ObjectMapper.Map<CreateOrEditKPIFormulaDependencyDto>(kpiFormulaDependency) };

            if (output.KPIFormulaDependency.ParentKPIId != null)
            {
                var _lookupKPI = await _lookup_kpiRepository.FirstOrDefaultAsync((int)output.KPIFormulaDependency.ParentKPIId);
                output.KPIKPIName = _lookupKPI?.KPIName?.ToString();
            }

            if (output.KPIFormulaDependency.DependentKPIId != null)
            {
                var _lookupKPI = await _lookup_kpiRepository.FirstOrDefaultAsync((int)output.KPIFormulaDependency.DependentKPIId);
                output.KPIKPIName2 = _lookupKPI?.KPIName?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditKPIFormulaDependencyDto input)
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

        [AbpAuthorize(AppPermissions.Pages_KPIFormulaDependencies_Create)]
        protected virtual async Task Create(CreateOrEditKPIFormulaDependencyDto input)
        {
            var kpiFormulaDependency = ObjectMapper.Map<KPIFormulaDependency>(input);

            if (AbpSession.TenantId != null)
            {
                kpiFormulaDependency.TenantId = (int?)AbpSession.TenantId;
            }

            await _kpiFormulaDependencyRepository.InsertAsync(kpiFormulaDependency);

        }

        [AbpAuthorize(AppPermissions.Pages_KPIFormulaDependencies_Edit)]
        protected virtual async Task Update(CreateOrEditKPIFormulaDependencyDto input)
        {
            var kpiFormulaDependency = await _kpiFormulaDependencyRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, kpiFormulaDependency);

        }

        [AbpAuthorize(AppPermissions.Pages_KPIFormulaDependencies_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _kpiFormulaDependencyRepository.DeleteAsync(input.Id);
        }
        [AbpAuthorize(AppPermissions.Pages_KPIFormulaDependencies)]
        public async Task<List<KPIFormulaDependencyKPILookupTableDto>> GetAllKPIForTableDropdown()
        {
            return await _lookup_kpiRepository.GetAll()
                .Select(kpi => new KPIFormulaDependencyKPILookupTableDto
                {
                    Id = kpi.Id,
                    DisplayName = kpi == null || kpi.KPIName == null ? "" : kpi.KPIName.ToString()
                }).ToListAsync();
        }

    }
}