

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
    [AbpAuthorize(AppPermissions.Pages_ContextImpacts)]
    public class ContextImpactsAppService : GRCAppServiceBase, IContextImpactsAppService
    {
        private readonly IRepository<ContextImpact> _contextImpactRepository;
        private readonly IContextImpactsExcelExporter _contextImpactsExcelExporter;


        public ContextImpactsAppService(IRepository<ContextImpact> contextImpactRepository, IContextImpactsExcelExporter contextImpactsExcelExporter)
        {
            _contextImpactRepository = contextImpactRepository;
            _contextImpactsExcelExporter = contextImpactsExcelExporter;

        }

        public async Task<PagedResultDto<GetContextImpactForViewDto>> GetAll(GetAllContextImpactsInput input)
        {

            var filteredContextImpacts = _contextImpactRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.PositiveImapct.Contains(input.Filter) || e.NegativeImpact.Contains(input.Filter))
                        .WhereIf(input.MinContextIssueIdFilter != null, e => e.ContextIssueId >= input.MinContextIssueIdFilter)
                        .WhereIf(input.MaxContextIssueIdFilter != null, e => e.ContextIssueId <= input.MaxContextIssueIdFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.PositiveImapctFilter), e => e.PositiveImapct == input.PositiveImapctFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NegativeImpactFilter), e => e.NegativeImpact == input.NegativeImpactFilter);

            var pagedAndFilteredContextImpacts = filteredContextImpacts
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var contextImpacts = from o in pagedAndFilteredContextImpacts
                                 select new GetContextImpactForViewDto()
                                 {
                                     ContextImpact = new ContextImpactDto
                                     {
                                         ContextIssueId = o.ContextIssueId,
                                         PositiveImapct = o.PositiveImapct,
                                         NegativeImpact = o.NegativeImpact,
                                         Id = o.Id
                                     }
                                 };

            var totalCount = await filteredContextImpacts.CountAsync();

            return new PagedResultDto<GetContextImpactForViewDto>(
                totalCount,
                await contextImpacts.ToListAsync()
            );
        }

        public async Task<GetContextImpactForViewDto> GetContextImpactForView(int id)
        {
            var contextImpact = await _contextImpactRepository.GetAsync(id);

            var output = new GetContextImpactForViewDto { ContextImpact = ObjectMapper.Map<ContextImpactDto>(contextImpact) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_ContextImpacts_Edit)]
        public async Task<GetContextImpactForEditOutput> GetContextImpactForEdit(EntityDto input)
        {
            var contextImpact = await _contextImpactRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetContextImpactForEditOutput { ContextImpact = ObjectMapper.Map<CreateOrEditContextImpactDto>(contextImpact) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditContextImpactDto input)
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

        [AbpAuthorize(AppPermissions.Pages_ContextImpacts_Create)]
        protected virtual async Task Create(CreateOrEditContextImpactDto input)
        {
            var contextImpact = ObjectMapper.Map<ContextImpact>(input);


            if (AbpSession.TenantId != null)
            {
                contextImpact.TenantId = (int?)AbpSession.TenantId;
            }


            await _contextImpactRepository.InsertAsync(contextImpact);
        }

        [AbpAuthorize(AppPermissions.Pages_ContextImpacts_Edit)]
        protected virtual async Task Update(CreateOrEditContextImpactDto input)
        {
            var contextImpact = await _contextImpactRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, contextImpact);
        }

        [AbpAuthorize(AppPermissions.Pages_ContextImpacts_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _contextImpactRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetContextImpactsToExcel(GetAllContextImpactsForExcelInput input)
        {

            var filteredContextImpacts = _contextImpactRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.PositiveImapct.Contains(input.Filter) || e.NegativeImpact.Contains(input.Filter))
                        .WhereIf(input.MinContextIssueIdFilter != null, e => e.ContextIssueId >= input.MinContextIssueIdFilter)
                        .WhereIf(input.MaxContextIssueIdFilter != null, e => e.ContextIssueId <= input.MaxContextIssueIdFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.PositiveImapctFilter), e => e.PositiveImapct == input.PositiveImapctFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NegativeImpactFilter), e => e.NegativeImpact == input.NegativeImpactFilter);

            var query = (from o in filteredContextImpacts
                         select new GetContextImpactForViewDto()
                         {
                             ContextImpact = new ContextImpactDto
                             {
                                 ContextIssueId = o.ContextIssueId,
                                 PositiveImapct = o.PositiveImapct,
                                 NegativeImpact = o.NegativeImpact,
                                 Id = o.Id
                             }
                         });


            var contextImpactListDtos = await query.ToListAsync();

            return _contextImpactsExcelExporter.ExportToFile(contextImpactListDtos);
        }


    }
}