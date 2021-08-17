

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

namespace GRC.RiskManagement
{
	[AbpAuthorize(AppPermissions.Pages_RiskImpacts)]
    public class RiskImpactsAppService : GRCAppServiceBase, IRiskImpactsAppService
    {
		 private readonly IRepository<RiskImpact> _riskImpactRepository;
		 private readonly IRiskImpactsExcelExporter _riskImpactsExcelExporter;
		 

		  public RiskImpactsAppService(IRepository<RiskImpact> riskImpactRepository, IRiskImpactsExcelExporter riskImpactsExcelExporter ) 
		  {
			_riskImpactRepository = riskImpactRepository;
			_riskImpactsExcelExporter = riskImpactsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetRiskImpactForViewDto>> GetAll(GetAllRiskImpactsInput input)
         {
			
			var filteredRiskImpacts = _riskImpactRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter),  e => e.Title == input.TitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var pagedAndFilteredRiskImpacts = filteredRiskImpacts
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var riskImpacts = from o in pagedAndFilteredRiskImpacts
                         select new GetRiskImpactForViewDto() {
							RiskImpact = new RiskImpactDto
							{
                                Title = o.Title,
                                Description = o.Description,
                                Id = o.Id
							}
						};

            var totalCount = await filteredRiskImpacts.CountAsync();

            return new PagedResultDto<GetRiskImpactForViewDto>(
                totalCount,
                await riskImpacts.ToListAsync()
            );
         }
		 
		 public async Task<GetRiskImpactForViewDto> GetRiskImpactForView(int id)
         {
            var riskImpact = await _riskImpactRepository.GetAsync(id);

            var output = new GetRiskImpactForViewDto { RiskImpact = ObjectMapper.Map<RiskImpactDto>(riskImpact) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_RiskImpacts_Edit)]
		 public async Task<GetRiskImpactForEditOutput> GetRiskImpactForEdit(EntityDto input)
         {
            var riskImpact = await _riskImpactRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetRiskImpactForEditOutput {RiskImpact = ObjectMapper.Map<CreateOrEditRiskImpactDto>(riskImpact)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditRiskImpactDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_RiskImpacts_Create)]
		 protected virtual async Task Create(CreateOrEditRiskImpactDto input)
         {
            var riskImpact = ObjectMapper.Map<RiskImpact>(input);

			
			if (AbpSession.TenantId != null)
			{
				riskImpact.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _riskImpactRepository.InsertAsync(riskImpact);
         }

		 [AbpAuthorize(AppPermissions.Pages_RiskImpacts_Edit)]
		 protected virtual async Task Update(CreateOrEditRiskImpactDto input)
         {
            var riskImpact = await _riskImpactRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, riskImpact);
         }

		 [AbpAuthorize(AppPermissions.Pages_RiskImpacts_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _riskImpactRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetRiskImpactsToExcel(GetAllRiskImpactsForExcelInput input)
         {
			
			var filteredRiskImpacts = _riskImpactRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter),  e => e.Title == input.TitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var query = (from o in filteredRiskImpacts
                         select new GetRiskImpactForViewDto() { 
							RiskImpact = new RiskImpactDto
							{
                                Title = o.Title,
                                Description = o.Description,
                                Id = o.Id
							}
						 });


            var riskImpactListDtos = await query.ToListAsync();

            return _riskImpactsExcelExporter.ExportToFile(riskImpactListDtos);
         }


    }
}