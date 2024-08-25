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
    public interface ITodoAssigneesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTodoAssigneeForViewDto>> GetAll(GetAllTodoAssigneesInput input);

        Task<GetTodoAssigneeForViewDto> GetTodoAssigneeForView(int id);

		Task<GetTodoAssigneeForEditOutput> GetTodoAssigneeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTodoAssigneeDto input);

		Task Delete(CreateOrEditTodoAssigneeDto input);

		Task<FileDto> GetTodoAssigneesToExcel(GetAllTodoAssigneesForExcelInput input);

		
		Task<List<TodoAssigneeTodolistLookupTableDto>> GetAllTodolistForTableDropdown();
		
		Task<List<TodoAssigneeUserLookupTableDto>> GetAllUserForTableDropdown();
		
    }
}