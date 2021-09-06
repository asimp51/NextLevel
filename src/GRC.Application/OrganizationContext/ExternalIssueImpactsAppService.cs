

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.OrganizationContext.Exporting;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.OrganizationContext
{
    [AbpAuthorize(AppPermissions.Pages_ExternalIssueImpacts)]
    public class ExternalIssueImpactsAppService : GRCAppServiceBase, IExternalIssueImpactsAppService
    {
        private readonly IRepository<ExternalIssueImpact> _externalIssueImpactRepository;
        private readonly IExternalIssueImpactsExcelExporter _externalIssueImpactsExcelExporter;


        public ExternalIssueImpactsAppService(IRepository<ExternalIssueImpact> externalIssueImpactRepository, IExternalIssueImpactsExcelExporter externalIssueImpactsExcelExporter)
        {
            _externalIssueImpactRepository = externalIssueImpactRepository;
            _externalIssueImpactsExcelExporter = externalIssueImpactsExcelExporter;

        }

        public async Task<PagedResultDto<GetExternalIssueImpactForViewDto>> GetAll(GetAllExternalIssueImpactsInput input)
        {

            var filteredExternalIssueImpacts = _externalIssueImpactRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.PositiveImpact.Contains(input.Filter) || e.NegativeImpact.Contains(input.Filter))
                        .WhereIf(input.MinExternalIssueIdFilter != null, e => e.ExternalIssueId >= input.MinExternalIssueIdFilter)
                        .WhereIf(input.MaxExternalIssueIdFilter != null, e => e.ExternalIssueId <= input.MaxExternalIssueIdFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.PositiveImpactFilter), e => e.PositiveImpact == input.PositiveImpactFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NegativeImpactFilter), e => e.NegativeImpact == input.NegativeImpactFilter);

            var pagedAndFilteredExternalIssueImpacts = filteredExternalIssueImpacts
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var externalIssueImpacts = from o in pagedAndFilteredExternalIssueImpacts
                                       select new GetExternalIssueImpactForViewDto()
                                       {
                                           ExternalIssueImpact = new ExternalIssueImpactDto
                                           {
                                               ExternalIssueId = o.ExternalIssueId,
                                               PositiveImpact = o.PositiveImpact,
                                               NegativeImpact = o.NegativeImpact,
                                               Id = o.Id
                                           }
                                       };

            var totalCount = await filteredExternalIssueImpacts.CountAsync();

            return new PagedResultDto<GetExternalIssueImpactForViewDto>(
                totalCount,
                await externalIssueImpacts.ToListAsync()
            );
        }

        public async Task<GetExternalIssueImpactForViewDto> GetExternalIssueImpactForView(int id)
        {
            var externalIssueImpact = await _externalIssueImpactRepository.GetAsync(id);

            var output = new GetExternalIssueImpactForViewDto { ExternalIssueImpact = ObjectMapper.Map<ExternalIssueImpactDto>(externalIssueImpact) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_ExternalIssueImpacts_Edit)]
        public async Task<GetExternalIssueImpactForEditOutput> GetExternalIssueImpactForEdit(EntityDto input)
        {
            var externalIssueImpact = await _externalIssueImpactRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetExternalIssueImpactForEditOutput { ExternalIssueImpact = ObjectMapper.Map<CreateOrEditExternalIssueImpactDto>(externalIssueImpact) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditExternalIssueImpactDto input)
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

        [AbpAuthorize(AppPermissions.Pages_ExternalIssueImpacts_Create)]
        protected virtual async Task Create(CreateOrEditExternalIssueImpactDto input)
        {
            var externalIssueImpact = ObjectMapper.Map<ExternalIssueImpact>(input);


            if (AbpSession.TenantId != null)
            {
                externalIssueImpact.TenantId = (int?)AbpSession.TenantId;
            }


            await _externalIssueImpactRepository.InsertAsync(externalIssueImpact);
        }

        [AbpAuthorize(AppPermissions.Pages_ExternalIssueImpacts_Edit)]
        protected virtual async Task Update(CreateOrEditExternalIssueImpactDto input)
        {
            var externalIssueImpact = await _externalIssueImpactRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, externalIssueImpact);
        }

        [AbpAuthorize(AppPermissions.Pages_ExternalIssueImpacts_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _externalIssueImpactRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetExternalIssueImpactsToExcel(GetAllExternalIssueImpactsForExcelInput input)
        {

            var filteredExternalIssueImpacts = _externalIssueImpactRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.PositiveImpact.Contains(input.Filter) || e.NegativeImpact.Contains(input.Filter))
                        .WhereIf(input.MinExternalIssueIdFilter != null, e => e.ExternalIssueId >= input.MinExternalIssueIdFilter)
                        .WhereIf(input.MaxExternalIssueIdFilter != null, e => e.ExternalIssueId <= input.MaxExternalIssueIdFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.PositiveImpactFilter), e => e.PositiveImpact == input.PositiveImpactFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NegativeImpactFilter), e => e.NegativeImpact == input.NegativeImpactFilter);

            var query = (from o in filteredExternalIssueImpacts
                         select new GetExternalIssueImpactForViewDto()
                         {
                             ExternalIssueImpact = new ExternalIssueImpactDto
                             {
                                 ExternalIssueId = o.ExternalIssueId,
                                 PositiveImpact = o.PositiveImpact,
                                 NegativeImpact = o.NegativeImpact,
                                 Id = o.Id
                             }
                         });


            var externalIssueImpactListDtos = await query.ToListAsync();

            return _externalIssueImpactsExcelExporter.ExportToFile(externalIssueImpactListDtos);
        }


    }
}