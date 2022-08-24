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

		Task<object> CreateOrEdit(CreateOrEditKeyResultDto input);
		Task<object> UpdateProgress(CreateOrEditKeyResultDto input);

		Task<List<dynamic>> UserListWithDepartment();

		Task<object> Delete(EntityDto input);

	//	Task<object> Update(CreateOrEditKeyResultDto input);

		Task<List<KeyResultUserLookupTableDto>> GetAllUserForTableDropdown();
		
		Task<List<KeyResultObjectiveLookupTableDto>> GetAllObjectiveForTableDropdown();
		
    }
}