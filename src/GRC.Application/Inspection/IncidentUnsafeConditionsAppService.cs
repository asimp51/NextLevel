

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Inspection.Exporting;
using GRC.Inspection.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.Inspection
{
	[AbpAuthorize(AppPermissions.Pages_IncidentUnsafeConditions)]
    public class IncidentUnsafeConditionsAppService : GRCAppServiceBase, IIncidentUnsafeConditionsAppService
    {
		 private readonly IRepository<IncidentUnsafeCondition> _incidentUnsafeConditionRepository;
		 private readonly IIncidentUnsafeConditionsExcelExporter _incidentUnsafeConditionsExcelExporter;
		 

		  public IncidentUnsafeConditionsAppService(IRepository<IncidentUnsafeCondition> incidentUnsafeConditionRepository, IIncidentUnsafeConditionsExcelExporter incidentUnsafeConditionsExcelExporter ) 
		  {
			_incidentUnsafeConditionRepository = incidentUnsafeConditionRepository;
			_incidentUnsafeConditionsExcelExporter = incidentUnsafeConditionsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetIncidentUnsafeConditionForViewDto>> GetAll(GetAllIncidentUnsafeConditionsInput input)
         {
			
			var filteredIncidentUnsafeConditions = _incidentUnsafeConditionRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter);

			var pagedAndFilteredIncidentUnsafeConditions = filteredIncidentUnsafeConditions
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidentUnsafeConditions = from o in pagedAndFilteredIncidentUnsafeConditions
                         select new GetIncidentUnsafeConditionForViewDto() {
							IncidentUnsafeCondition = new IncidentUnsafeConditionDto
							{
                                Name = o.Name,
                                Id = o.Id
							}
						};

            var totalCount = await filteredIncidentUnsafeConditions.CountAsync();

            return new PagedResultDto<GetIncidentUnsafeConditionForViewDto>(
                totalCount,
                await incidentUnsafeConditions.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentUnsafeConditionForViewDto> GetIncidentUnsafeConditionForView(int id)
         {
            var incidentUnsafeCondition = await _incidentUnsafeConditionRepository.GetAsync(id);

            var output = new GetIncidentUnsafeConditionForViewDto { IncidentUnsafeCondition = ObjectMapper.Map<IncidentUnsafeConditionDto>(incidentUnsafeCondition) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_IncidentUnsafeConditions_Edit)]
		 public async Task<GetIncidentUnsafeConditionForEditOutput> GetIncidentUnsafeConditionForEdit(EntityDto input)
         {
            var incidentUnsafeCondition = await _incidentUnsafeConditionRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidentUnsafeConditionForEditOutput {IncidentUnsafeCondition = ObjectMapper.Map<CreateOrEditIncidentUnsafeConditionDto>(incidentUnsafeCondition)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentUnsafeConditionDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentUnsafeConditions_Create)]
		 protected virtual async Task Create(CreateOrEditIncidentUnsafeConditionDto input)
         {
            var incidentUnsafeCondition = ObjectMapper.Map<IncidentUnsafeCondition>(input);

			
			if (AbpSession.TenantId != null)
			{
				incidentUnsafeCondition.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidentUnsafeConditionRepository.InsertAsync(incidentUnsafeCondition);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentUnsafeConditions_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidentUnsafeConditionDto input)
         {
            var incidentUnsafeCondition = await _incidentUnsafeConditionRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidentUnsafeCondition);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentUnsafeConditions_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidentUnsafeConditionRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidentUnsafeConditionsToExcel(GetAllIncidentUnsafeConditionsForExcelInput input)
         {
			
			var filteredIncidentUnsafeConditions = _incidentUnsafeConditionRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter);

			var query = (from o in filteredIncidentUnsafeConditions
                         select new GetIncidentUnsafeConditionForViewDto() { 
							IncidentUnsafeCondition = new IncidentUnsafeConditionDto
							{
                                Name = o.Name,
                                Id = o.Id
							}
						 });


            var incidentUnsafeConditionListDtos = await query.ToListAsync();

            return _incidentUnsafeConditionsExcelExporter.ExportToFile(incidentUnsafeConditionListDtos);
         }


    }
}