using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;


namespace GRC.Inspection
{
    public interface IInjuryNaturesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetInjuryNatureForViewDto>> GetAll(GetAllInjuryNaturesInput input);

        Task<GetInjuryNatureForViewDto> GetInjuryNatureForView(int id);

		Task<GetInjuryNatureForEditOutput> GetInjuryNatureForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditInjuryNatureDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetInjuryNaturesToExcel(GetAllInjuryNaturesForExcelInput input);

		
    }
}