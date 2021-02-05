using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.ObjectiveManagement
{
    public interface IObjectiveResponsibilitiesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetObjectiveResponsibilityForViewDto>> GetAll(GetAllObjectiveResponsibilitiesInput input);

        Task<GetObjectiveResponsibilityForViewDto> GetObjectiveResponsibilityForView(int id);

		Task<GetObjectiveResponsibilityForEditOutput> GetObjectiveResponsibilityForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditObjectiveResponsibilityDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetObjectiveResponsibilitiesToExcel(GetAllObjectiveResponsibilitiesForExcelInput input);

		
		Task<List<ObjectiveResponsibilityObjectiveLookupTableDto>> GetAllObjectiveForTableDropdown();
		
		Task<PagedResultDto<ObjectiveResponsibilityUserLookupTableDto>> GetAllUserForLookupTable(GetAllForLookupTableInput input);
		
    }
}