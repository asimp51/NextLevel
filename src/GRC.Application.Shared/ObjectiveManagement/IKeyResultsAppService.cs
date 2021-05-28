using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.ObjectiveManagement
{
    public interface IKeyResultsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetKeyResultForViewDto>> GetAll(GetAllKeyResultsInput input);

        Task<GetKeyResultForViewDto> GetKeyResultForView(int id);

		Task<GetKeyResultForEditOutput> GetKeyResultForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditKeyResultDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetKeyResultsToExcel(GetAllKeyResultsForExcelInput input);

		
		Task<List<KeyResultObjectiveLookupTableDto>> GetAllObjectiveForTableDropdown();
		
		Task<List<KeyResultUserLookupTableDto>> GetAllUserForTableDropdown();
		
    }
}