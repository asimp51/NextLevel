using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.Inspection
{
    public interface ISuggestedChangesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetSuggestedChangeForViewDto>> GetAll(GetAllSuggestedChangesInput input);

        Task<GetSuggestedChangeForViewDto> GetSuggestedChangeForView(int id);

		Task<GetSuggestedChangeForEditOutput> GetSuggestedChangeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditSuggestedChangeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetSuggestedChangesToExcel(GetAllSuggestedChangesForExcelInput input);

		
		Task<List<SuggestedChangeIncidentLookupTableDto>> GetAllIncidentForTableDropdown();
		
    }
}