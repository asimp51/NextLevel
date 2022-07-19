using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.RiskManagement
{
    public interface IRiskActivitiesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetRiskActivityForViewDto>> GetAll(GetAllRiskActivitiesInput input);

        Task<GetRiskActivityForViewDto> GetRiskActivityForView(int id);

		Task<GetRiskActivityForViewDto> GetRiskActivity(int? id);

		Task<GetRiskActivityForEditOutput> GetRiskActivityForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditRiskActivityDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetRiskActivitiesToExcel(GetAllRiskActivitiesForExcelInput input);

		
		Task<List<RiskActivityRiskLookupTableDto>> GetAllRiskForTableDropdown();
		
    }
}