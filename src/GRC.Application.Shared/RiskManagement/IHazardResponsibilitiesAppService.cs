using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.RiskManagement
{
    public interface IHazardResponsibilitiesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetHazardResponsibilityForViewDto>> GetAll(GetAllHazardResponsibilitiesInput input);

        Task<GetHazardResponsibilityForViewDto> GetHazardResponsibilityForView(int id);

		Task<GetHazardResponsibilityForEditOutput> GetHazardResponsibilityForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditHazardResponsibilityDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetHazardResponsibilitiesToExcel(GetAllHazardResponsibilitiesForExcelInput input);

		
		Task<List<HazardResponsibilityRiskHazardLookupTableDto>> GetAllRiskHazardForTableDropdown();
		
		Task<List<HazardResponsibilityUserLookupTableDto>> GetAllUserForTableDropdown();
		
    }
}