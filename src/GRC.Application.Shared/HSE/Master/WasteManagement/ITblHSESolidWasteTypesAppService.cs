using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.WasteManagement.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.WasteManagement
{
    public interface ITblHSESolidWasteTypesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSESolidWasteTypeForViewDto>> GetAll(GetAllTblHSESolidWasteTypesInput input);

        Task<GetTblHSESolidWasteTypeForViewDto> GetTblHSESolidWasteTypeForView(int id);

		Task<GetTblHSESolidWasteTypeForEditOutput> GetTblHSESolidWasteTypeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSESolidWasteTypeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSESolidWasteTypesToExcel(GetAllTblHSESolidWasteTypesForExcelInput input);

		
    }
}