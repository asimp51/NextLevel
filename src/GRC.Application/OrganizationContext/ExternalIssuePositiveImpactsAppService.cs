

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
	[AbpAuthorize(AppPermissions.Pages_ExternalIssuePositiveImpacts)]
    public class ExternalIssuePositiveImpactsAppService : GRCAppServiceBase, IExternalIssuePositiveImpactsAppService
    {
		 private readonly IRepository<ExternalIssuePositiveImpact> _externalIssuePositiveImpactRepository;
		 private readonly IExternalIssuePositiveImpactsExcelExporter _externalIssuePositiveImpactsExcelExporter;
		 

		  public ExternalIssuePositiveImpactsAppService(IRepository<ExternalIssuePositiveImpact> externalIssuePositiveImpactRepository, IExternalIssuePositiveImpactsExcelExporter externalIssuePositiveImpactsExcelExporter ) 
		  {
			_externalIssuePositiveImpactRepository = externalIssuePositiveImpactRepository;
			_externalIssuePositiveImpactsExcelExporter = externalIssuePositiveImpactsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetExternalIssuePositiveImpactForViewDto>> GetAll(GetAllExternalIssuePositiveImpactsInput input)
         {
			
			var filteredExternalIssuePositiveImpacts = _externalIssuePositiveImpactRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.PositiveImpact.Contains(input.Filter))
						.WhereIf(input.MinExternalIssueIdFilter != null, e => e.ExternalIssueId >= input.MinExternalIssueIdFilter)
						.WhereIf(input.MaxExternalIssueIdFilter != null, e => e.ExternalIssueId <= input.MaxExternalIssueIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.PositiveImpactFilter),  e => e.PositiveImpact == input.PositiveImpactFilter);

			var pagedAndFilteredExternalIssuePositiveImpacts = filteredExternalIssuePositiveImpacts
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var externalIssuePositiveImpacts = from o in pagedAndFilteredExternalIssuePositiveImpacts
                         select new GetExternalIssuePositiveImpactForViewDto() {
							ExternalIssuePositiveImpact = new ExternalIssuePositiveImpactDto
							{
                                ExternalIssueId = o.ExternalIssueId,
                                PositiveImpact = o.PositiveImpact,
                                Id = o.Id
							}
						};

            var totalCount = await filteredExternalIssuePositiveImpacts.CountAsync();

            return new PagedResultDto<GetExternalIssuePositiveImpactForViewDto>(
                totalCount,
                await externalIssuePositiveImpacts.ToListAsync()
            );
         }
		 
		 public async Task<GetExternalIssuePositiveImpactForViewDto> GetExternalIssuePositiveImpactForView(int id)
         {
            var externalIssuePositiveImpact = await _externalIssuePositiveImpactRepository.GetAsync(id);

            var output = new GetExternalIssuePositiveImpactForViewDto { ExternalIssuePositiveImpact = ObjectMapper.Map<ExternalIssuePositiveImpactDto>(externalIssuePositiveImpact) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ExternalIssuePositiveImpacts_Edit)]
		 public async Task<GetExternalIssuePositiveImpactForEditOutput> GetExternalIssuePositiveImpactForEdit(EntityDto input)
         {
            var externalIssuePositiveImpact = await _externalIssuePositiveImpactRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetExternalIssuePositiveImpactForEditOutput {ExternalIssuePositiveImpact = ObjectMapper.Map<CreateOrEditExternalIssuePositiveImpactDto>(externalIssuePositiveImpact)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditExternalIssuePositiveImpactDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_ExternalIssuePositiveImpacts_Create)]
		 protected virtual async Task Create(CreateOrEditExternalIssuePositiveImpactDto input)
         {
            var externalIssuePositiveImpact = ObjectMapper.Map<ExternalIssuePositiveImpact>(input);

			
			if (AbpSession.TenantId != null)
			{
				externalIssuePositiveImpact.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _externalIssuePositiveImpactRepository.InsertAsync(externalIssuePositiveImpact);
         }

		 [AbpAuthorize(AppPermissions.Pages_ExternalIssuePositiveImpacts_Edit)]
		 protected virtual async Task Update(CreateOrEditExternalIssuePositiveImpactDto input)
         {
            var externalIssuePositiveImpact = await _externalIssuePositiveImpactRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, externalIssuePositiveImpact);
         }

		 [AbpAuthorize(AppPermissions.Pages_ExternalIssuePositiveImpacts_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _externalIssuePositiveImpactRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetExternalIssuePositiveImpactsToExcel(GetAllExternalIssuePositiveImpactsForExcelInput input)
         {
			
			var filteredExternalIssuePositiveImpacts = _externalIssuePositiveImpactRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.PositiveImpact.Contains(input.Filter))
						.WhereIf(input.MinExternalIssueIdFilter != null, e => e.ExternalIssueId >= input.MinExternalIssueIdFilter)
						.WhereIf(input.MaxExternalIssueIdFilter != null, e => e.ExternalIssueId <= input.MaxExternalIssueIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.PositiveImpactFilter),  e => e.PositiveImpact == input.PositiveImpactFilter);

			var query = (from o in filteredExternalIssuePositiveImpacts
                         select new GetExternalIssuePositiveImpactForViewDto() { 
							ExternalIssuePositiveImpact = new ExternalIssuePositiveImpactDto
							{
                                ExternalIssueId = o.ExternalIssueId,
                                PositiveImpact = o.PositiveImpact,
                                Id = o.Id
							}
						 });


            var externalIssuePositiveImpactListDtos = await query.ToListAsync();

            return _externalIssuePositiveImpactsExcelExporter.ExportToFile(externalIssuePositiveImpactListDtos);
         }


    }
}