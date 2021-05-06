using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.MRM.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.MRM
{
    public interface ITaskAssigneesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTaskAssigneeForViewDto>> GetAll(GetAllTaskAssigneesInput input);

        Task<GetTaskAssigneeForViewDto> GetTaskAssigneeForView(int id);

		Task<GetTaskAssigneeForEditOutput> GetTaskAssigneeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTaskAssigneeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTaskAssigneesToExcel(GetAllTaskAssigneesForExcelInput input);

		
		Task<List<TaskAssigneeUserLookupTableDto>> GetAllUserForTableDropdown();
		
		Task<List<TaskAssigneeAgendaTaskLookupTableDto>> GetAllAgendaTaskForTableDropdown();
		
    }
}