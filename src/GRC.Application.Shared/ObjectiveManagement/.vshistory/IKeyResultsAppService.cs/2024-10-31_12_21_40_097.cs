using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;

namespace GRC.ObjectiveManagement
{
    public interface IKeyResultsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetKeyResultForViewDto>> GetAll(GetAllKeyResultsInput input);

        Task<GetKeyResultForViewDto> GetKeyResultForView(int id);

		Task<GetKeyResultForEditOutput> GetKeyResultForEdit(EntityDto input);

		Task<object> CreateOrEdit(CreateOrEditObjectiveDto input);
		Task<object> UpdateProgress(CreateOrEditObjectiveDto input);

        Task<IEnumerable<Employee>> UserListWithDepartment();

		Task<object> Delete(EntityDto input);

	//	Task<object> Update(CreateOrEditKeyResultDto input);

		Task<List<KeyResultUserLookupTableDto>> GetAllUserForTableDropdown();
		
		Task<List<KeyResultObjectiveLookupTableDto>> GetAllObjectiveForTableDropdown();
		
    }
}