using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.WasteManagement.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.WasteManagement
{
    public interface ITblHSEAirEmissionAdditionalControlsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEAirEmissionAdditionalControlForViewDto>> GetAll(GetAllTblHSEAirEmissionAdditionalControlsInput input);

        Task<GetTblHSEAirEmissionAdditionalControlForViewDto> GetTblHSEAirEmissionAdditionalControlForView(int id);

		Task<GetTblHSEAirEmissionAdditionalControlForEditOutput> GetTblHSEAirEmissionAdditionalControlForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEAirEmissionAdditionalControlDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEAirEmissionAdditionalControlsToExcel(GetAllTblHSEAirEmissionAdditionalControlsForExcelInput input);

		
    }
}