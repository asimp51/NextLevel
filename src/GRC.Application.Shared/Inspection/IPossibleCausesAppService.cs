using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;


namespace GRC.Inspection
{
    public interface IPossibleCausesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetPossibleCauseForViewDto>> GetAll(GetAllPossibleCausesInput input);

        Task<GetPossibleCauseForViewDto> GetPossibleCauseForView(int id);

		Task<GetPossibleCauseForEditOutput> GetPossibleCauseForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditPossibleCauseDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetPossibleCausesToExcel(GetAllPossibleCausesForExcelInput input);

		
    }
}