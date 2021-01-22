using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.HSE.Master.Operations
{
    public interface ITblHSEEmergencyResponseTeamsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEEmergencyResponseTeamForViewDto>> GetAll(GetAllTblHSEEmergencyResponseTeamsInput input);

        Task<GetTblHSEEmergencyResponseTeamForViewDto> GetTblHSEEmergencyResponseTeamForView(int id);

		Task<GetTblHSEEmergencyResponseTeamForEditOutput> GetTblHSEEmergencyResponseTeamForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEEmergencyResponseTeamDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEEmergencyResponseTeamsToExcel(GetAllTblHSEEmergencyResponseTeamsForExcelInput input);

		
		Task<List<TblHSEEmergencyResponseTeamTblHSEEmergencyTypeLookupTableDto>> GetAllTblHSEEmergencyTypeForTableDropdown();
		
    }
}