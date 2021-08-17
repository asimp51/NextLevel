using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.RiskManagement
{
    public interface IRiskMitigationsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetRiskMitigationForViewDto>> GetAll(GetAllRiskMitigationsInput input);

        Task<GetRiskMitigationForViewDto> GetRiskMitigationForView(int id);

		Task<GetRiskMitigationForEditOutput> GetRiskMitigationForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditRiskMitigationDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetRiskMitigationsToExcel(GetAllRiskMitigationsForExcelInput input);

		
		Task<List<RiskMitigationRiskHazardLookupTableDto>> GetAllRiskHazardForTableDropdown();
		
    }
}