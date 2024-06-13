using GRC.RiskManagement;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.RiskManagement.Exporting;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.RiskManagement
{
    public class RiskCausesAppService : GRCAppServiceBase, IRiskCausesAppService
    {
        private readonly IRepository<RiskCause> _riskCauseRepository;
        private readonly IRiskCausesExcelExporter _riskCausesExcelExporter;
        private readonly IRepository<RiskHazard, int> _lookup_riskHazardRepository;

        public RiskCausesAppService(IRepository<RiskCause> riskCauseRepository, IRiskCausesExcelExporter riskCausesExcelExporter, IRepository<RiskHazard, int> lookup_riskHazardRepository)
        {
            _riskCauseRepository = riskCauseRepository;
            _riskCausesExcelExporter = riskCausesExcelExporter;
            _lookup_riskHazardRepository = lookup_riskHazardRepository;

        }

        public async Task<PagedResultDto<GetRiskCauseForViewDto>> GetAll(GetAllRiskCausesInput input)
        {

            var filteredRiskCauses = _riskCauseRepository.GetAll()
                        .Include(e => e.RiskHazardFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Cause.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.CauseFilter), e => e.Cause == input.CauseFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.RiskHazardDescriptionFilter), e => e.RiskHazardFk != null && e.RiskHazardFk.Description == input.RiskHazardDescriptionFilter);

            var pagedAndFilteredRiskCauses = filteredRiskCauses
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var riskCauses = from o in pagedAndFilteredRiskCauses
                             join o1 in _lookup_riskHazardRepository.GetAll() on o.RiskHazardId equals o1.Id into j1
                             from s1 in j1.DefaultIfEmpty()

                             select new
                             {

                                 o.Cause,
                                 Id = o.Id,
                                 RiskHazardDescription = s1 == null || s1.Description == null ? "" : s1.Description.ToString()
                             };

            var totalCount = await filteredRiskCauses.CountAsync();

            var dbList = await riskCauses.ToListAsync();
            var results = new List<GetRiskCauseForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetRiskCauseForViewDto()
                {
                    RiskCause = new RiskCauseDto
                    {

                        Cause = o.Cause,
                        Id = o.Id,
                    },
                    RiskHazardDescription = o.RiskHazardDescription
                };

                results.Add(res);
            }

            return new PagedResultDto<GetRiskCauseForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetRiskCauseForViewDto> GetRiskCauseForView(int id)
        {
            var riskCause = await _riskCauseRepository.GetAsync(id);

            var output = new GetRiskCauseForViewDto { RiskCause = ObjectMapper.Map<RiskCauseDto>(riskCause) };

            if (output.RiskCause.RiskHazardId != null)
            {
                var _lookupRiskHazard = await _lookup_riskHazardRepository.FirstOrDefaultAsync((int)output.RiskCause.RiskHazardId);
                output.RiskHazardDescription = _lookupRiskHazard?.Description?.ToString();
            }

            return output;
        }

        public async Task<GetRiskCauseForEditOutput> GetRiskCauseForEdit(EntityDto input)
        {
            var riskCause = await _riskCauseRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetRiskCauseForEditOutput { RiskCause = ObjectMapper.Map<CreateOrEditRiskCauseDto>(riskCause) };

            if (output.RiskCause.RiskHazardId != null)
            {
                var _lookupRiskHazard = await _lookup_riskHazardRepository.FirstOrDefaultAsync((int)output.RiskCause.RiskHazardId);
                output.RiskHazardDescription = _lookupRiskHazard?.Description?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditRiskCauseDto input)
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

        protected virtual async Task Create(CreateOrEditRiskCauseDto input)
        {
            var riskCause = ObjectMapper.Map<RiskCause>(input);

            if (AbpSession.TenantId != null)
            {
                riskCause.TenantId = (int?)AbpSession.TenantId;
            }

            await _riskCauseRepository.InsertAsync(riskCause);

        }

        protected virtual async Task Update(CreateOrEditRiskCauseDto input)
        {
            var riskCause = await _riskCauseRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, riskCause);

        }

        public async Task Delete(EntityDto input)
        {
            await _riskCauseRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetRiskCausesToExcel(GetAllRiskCausesForExcelInput input)
        {

            var filteredRiskCauses = _riskCauseRepository.GetAll()
                        .Include(e => e.RiskHazardFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Cause.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.CauseFilter), e => e.Cause == input.CauseFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.RiskHazardDescriptionFilter), e => e.RiskHazardFk != null && e.RiskHazardFk.Description == input.RiskHazardDescriptionFilter);

            var query = (from o in filteredRiskCauses
                         join o1 in _lookup_riskHazardRepository.GetAll() on o.RiskHazardId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         select new GetRiskCauseForViewDto()
                         {
                             RiskCause = new RiskCauseDto
                             {
                                 Cause = o.Cause,
                                 Id = o.Id
                             },
                             RiskHazardDescription = s1 == null || s1.Description == null ? "" : s1.Description.ToString()
                         });

            var riskCauseListDtos = await query.ToListAsync();

            return _riskCausesExcelExporter.ExportToFile(riskCauseListDtos);
        }

        public async Task<List<RiskCauseRiskHazardLookupTableDto>> GetAllRiskHazardForTableDropdown()
        {
            return await _lookup_riskHazardRepository.GetAll()
                .Select(riskHazard => new RiskCauseRiskHazardLookupTableDto
                {
                    Id = riskHazard.Id,
                    DisplayName = riskHazard == null || riskHazard.Description == null ? "" : riskHazard.Description.ToString()
                }).ToListAsync();
        }

    }
}