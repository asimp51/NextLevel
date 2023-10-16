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
using System.Diagnostics;

namespace GRC.RiskManagement
{
    public class RiskTypeExamplesAppService : GRCAppServiceBase, IRiskTypeExamplesAppService
    {
        private readonly IRepository<RiskTypeExample> _riskTypeExampleRepository;
        private readonly IRiskTypeExamplesExcelExporter _riskTypeExamplesExcelExporter;
        private readonly IRepository<RiskType, int> _lookup_riskTypeRepository;

        public RiskTypeExamplesAppService(IRepository<RiskTypeExample> riskTypeExampleRepository, IRiskTypeExamplesExcelExporter riskTypeExamplesExcelExporter, IRepository<RiskType, int> lookup_riskTypeRepository)
        {
            _riskTypeExampleRepository = riskTypeExampleRepository;
            _riskTypeExamplesExcelExporter = riskTypeExamplesExcelExporter;
            _lookup_riskTypeRepository = lookup_riskTypeRepository;

        }

        public async Task<PagedResultDto<GetRiskTypeExampleForViewDto>> GetAll(GetAllRiskTypeExamplesInput input)
        {

            var filteredRiskTypeExamples = _riskTypeExampleRepository.GetAll()
                        .Include(e => e.RiskTypeFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Example.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ExampleFilter), e => e.Example == input.ExampleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.RiskTypeTitleFilter), e => e.RiskTypeFk != null && e.RiskTypeFk.Title == input.RiskTypeTitleFilter);

            var pagedAndFilteredRiskTypeExamples = filteredRiskTypeExamples
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var riskTypeExamples = from o in pagedAndFilteredRiskTypeExamples
                                   join o1 in _lookup_riskTypeRepository.GetAll() on o.RiskTypeId equals o1.Id into j1
                                   from s1 in j1.DefaultIfEmpty()

                                   select new
                                   {

                                       o.Example,
                                       Id = o.Id,
                                       RiskTypeTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString()
                                   };

            var totalCount = await filteredRiskTypeExamples.CountAsync();

            var dbList = await riskTypeExamples.ToListAsync();
            var results = new List<GetRiskTypeExampleForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetRiskTypeExampleForViewDto()
                {
                    RiskTypeExample = new RiskTypeExampleDto
                    {

                        Example = o.Example,
                        Id = o.Id,
                    },
                    RiskTypeTitle = o.RiskTypeTitle
                };

                results.Add(res);
            }

            return new PagedResultDto<GetRiskTypeExampleForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetRiskHazardForEditOutput> GetRiskTypeExampleForView(string Activityname)
        {
            var riskType= await _lookup_riskTypeRepository.FirstOrDefaultAsync(c=> c.Title.Contains(Activityname.Trim()));
            var riskTypeExample = await _riskTypeExampleRepository.GetAllListAsync(c=>c.RiskTypeId== riskType.Id);

            var output = new GetRiskHazardForEditOutput { RiskTypeExample = ObjectMapper.Map<List<RiskTypeExampleDto>>(riskTypeExample) };

            
            return output;
        }

        public async Task<GetRiskTypeExampleForEditOutput> GetRiskTypeExampleForEdit(EntityDto input)
        {
            var riskTypeExample = await _riskTypeExampleRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetRiskTypeExampleForEditOutput { RiskTypeExample = ObjectMapper.Map<CreateOrEditRiskTypeExampleDto>(riskTypeExample) };

            if (output.RiskTypeExample.RiskTypeId != null)
            {
                var _lookupRiskType = await _lookup_riskTypeRepository.FirstOrDefaultAsync((int)output.RiskTypeExample.RiskTypeId);
                output.RiskTypeTitle = _lookupRiskType?.Title?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditRiskTypeExampleDto input)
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

        protected virtual async Task Create(CreateOrEditRiskTypeExampleDto input)
        {
            var riskTypeExample = ObjectMapper.Map<RiskTypeExample>(input);

            if (AbpSession.TenantId != null)
            {
                riskTypeExample.TenantId = (int?)AbpSession.TenantId;
            }

            await _riskTypeExampleRepository.InsertAsync(riskTypeExample);

        }

        protected virtual async Task Update(CreateOrEditRiskTypeExampleDto input)
        {
            var riskTypeExample = await _riskTypeExampleRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, riskTypeExample);

        }

        public async Task Delete(EntityDto input)
        {
            await _riskTypeExampleRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetRiskTypeExamplesToExcel(GetAllRiskTypeExamplesForExcelInput input)
        {

            var filteredRiskTypeExamples = _riskTypeExampleRepository.GetAll()
                        .Include(e => e.RiskTypeFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Example.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ExampleFilter), e => e.Example == input.ExampleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.RiskTypeTitleFilter), e => e.RiskTypeFk != null && e.RiskTypeFk.Title == input.RiskTypeTitleFilter);

            var query = (from o in filteredRiskTypeExamples
                         join o1 in _lookup_riskTypeRepository.GetAll() on o.RiskTypeId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         select new GetRiskTypeExampleForViewDto()
                         {
                             RiskTypeExample = new RiskTypeExampleDto
                             {
                                 Example = o.Example,
                                 Id = o.Id
                             },
                             RiskTypeTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString()
                         });

            var riskTypeExampleListDtos = await query.ToListAsync();

            return _riskTypeExamplesExcelExporter.ExportToFile(riskTypeExampleListDtos);
        }

        public async Task<List<RiskTypeExampleRiskTypeLookupTableDto>> GetAllRiskTypeForTableDropdown()
        {
            return await _lookup_riskTypeRepository.GetAll()
                .Select(riskType => new RiskTypeExampleRiskTypeLookupTableDto
                {
                    Id = riskType.Id,
                    DisplayName = riskType == null || riskType.Title == null ? "" : riskType.Title.ToString()
                }).ToListAsync();
        }

    }
}