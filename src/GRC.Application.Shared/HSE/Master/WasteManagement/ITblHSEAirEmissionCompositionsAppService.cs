using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.WasteManagement.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.WasteManagement
{
    public interface ITblHSEAirEmissionCompositionsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEAirEmissionCompositionForViewDto>> GetAll(GetAllTblHSEAirEmissionCompositionsInput input);

        Task<GetTblHSEAirEmissionCompositionForViewDto> GetTblHSEAirEmissionCompositionForView(int id);

		Task<GetTblHSEAirEmissionCompositionForEditOutput> GetTblHSEAirEmissionCompositionForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEAirEmissionCompositionDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEAirEmissionCompositionsToExcel(GetAllTblHSEAirEmissionCompositionsForExcelInput input);

		
    }
}