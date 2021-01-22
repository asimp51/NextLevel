using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.WasteManagement.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.WasteManagement
{
    public interface ITblHSEWaterWasteCompositionsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEWaterWasteCompositionForViewDto>> GetAll(GetAllTblHSEWaterWasteCompositionsInput input);

        Task<GetTblHSEWaterWasteCompositionForViewDto> GetTblHSEWaterWasteCompositionForView(int id);

		Task<GetTblHSEWaterWasteCompositionForEditOutput> GetTblHSEWaterWasteCompositionForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEWaterWasteCompositionDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEWaterWasteCompositionsToExcel(GetAllTblHSEWaterWasteCompositionsForExcelInput input);

		
    }
}