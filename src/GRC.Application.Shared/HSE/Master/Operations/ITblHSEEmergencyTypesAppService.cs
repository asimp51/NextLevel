using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.Operations
{
    public interface ITblHSEEmergencyTypesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEEmergencyTypeForViewDto>> GetAll(GetAllTblHSEEmergencyTypesInput input);

        Task<GetTblHSEEmergencyTypeForViewDto> GetTblHSEEmergencyTypeForView(int id);

		Task<GetTblHSEEmergencyTypeForEditOutput> GetTblHSEEmergencyTypeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEEmergencyTypeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEEmergencyTypesToExcel(GetAllTblHSEEmergencyTypesForExcelInput input);

		
    }
}