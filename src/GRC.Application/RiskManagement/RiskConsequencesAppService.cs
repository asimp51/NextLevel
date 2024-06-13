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
    public class RiskConsequencesAppService : GRCAppServiceBase, IRiskConsequencesAppService
    {
        private readonly IRepository<RiskConsequence> _riskConsequenceRepository;
        private readonly IRiskConsequencesExcelExporter _riskConsequencesExcelExporter;
        private readonly IRepository<RiskHazard, int> _lookup_riskHazardRepository;

        public RiskConsequencesAppService(IRepository<RiskConsequence> riskConsequenceRepository, IRiskConsequencesExcelExporter riskConsequencesExcelExporter, IRepository<RiskHazard, int> lookup_riskHazardRepository)
        {
            _riskConsequenceRepository = riskConsequenceRepository;
            _riskConsequencesExcelExporter = riskConsequencesExcelExporter;
            _lookup_riskHazardRepository = lookup_riskHazardRepository;

        }

        public async Task<PagedResultDto<GetRiskConsequenceForViewDto>> GetAll(GetAllRiskConsequencesInput input)
        {

            var filteredRiskConsequences = _riskConsequenceRepository.GetAll()
                        .Include(e => e.RiskHazardFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Consequence.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ConsequenceFilter), e => e.Consequence == input.ConsequenceFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.RiskHazardDescriptionFilter), e => e.RiskHazardFk != null && e.RiskHazardFk.Description == input.RiskHazardDescriptionFilter);

            var pagedAndFilteredRiskConsequences = filteredRiskConsequences
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var riskConsequences = from o in pagedAndFilteredRiskConsequences
                                   join o1 in _lookup_riskHazardRepository.GetAll() on o.RiskHazardId equals o1.Id into j1
                                   from s1 in j1.DefaultIfEmpty()

                                   select new
                                   {

                                       o.Consequence,
                                       Id = o.Id,
                                       RiskHazardDescription = s1 == null || s1.Description == null ? "" : s1.Description.ToString()
                                   };

            var totalCount = await filteredRiskConsequences.CountAsync();

            var dbList = await riskConsequences.ToListAsync();
            var results = new List<GetRiskConsequenceForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetRiskConsequenceForViewDto()
                {
                    RiskConsequence = new RiskConsequenceDto
                    {

                        Consequence = o.Consequence,
                        Id = o.Id,
                    },
                    RiskHazardDescription = o.RiskHazardDescription
                };

                results.Add(res);
            }

            return new PagedResultDto<GetRiskConsequenceForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetRiskConsequenceForViewDto> GetRiskConsequenceForView(int id)
        {
            var riskConsequence = await _riskConsequenceRepository.GetAsync(id);

            var output = new GetRiskConsequenceForViewDto { RiskConsequence = ObjectMapper.Map<RiskConsequenceDto>(riskConsequence) };

            if (output.RiskConsequence.RiskHazardId != null)
            {
                var _lookupRiskHazard = await _lookup_riskHazardRepository.FirstOrDefaultAsync((int)output.RiskConsequence.RiskHazardId);
                output.RiskHazardDescription = _lookupRiskHazard?.Description?.ToString();
            }

            return output;
        }

        public async Task<GetRiskConsequenceForEditOutput> GetRiskConsequenceForEdit(EntityDto input)
        {
            var riskConsequence = await _riskConsequenceRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetRiskConsequenceForEditOutput { RiskConsequence = ObjectMapper.Map<CreateOrEditRiskConsequenceDto>(riskConsequence) };

            if (output.RiskConsequence.RiskHazardId != null)
            {
                var _lookupRiskHazard = await _lookup_riskHazardRepository.FirstOrDefaultAsync((int)output.RiskConsequence.RiskHazardId);
                output.RiskHazardDescription = _lookupRiskHazard?.Description?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditRiskConsequenceDto input)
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

        protected virtual async Task Create(CreateOrEditRiskConsequenceDto input)
        {
            var riskConsequence = ObjectMapper.Map<RiskConsequence>(input);

            if (AbpSession.TenantId != null)
            {
                riskConsequence.TenantId = (int?)AbpSession.TenantId;
            }

            await _riskConsequenceRepository.InsertAsync(riskConsequence);

        }

        protected virtual async Task Update(CreateOrEditRiskConsequenceDto input)
        {
            var riskConsequence = await _riskConsequenceRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, riskConsequence);

        }

        public async Task Delete(EntityDto input)
        {
            await _riskConsequenceRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetRiskConsequencesToExcel(GetAllRiskConsequencesForExcelInput input)
        {

            var filteredRiskConsequences = _riskConsequenceRepository.GetAll()
                        .Include(e => e.RiskHazardFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Consequence.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ConsequenceFilter), e => e.Consequence == input.ConsequenceFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.RiskHazardDescriptionFilter), e => e.RiskHazardFk != null && e.RiskHazardFk.Description == input.RiskHazardDescriptionFilter);

            var query = (from o in filteredRiskConsequences
                         join o1 in _lookup_riskHazardRepository.GetAll() on o.RiskHazardId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         select new GetRiskConsequenceForViewDto()
                         {
                             RiskConsequence = new RiskConsequenceDto
                             {
                                 Consequence = o.Consequence,
                                 Id = o.Id
                             },
                             RiskHazardDescription = s1 == null || s1.Description == null ? "" : s1.Description.ToString()
                         });

            var riskConsequenceListDtos = await query.ToListAsync();

            return _riskConsequencesExcelExporter.ExportToFile(riskConsequenceListDtos);
        }

        public async Task<List<RiskConsequenceRiskHazardLookupTableDto>> GetAllRiskHazardForTableDropdown()
        {
            return await _lookup_riskHazardRepository.GetAll()
                .Select(riskHazard => new RiskConsequenceRiskHazardLookupTableDto
                {
                    Id = riskHazard.Id,
                    DisplayName = riskHazard == null || riskHazard.Description == null ? "" : riskHazard.Description.ToString()
                }).ToListAsync();
        }

    }
}