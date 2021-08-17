using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;


namespace GRC.RiskManagement
{
    public interface ILegendKeysAppService : IApplicationService 
    {
        Task<PagedResultDto<GetLegendKeyForViewDto>> GetAll(GetAllLegendKeysInput input);

        Task<GetLegendKeyForViewDto> GetLegendKeyForView(int id);

		Task<GetLegendKeyForEditOutput> GetLegendKeyForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditLegendKeyDto input);
        Task Update(CreateOrEditLegendKeyDto input);


        Task Delete(EntityDto input);

		Task<FileDto> GetLegendKeysToExcel(GetAllLegendKeysForExcelInput input);

		
    }
}