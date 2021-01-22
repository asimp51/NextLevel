using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.WasteManagement.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.WasteManagement
{
    public interface ITblHSEWaterWasteAdditionalControlsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEWaterWasteAdditionalControlForViewDto>> GetAll(GetAllTblHSEWaterWasteAdditionalControlsInput input);

        Task<GetTblHSEWaterWasteAdditionalControlForViewDto> GetTblHSEWaterWasteAdditionalControlForView(int id);

		Task<GetTblHSEWaterWasteAdditionalControlForEditOutput> GetTblHSEWaterWasteAdditionalControlForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEWaterWasteAdditionalControlDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEWaterWasteAdditionalControlsToExcel(GetAllTblHSEWaterWasteAdditionalControlsForExcelInput input);

		
    }
}