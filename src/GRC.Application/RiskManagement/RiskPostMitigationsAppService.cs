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
    public class RiskPostMitigationsAppService : GRCAppServiceBase, IRiskPostMitigationsAppService
    {
        private readonly IRepository<RiskPostMitigation> _riskPostMitigationRepository;
        private readonly IRiskPostMitigationsExcelExporter _riskPostMitigationsExcelExporter;
        private readonly IRepository<RiskHazard, int> _lookup_riskHazardRepository;

        public RiskPostMitigationsAppService(IRepository<RiskPostMitigation> riskPostMitigationRepository, IRiskPostMitigationsExcelExporter riskPostMitigationsExcelExporter, IRepository<RiskHazard, int> lookup_riskHazardRepository)
        {
            _riskPostMitigationRepository = riskPostMitigationRepository;
            _riskPostMitigationsExcelExporter = riskPostMitigationsExcelExporter;
            _lookup_riskHazardRepository = lookup_riskHazardRepository;

        }

        public async Task<PagedResultDto<GetRiskPostMitigationForViewDto>> GetAll(GetAllRiskPostMitigationsInput input)
        {

            var filteredRiskPostMitigations = _riskPostMitigationRepository.GetAll()
                        .Include(e => e.RiskHazardFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.RiskHazardDescriptionFilter), e => e.RiskHazardFk != null && e.RiskHazardFk.Description == input.RiskHazardDescriptionFilter);

            var pagedAndFilteredRiskPostMitigations = filteredRiskPostMitigations
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var riskPostMitigations = from o in pagedAndFilteredRiskPostMitigations
                                      join o1 in _lookup_riskHazardRepository.GetAll() on o.RiskHazardId equals o1.Id into j1
                                      from s1 in j1.DefaultIfEmpty()

                                      select new
                                      {

                                          o.Description,
                                          Id = o.Id,
                                          RiskHazardDescription = s1 == null || s1.Description == null ? "" : s1.Description.ToString()
                                      };

            var totalCount = await filteredRiskPostMitigations.CountAsync();

            var dbList = await riskPostMitigations.ToListAsync();
            var results = new List<GetRiskPostMitigationForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetRiskPostMitigationForViewDto()
                {
                    RiskPostMitigation = new RiskPostMitigationDto
                    {

                        Description = o.Description,
                        Id = o.Id,
                    },
                    RiskHazardDescription = o.RiskHazardDescription
                };

                results.Add(res);
            }

            return new PagedResultDto<GetRiskPostMitigationForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetRiskPostMitigationForViewDto> GetRiskPostMitigationForView(int id)
        {
            var riskPostMitigation = await _riskPostMitigationRepository.GetAsync(id);

            var output = new GetRiskPostMitigationForViewDto { RiskPostMitigation = ObjectMapper.Map<RiskPostMitigationDto>(riskPostMitigation) };

            if (output.RiskPostMitigation.RiskHazardId != null)
            {
                var _lookupRiskHazard = await _lookup_riskHazardRepository.FirstOrDefaultAsync((int)output.RiskPostMitigation.RiskHazardId);
                output.RiskHazardDescription = _lookupRiskHazard?.Description?.ToString();
            }

            return output;
        }

        public async Task<GetRiskPostMitigationForEditOutput> GetRiskPostMitigationForEdit(EntityDto input)
        {
            var riskPostMitigation = await _riskPostMitigationRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetRiskPostMitigationForEditOutput { RiskPostMitigation = ObjectMapper.Map<CreateOrEditRiskPostMitigationDto>(riskPostMitigation) };

            if (output.RiskPostMitigation.RiskHazardId != null)
            {
                var _lookupRiskHazard = await _lookup_riskHazardRepository.FirstOrDefaultAsync((int)output.RiskPostMitigation.RiskHazardId);
                output.RiskHazardDescription = _lookupRiskHazard?.Description?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditRiskPostMitigationDto input)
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

        protected virtual async Task Create(CreateOrEditRiskPostMitigationDto input)
        {
            var riskPostMitigation = ObjectMapper.Map<RiskPostMitigation>(input);

            if (AbpSession.TenantId != null)
            {
                riskPostMitigation.TenantId = (int?)AbpSession.TenantId;
            }

            await _riskPostMitigationRepository.InsertAsync(riskPostMitigation);

        }

        protected virtual async Task Update(CreateOrEditRiskPostMitigationDto input)
        {
            var riskPostMitigation = await _riskPostMitigationRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, riskPostMitigation);

        }

        public async Task Delete(EntityDto input)
        {
            await _riskPostMitigationRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetRiskPostMitigationsToExcel(GetAllRiskPostMitigationsForExcelInput input)
        {

            var filteredRiskPostMitigations = _riskPostMitigationRepository.GetAll()
                        .Include(e => e.RiskHazardFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.RiskHazardDescriptionFilter), e => e.RiskHazardFk != null && e.RiskHazardFk.Description == input.RiskHazardDescriptionFilter);

            var query = (from o in filteredRiskPostMitigations
                         join o1 in _lookup_riskHazardRepository.GetAll() on o.RiskHazardId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         select new GetRiskPostMitigationForViewDto()
                         {
                             RiskPostMitigation = new RiskPostMitigationDto
                             {
                                 Description = o.Description,
                                 Id = o.Id
                             },
                             RiskHazardDescription = s1 == null || s1.Description == null ? "" : s1.Description.ToString()
                         });

            var riskPostMitigationListDtos = await query.ToListAsync();

            return _riskPostMitigationsExcelExporter.ExportToFile(riskPostMitigationListDtos);
        }

        public async Task<List<RiskPostMitigationRiskHazardLookupTableDto>> GetAllRiskHazardForTableDropdown()
        {
            return await _lookup_riskHazardRepository.GetAll()
                .Select(riskHazard => new RiskPostMitigationRiskHazardLookupTableDto
                {
                    Id = riskHazard.Id,
                    DisplayName = riskHazard == null || riskHazard.Description == null ? "" : riskHazard.Description.ToString()
                }).ToListAsync();
        }

    }
}