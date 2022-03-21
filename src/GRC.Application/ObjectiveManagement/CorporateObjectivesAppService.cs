

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.ObjectiveManagement.Exporting;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.ObjectiveManagement
{
	[AbpAuthorize(AppPermissions.Pages_CorporateObjectives)]
    public class CorporateObjectivesAppService : GRCAppServiceBase, ICorporateObjectivesAppService
    {
		 private readonly IRepository<CorporateObjective> _corporateObjectiveRepository;
		 private readonly ICorporateObjectivesExcelExporter _corporateObjectivesExcelExporter;
		 

		  public CorporateObjectivesAppService(IRepository<CorporateObjective> corporateObjectiveRepository, ICorporateObjectivesExcelExporter corporateObjectivesExcelExporter ) 
		  {
			_corporateObjectiveRepository = corporateObjectiveRepository;
			_corporateObjectivesExcelExporter = corporateObjectivesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetCorporateObjectiveForViewDto>> GetAll(GetAllCorporateObjectivesInput input)
         {
			
			var filteredCorporateObjectives = _corporateObjectiveRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Objective.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ObjectiveFilter),  e => e.Objective == input.ObjectiveFilter);

			var pagedAndFilteredCorporateObjectives = filteredCorporateObjectives
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var corporateObjectives = from o in pagedAndFilteredCorporateObjectives
                         select new GetCorporateObjectiveForViewDto() {
							CorporateObjective = new CorporateObjectiveDto
							{
                                Objective = o.Objective,
                                Id = o.Id
							}
						};

            var totalCount = await filteredCorporateObjectives.CountAsync();

            return new PagedResultDto<GetCorporateObjectiveForViewDto>(
                totalCount,
                await corporateObjectives.ToListAsync()
            );
         }
		 
		 public async Task<GetCorporateObjectiveForViewDto> GetCorporateObjectiveForView(int id)
         {
            var corporateObjective = await _corporateObjectiveRepository.GetAsync(id);

            var output = new GetCorporateObjectiveForViewDto { CorporateObjective = ObjectMapper.Map<CorporateObjectiveDto>(corporateObjective) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_CorporateObjectives_Edit)]
		 public async Task<GetCorporateObjectiveForEditOutput> GetCorporateObjectiveForEdit(EntityDto input)
         {
            var corporateObjective = await _corporateObjectiveRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetCorporateObjectiveForEditOutput {CorporateObjective = ObjectMapper.Map<CreateOrEditCorporateObjectiveDto>(corporateObjective)};
			
            return output;
         }

		 public async Task CreateOrEdit(List<CreateOrEditCorporateObjectiveDto> input)
         {
			//         if(input.Id == null){
			//	await Create(input);
			//}
			//else{
			//	await Update(input);
			//}
			var corporateObjective = ObjectMapper.Map< List<CorporateObjective>>(input);

			foreach (var itm in corporateObjective)
			{
				if (AbpSession.TenantId != null)
				{
					itm.TenantId = (int?)AbpSession.TenantId;
				}


				await _corporateObjectiveRepository.InsertOrUpdateAsync(itm);
			}
		}

		 [AbpAuthorize(AppPermissions.Pages_CorporateObjectives_Create)]
		 protected virtual async Task Create(CreateOrEditCorporateObjectiveDto input)
         {
            var corporateObjective = ObjectMapper.Map<CorporateObjective>(input);

			
			if (AbpSession.TenantId != null)
			{
				corporateObjective.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _corporateObjectiveRepository.InsertAsync(corporateObjective);
         }

		 [AbpAuthorize(AppPermissions.Pages_CorporateObjectives_Edit)]
		 protected virtual async Task Update(CreateOrEditCorporateObjectiveDto input)
         {
            var corporateObjective = await _corporateObjectiveRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, corporateObjective);
         }

		 [AbpAuthorize(AppPermissions.Pages_CorporateObjectives_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _corporateObjectiveRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetCorporateObjectivesToExcel(GetAllCorporateObjectivesForExcelInput input)
         {
			
			var filteredCorporateObjectives = _corporateObjectiveRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Objective.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ObjectiveFilter),  e => e.Objective == input.ObjectiveFilter);

			var query = (from o in filteredCorporateObjectives
                         select new GetCorporateObjectiveForViewDto() { 
							CorporateObjective = new CorporateObjectiveDto
							{
                                Objective = o.Objective,
                                Id = o.Id
							}
						 });


            var corporateObjectiveListDtos = await query.ToListAsync();

            return _corporateObjectivesExcelExporter.ExportToFile(corporateObjectiveListDtos);
         }


    }
}