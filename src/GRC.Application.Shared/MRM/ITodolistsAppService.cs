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
    public interface ITodolistsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTodolistForViewDto>> GetAll(GetAllTodolistsInput input);

        Task<GetTodolistForViewDto> GetTodolistForView(int id);
		Task<List<TodolistDto>> GetTasks();

		Task<object> GetAllTodo(int TaskId, int ModuleId);

		Task<IEnumerable<SelectListItem>> UserListWithDepartment();


		Task<GetTodolistForEditOutput> GetTodolistForEdit(EntityDto input);

		Task<object> CreateOrEdit(CreateOrEditTodolistDto input);

		Task Delete(EntityDto input);

		Task Update(CreateOrEditTodolistDto input);
		Task AddDocTask(CreateOrEditTodolistDto input);


		Task<FileDto> GetTodolistsToExcel(GetAllTodolistsForExcelInput input);

		
		Task<List<TodolistUserLookupTableDto>> GetAllUserForTableDropdown();
		Task<dynamic> TodoCountbyStatus();
        Task<List<GetTodolistForViewDto>> TodoCountbyHazard(int Id);

		Task<dynamic> TodoUserStatus();
	}
}