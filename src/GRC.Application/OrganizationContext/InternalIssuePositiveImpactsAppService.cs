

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
	[AbpAuthorize(AppPermissions.Pages_InternalIssuePositiveImpacts)]
    public class InternalIssuePositiveImpactsAppService : GRCAppServiceBase, IInternalIssuePositiveImpactsAppService
    {
		 private readonly IRepository<InternalIssuePositiveImpact> _internalIssuePositiveImpactRepository;
		 private readonly IInternalIssuePositiveImpactsExcelExporter _internalIssuePositiveImpactsExcelExporter;
		 

		  public InternalIssuePositiveImpactsAppService(IRepository<InternalIssuePositiveImpact> internalIssuePositiveImpactRepository, IInternalIssuePositiveImpactsExcelExporter internalIssuePositiveImpactsExcelExporter ) 
		  {
			_internalIssuePositiveImpactRepository = internalIssuePositiveImpactRepository;
			_internalIssuePositiveImpactsExcelExporter = internalIssuePositiveImpactsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetInternalIssuePositiveImpactForViewDto>> GetAll(GetAllInternalIssuePositiveImpactsInput input)
         {
			
			var filteredInternalIssuePositiveImpacts = _internalIssuePositiveImpactRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.PositiveImpact.Contains(input.Filter))
						.WhereIf(input.MinInternalIssueIdFilter != null, e => e.InternalIssueId >= input.MinInternalIssueIdFilter)
						.WhereIf(input.MaxInternalIssueIdFilter != null, e => e.InternalIssueId <= input.MaxInternalIssueIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.PositiveImpactFilter),  e => e.PositiveImpact == input.PositiveImpactFilter);

			var pagedAndFilteredInternalIssuePositiveImpacts = filteredInternalIssuePositiveImpacts
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var internalIssuePositiveImpacts = from o in pagedAndFilteredInternalIssuePositiveImpacts
                         select new GetInternalIssuePositiveImpactForViewDto() {
							InternalIssuePositiveImpact = new InternalIssuePositiveImpactDto
							{
                                InternalIssueId = o.InternalIssueId,
                                PositiveImpact = o.PositiveImpact,
                                Id = o.Id
							}
						};

            var totalCount = await filteredInternalIssuePositiveImpacts.CountAsync();

            return new PagedResultDto<GetInternalIssuePositiveImpactForViewDto>(
                totalCount,
                await internalIssuePositiveImpacts.ToListAsync()
            );
         }
		 
		 public async Task<GetInternalIssuePositiveImpactForViewDto> GetInternalIssuePositiveImpactForView(int id)
         {
            var internalIssuePositiveImpact = await _internalIssuePositiveImpactRepository.GetAsync(id);

            var output = new GetInternalIssuePositiveImpactForViewDto { InternalIssuePositiveImpact = ObjectMapper.Map<InternalIssuePositiveImpactDto>(internalIssuePositiveImpact) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_InternalIssuePositiveImpacts_Edit)]
		 public async Task<GetInternalIssuePositiveImpactForEditOutput> GetInternalIssuePositiveImpactForEdit(EntityDto input)
         {
            var internalIssuePositiveImpact = await _internalIssuePositiveImpactRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetInternalIssuePositiveImpactForEditOutput {InternalIssuePositiveImpact = ObjectMapper.Map<CreateOrEditInternalIssuePositiveImpactDto>(internalIssuePositiveImpact)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditInternalIssuePositiveImpactDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalIssuePositiveImpacts_Create)]
		 protected virtual async Task Create(CreateOrEditInternalIssuePositiveImpactDto input)
         {
            var internalIssuePositiveImpact = ObjectMapper.Map<InternalIssuePositiveImpact>(input);

			
			if (AbpSession.TenantId != null)
			{
				internalIssuePositiveImpact.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _internalIssuePositiveImpactRepository.InsertAsync(internalIssuePositiveImpact);
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalIssuePositiveImpacts_Edit)]
		 protected virtual async Task Update(CreateOrEditInternalIssuePositiveImpactDto input)
         {
            var internalIssuePositiveImpact = await _internalIssuePositiveImpactRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, internalIssuePositiveImpact);
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalIssuePositiveImpacts_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _internalIssuePositiveImpactRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetInternalIssuePositiveImpactsToExcel(GetAllInternalIssuePositiveImpactsForExcelInput input)
         {
			
			var filteredInternalIssuePositiveImpacts = _internalIssuePositiveImpactRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.PositiveImpact.Contains(input.Filter))
						.WhereIf(input.MinInternalIssueIdFilter != null, e => e.InternalIssueId >= input.MinInternalIssueIdFilter)
						.WhereIf(input.MaxInternalIssueIdFilter != null, e => e.InternalIssueId <= input.MaxInternalIssueIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.PositiveImpactFilter),  e => e.PositiveImpact == input.PositiveImpactFilter);

			var query = (from o in filteredInternalIssuePositiveImpacts
                         select new GetInternalIssuePositiveImpactForViewDto() { 
							InternalIssuePositiveImpact = new InternalIssuePositiveImpactDto
							{
                                InternalIssueId = o.InternalIssueId,
                                PositiveImpact = o.PositiveImpact,
                                Id = o.Id
							}
						 });


            var internalIssuePositiveImpactListDtos = await query.ToListAsync();

            return _internalIssuePositiveImpactsExcelExporter.ExportToFile(internalIssuePositiveImpactListDtos);
         }


    }
}