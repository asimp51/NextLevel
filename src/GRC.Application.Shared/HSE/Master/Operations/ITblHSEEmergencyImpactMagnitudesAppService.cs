using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.Operations
{
    public interface ITblHSEEmergencyImpactMagnitudesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEEmergencyImpactMagnitudeForViewDto>> GetAll(GetAllTblHSEEmergencyImpactMagnitudesInput input);

        Task<GetTblHSEEmergencyImpactMagnitudeForViewDto> GetTblHSEEmergencyImpactMagnitudeForView(int id);

		Task<GetTblHSEEmergencyImpactMagnitudeForEditOutput> GetTblHSEEmergencyImpactMagnitudeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEEmergencyImpactMagnitudeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEEmergencyImpactMagnitudesToExcel(GetAllTblHSEEmergencyImpactMagnitudesForExcelInput input);

		
    }
}