using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.WasteManagement.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.WasteManagement
{
    public interface ITblHSEAirEmissionUnitsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEAirEmissionUnitForViewDto>> GetAll(GetAllTblHSEAirEmissionUnitsInput input);

        Task<GetTblHSEAirEmissionUnitForViewDto> GetTblHSEAirEmissionUnitForView(int id);

		Task<GetTblHSEAirEmissionUnitForEditOutput> GetTblHSEAirEmissionUnitForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEAirEmissionUnitDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEAirEmissionUnitsToExcel(GetAllTblHSEAirEmissionUnitsForExcelInput input);

		
    }
}