using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.WasteManagement.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.WasteManagement
{
    public interface ITblHSEWaterWasteUnitsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEWaterWasteUnitForViewDto>> GetAll(GetAllTblHSEWaterWasteUnitsInput input);

        Task<GetTblHSEWaterWasteUnitForViewDto> GetTblHSEWaterWasteUnitForView(int id);

		Task<GetTblHSEWaterWasteUnitForEditOutput> GetTblHSEWaterWasteUnitForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEWaterWasteUnitDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEWaterWasteUnitsToExcel(GetAllTblHSEWaterWasteUnitsForExcelInput input);

		
    }
}