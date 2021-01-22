using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.WasteManagement.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.WasteManagement
{
    public interface ITblHSESolidWasteUnitsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSESolidWasteUnitForViewDto>> GetAll(GetAllTblHSESolidWasteUnitsInput input);

        Task<GetTblHSESolidWasteUnitForViewDto> GetTblHSESolidWasteUnitForView(int id);

		Task<GetTblHSESolidWasteUnitForEditOutput> GetTblHSESolidWasteUnitForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSESolidWasteUnitDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSESolidWasteUnitsToExcel(GetAllTblHSESolidWasteUnitsForExcelInput input);

		
    }
}