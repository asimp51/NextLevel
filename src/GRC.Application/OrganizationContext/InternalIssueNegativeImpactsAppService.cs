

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
	[AbpAuthorize(AppPermissions.Pages_InternalIssueNegativeImpacts)]
    public class InternalIssueNegativeImpactsAppService : GRCAppServiceBase, IInternalIssueNegativeImpactsAppService
    {
		 private readonly IRepository<InternalIssueNegativeImpact> _internalIssueNegativeImpactRepository;
		 private readonly IInternalIssueNegativeImpactsExcelExporter _internalIssueNegativeImpactsExcelExporter;
		 

		  public InternalIssueNegativeImpactsAppService(IRepository<InternalIssueNegativeImpact> internalIssueNegativeImpactRepository, IInternalIssueNegativeImpactsExcelExporter internalIssueNegativeImpactsExcelExporter ) 
		  {
			_internalIssueNegativeImpactRepository = internalIssueNegativeImpactRepository;
			_internalIssueNegativeImpactsExcelExporter = internalIssueNegativeImpactsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetInternalIssueNegativeImpactForViewDto>> GetAll(GetAllInternalIssueNegativeImpactsInput input)
         {
			
			var filteredInternalIssueNegativeImpacts = _internalIssueNegativeImpactRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.NegativeImpact.Contains(input.Filter))
						.WhereIf(input.MinInternalIssueIdFilter != null, e => e.InternalIssueId >= input.MinInternalIssueIdFilter)
						.WhereIf(input.MaxInternalIssueIdFilter != null, e => e.InternalIssueId <= input.MaxInternalIssueIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.NegativeImpactFilter),  e => e.NegativeImpact == input.NegativeImpactFilter);

			var pagedAndFilteredInternalIssueNegativeImpacts = filteredInternalIssueNegativeImpacts
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var internalIssueNegativeImpacts = from o in pagedAndFilteredInternalIssueNegativeImpacts
                         select new GetInternalIssueNegativeImpactForViewDto() {
							InternalIssueNegativeImpact = new InternalIssueNegativeImpactDto
							{
                                InternalIssueId = o.InternalIssueId,
                                NegativeImpact = o.NegativeImpact,
                                Id = o.Id
							}
						};

            var totalCount = await filteredInternalIssueNegativeImpacts.CountAsync();

            return new PagedResultDto<GetInternalIssueNegativeImpactForViewDto>(
                totalCount,
                await internalIssueNegativeImpacts.ToListAsync()
            );
         }
		 
		 public async Task<GetInternalIssueNegativeImpactForViewDto> GetInternalIssueNegativeImpactForView(int id)
         {
            var internalIssueNegativeImpact = await _internalIssueNegativeImpactRepository.GetAsync(id);

            var output = new GetInternalIssueNegativeImpactForViewDto { InternalIssueNegativeImpact = ObjectMapper.Map<InternalIssueNegativeImpactDto>(internalIssueNegativeImpact) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_InternalIssueNegativeImpacts_Edit)]
		 public async Task<GetInternalIssueNegativeImpactForEditOutput> GetInternalIssueNegativeImpactForEdit(EntityDto input)
         {
            var internalIssueNegativeImpact = await _internalIssueNegativeImpactRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetInternalIssueNegativeImpactForEditOutput {InternalIssueNegativeImpact = ObjectMapper.Map<CreateOrEditInternalIssueNegativeImpactDto>(internalIssueNegativeImpact)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditInternalIssueNegativeImpactDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalIssueNegativeImpacts_Create)]
		 protected virtual async Task Create(CreateOrEditInternalIssueNegativeImpactDto input)
         {
            var internalIssueNegativeImpact = ObjectMapper.Map<InternalIssueNegativeImpact>(input);

			
			if (AbpSession.TenantId != null)
			{
				internalIssueNegativeImpact.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _internalIssueNegativeImpactRepository.InsertAsync(internalIssueNegativeImpact);
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalIssueNegativeImpacts_Edit)]
		 protected virtual async Task Update(CreateOrEditInternalIssueNegativeImpactDto input)
         {
            var internalIssueNegativeImpact = await _internalIssueNegativeImpactRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, internalIssueNegativeImpact);
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalIssueNegativeImpacts_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _internalIssueNegativeImpactRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetInternalIssueNegativeImpactsToExcel(GetAllInternalIssueNegativeImpactsForExcelInput input)
         {
			
			var filteredInternalIssueNegativeImpacts = _internalIssueNegativeImpactRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.NegativeImpact.Contains(input.Filter))
						.WhereIf(input.MinInternalIssueIdFilter != null, e => e.InternalIssueId >= input.MinInternalIssueIdFilter)
						.WhereIf(input.MaxInternalIssueIdFilter != null, e => e.InternalIssueId <= input.MaxInternalIssueIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.NegativeImpactFilter),  e => e.NegativeImpact == input.NegativeImpactFilter);

			var query = (from o in filteredInternalIssueNegativeImpacts
                         select new GetInternalIssueNegativeImpactForViewDto() { 
							InternalIssueNegativeImpact = new InternalIssueNegativeImpactDto
							{
                                InternalIssueId = o.InternalIssueId,
                                NegativeImpact = o.NegativeImpact,
                                Id = o.Id
							}
						 });


            var internalIssueNegativeImpactListDtos = await query.ToListAsync();

            return _internalIssueNegativeImpactsExcelExporter.ExportToFile(internalIssueNegativeImpactListDtos);
         }


    }
}