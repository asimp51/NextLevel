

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
	[AbpAuthorize(AppPermissions.Pages_ExternalIssueNegativeImpacts)]
    public class ExternalIssueNegativeImpactsAppService : GRCAppServiceBase, IExternalIssueNegativeImpactsAppService
    {
		 private readonly IRepository<ExternalIssueNegativeImpact> _externalIssueNegativeImpactRepository;
		 private readonly IExternalIssueNegativeImpactsExcelExporter _externalIssueNegativeImpactsExcelExporter;
		 

		  public ExternalIssueNegativeImpactsAppService(IRepository<ExternalIssueNegativeImpact> externalIssueNegativeImpactRepository, IExternalIssueNegativeImpactsExcelExporter externalIssueNegativeImpactsExcelExporter ) 
		  {
			_externalIssueNegativeImpactRepository = externalIssueNegativeImpactRepository;
			_externalIssueNegativeImpactsExcelExporter = externalIssueNegativeImpactsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetExternalIssueNegativeImpactForViewDto>> GetAll(GetAllExternalIssueNegativeImpactsInput input)
         {
			
			var filteredExternalIssueNegativeImpacts = _externalIssueNegativeImpactRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.NegativeImpact.Contains(input.Filter))
						.WhereIf(input.MinExternalIssueIdFilter != null, e => e.ExternalIssueId >= input.MinExternalIssueIdFilter)
						.WhereIf(input.MaxExternalIssueIdFilter != null, e => e.ExternalIssueId <= input.MaxExternalIssueIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.NegativeImpactFilter),  e => e.NegativeImpact == input.NegativeImpactFilter);

			var pagedAndFilteredExternalIssueNegativeImpacts = filteredExternalIssueNegativeImpacts
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var externalIssueNegativeImpacts = from o in pagedAndFilteredExternalIssueNegativeImpacts
                         select new GetExternalIssueNegativeImpactForViewDto() {
							ExternalIssueNegativeImpact = new ExternalIssueNegativeImpactDto
							{
                                ExternalIssueId = o.ExternalIssueId,
                                NegativeImpact = o.NegativeImpact,
                                Id = o.Id
							}
						};

            var totalCount = await filteredExternalIssueNegativeImpacts.CountAsync();

            return new PagedResultDto<GetExternalIssueNegativeImpactForViewDto>(
                totalCount,
                await externalIssueNegativeImpacts.ToListAsync()
            );
         }
		 
		 public async Task<GetExternalIssueNegativeImpactForViewDto> GetExternalIssueNegativeImpactForView(int id)
         {
            var externalIssueNegativeImpact = await _externalIssueNegativeImpactRepository.GetAsync(id);

            var output = new GetExternalIssueNegativeImpactForViewDto { ExternalIssueNegativeImpact = ObjectMapper.Map<ExternalIssueNegativeImpactDto>(externalIssueNegativeImpact) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ExternalIssueNegativeImpacts_Edit)]
		 public async Task<GetExternalIssueNegativeImpactForEditOutput> GetExternalIssueNegativeImpactForEdit(EntityDto input)
         {
            var externalIssueNegativeImpact = await _externalIssueNegativeImpactRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetExternalIssueNegativeImpactForEditOutput {ExternalIssueNegativeImpact = ObjectMapper.Map<CreateOrEditExternalIssueNegativeImpactDto>(externalIssueNegativeImpact)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditExternalIssueNegativeImpactDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_ExternalIssueNegativeImpacts_Create)]
		 protected virtual async Task Create(CreateOrEditExternalIssueNegativeImpactDto input)
         {
            var externalIssueNegativeImpact = ObjectMapper.Map<ExternalIssueNegativeImpact>(input);

			
			if (AbpSession.TenantId != null)
			{
				externalIssueNegativeImpact.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _externalIssueNegativeImpactRepository.InsertAsync(externalIssueNegativeImpact);
         }

		 [AbpAuthorize(AppPermissions.Pages_ExternalIssueNegativeImpacts_Edit)]
		 protected virtual async Task Update(CreateOrEditExternalIssueNegativeImpactDto input)
         {
            var externalIssueNegativeImpact = await _externalIssueNegativeImpactRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, externalIssueNegativeImpact);
         }

		 [AbpAuthorize(AppPermissions.Pages_ExternalIssueNegativeImpacts_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _externalIssueNegativeImpactRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetExternalIssueNegativeImpactsToExcel(GetAllExternalIssueNegativeImpactsForExcelInput input)
         {
			
			var filteredExternalIssueNegativeImpacts = _externalIssueNegativeImpactRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.NegativeImpact.Contains(input.Filter))
						.WhereIf(input.MinExternalIssueIdFilter != null, e => e.ExternalIssueId >= input.MinExternalIssueIdFilter)
						.WhereIf(input.MaxExternalIssueIdFilter != null, e => e.ExternalIssueId <= input.MaxExternalIssueIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.NegativeImpactFilter),  e => e.NegativeImpact == input.NegativeImpactFilter);

			var query = (from o in filteredExternalIssueNegativeImpacts
                         select new GetExternalIssueNegativeImpactForViewDto() { 
							ExternalIssueNegativeImpact = new ExternalIssueNegativeImpactDto
							{
                                ExternalIssueId = o.ExternalIssueId,
                                NegativeImpact = o.NegativeImpact,
                                Id = o.Id
							}
						 });


            var externalIssueNegativeImpactListDtos = await query.ToListAsync();

            return _externalIssueNegativeImpactsExcelExporter.ExportToFile(externalIssueNegativeImpactListDtos);
         }


    }
}