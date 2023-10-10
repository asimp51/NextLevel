using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.MRM.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.MRM
{
    public interface IAgendaTasksAppService : IApplicationService 
    {
        Task<PagedResultDto<GetAgendaTaskForViewDto>> GetAll(GetAllAgendaTasksInput input);

        Task<GetAgendaTaskForViewDto> GetAgendaTaskForView(int id);

		Task<GetAgendaTaskForEditOutput> GetAgendaTaskForEdit(EntityDto input);
		Task<IEnumerable<SelectListItem>> UserListWithDepartment();

		Task CreateOrEdit(CreateOrEditAgendaTaskDto input);
		Task<List<AgendaTaskDto>> GetTasks();

		Task Delete(EntityDto input);
		Task<object> Update(CreateOrEditAgendaTaskDto input);
		Task<object> UpdateProgress(CreateOrEditAgendaTaskDto input);


		Task<FileDto> GetAgendaTasksToExcel(GetAllAgendaTasksForExcelInput input);

		
		Task<List<AgendaTaskUserLookupTableDto>> GetAllUserForTableDropdown();
		
    }
}