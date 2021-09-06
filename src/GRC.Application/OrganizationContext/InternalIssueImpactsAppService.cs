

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
    [AbpAuthorize(AppPermissions.Pages_InternalIssueImpacts)]
    public class InternalIssueImpactsAppService : GRCAppServiceBase, IInternalIssueImpactsAppService
    {
        private readonly IRepository<InternalIssueImpact> _internalIssueImpactRepository;
        private readonly IInternalIssueImpactsExcelExporter _internalIssueImpactsExcelExporter;


        public InternalIssueImpactsAppService(IRepository<InternalIssueImpact> internalIssueImpactRepository, IInternalIssueImpactsExcelExporter internalIssueImpactsExcelExporter)
        {
            _internalIssueImpactRepository = internalIssueImpactRepository;
            _internalIssueImpactsExcelExporter = internalIssueImpactsExcelExporter;

        }

        public async Task<PagedResultDto<GetInternalIssueImpactForViewDto>> GetAll(GetAllInternalIssueImpactsInput input)
        {

            var filteredInternalIssueImpacts = _internalIssueImpactRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.PositiveImpact.Contains(input.Filter) || e.NegativeImpact.Contains(input.Filter))
                        .WhereIf(input.MinInternalIssueIdFilter != null, e => e.InternalIssueId >= input.MinInternalIssueIdFilter)
                        .WhereIf(input.MaxInternalIssueIdFilter != null, e => e.InternalIssueId <= input.MaxInternalIssueIdFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.PositiveImpactFilter), e => e.PositiveImpact == input.PositiveImpactFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NegativeImpactFilter), e => e.NegativeImpact == input.NegativeImpactFilter);

            var pagedAndFilteredInternalIssueImpacts = filteredInternalIssueImpacts
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var internalIssueImpacts = from o in pagedAndFilteredInternalIssueImpacts
                                       select new GetInternalIssueImpactForViewDto()
                                       {
                                           InternalIssueImpact = new InternalIssueImpactDto
                                           {
                                               InternalIssueId = o.InternalIssueId,
                                               PositiveImpact = o.PositiveImpact,
                                               NegativeImpact = o.NegativeImpact,
                                               Id = o.Id
                                           }
                                       };

            var totalCount = await filteredInternalIssueImpacts.CountAsync();

            return new PagedResultDto<GetInternalIssueImpactForViewDto>(
                totalCount,
                await internalIssueImpacts.ToListAsync()
            );
        }

        public async Task<GetInternalIssueImpactForViewDto> GetInternalIssueImpactForView(int id)
        {
            var internalIssueImpact = await _internalIssueImpactRepository.GetAsync(id);

            var output = new GetInternalIssueImpactForViewDto { InternalIssueImpact = ObjectMapper.Map<InternalIssueImpactDto>(internalIssueImpact) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_InternalIssueImpacts_Edit)]
        public async Task<GetInternalIssueImpactForEditOutput> GetInternalIssueImpactForEdit(EntityDto input)
        {
            var internalIssueImpact = await _internalIssueImpactRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetInternalIssueImpactForEditOutput { InternalIssueImpact = ObjectMapper.Map<CreateOrEditInternalIssueImpactDto>(internalIssueImpact) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditInternalIssueImpactDto input)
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

        [AbpAuthorize(AppPermissions.Pages_InternalIssueImpacts_Create)]
        protected virtual async Task Create(CreateOrEditInternalIssueImpactDto input)
        {
            var internalIssueImpact = ObjectMapper.Map<InternalIssueImpact>(input);


            if (AbpSession.TenantId != null)
            {
                internalIssueImpact.TenantId = (int?)AbpSession.TenantId;
            }


            await _internalIssueImpactRepository.InsertAsync(internalIssueImpact);
        }

        [AbpAuthorize(AppPermissions.Pages_InternalIssueImpacts_Edit)]
        protected virtual async Task Update(CreateOrEditInternalIssueImpactDto input)
        {
            var internalIssueImpact = await _internalIssueImpactRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, internalIssueImpact);
        }

        [AbpAuthorize(AppPermissions.Pages_InternalIssueImpacts_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _internalIssueImpactRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetInternalIssueImpactsToExcel(GetAllInternalIssueImpactsForExcelInput input)
        {

            var filteredInternalIssueImpacts = _internalIssueImpactRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.PositiveImpact.Contains(input.Filter) || e.NegativeImpact.Contains(input.Filter))
                        .WhereIf(input.MinInternalIssueIdFilter != null, e => e.InternalIssueId >= input.MinInternalIssueIdFilter)
                        .WhereIf(input.MaxInternalIssueIdFilter != null, e => e.InternalIssueId <= input.MaxInternalIssueIdFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.PositiveImpactFilter), e => e.PositiveImpact == input.PositiveImpactFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NegativeImpactFilter), e => e.NegativeImpact == input.NegativeImpactFilter);

            var query = (from o in filteredInternalIssueImpacts
                         select new GetInternalIssueImpactForViewDto()
                         {
                             InternalIssueImpact = new InternalIssueImpactDto
                             {
                                 InternalIssueId = o.InternalIssueId,
                                 PositiveImpact = o.PositiveImpact,
                                 NegativeImpact = o.NegativeImpact,
                                 Id = o.Id
                             }
                         });


            var internalIssueImpactListDtos = await query.ToListAsync();

            return _internalIssueImpactsExcelExporter.ExportToFile(internalIssueImpactListDtos);
        }


    }
}