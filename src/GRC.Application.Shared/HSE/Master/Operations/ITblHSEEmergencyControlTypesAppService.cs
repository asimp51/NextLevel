using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.Operations
{
    public interface ITblHSEEmergencyControlTypesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEEmergencyControlTypeForViewDto>> GetAll(GetAllTblHSEEmergencyControlTypesInput input);

        Task<GetTblHSEEmergencyControlTypeForViewDto> GetTblHSEEmergencyControlTypeForView(int id);

		Task<GetTblHSEEmergencyControlTypeForEditOutput> GetTblHSEEmergencyControlTypeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEEmergencyControlTypeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEEmergencyControlTypesToExcel(GetAllTblHSEEmergencyControlTypesForExcelInput input);

		
    }
}