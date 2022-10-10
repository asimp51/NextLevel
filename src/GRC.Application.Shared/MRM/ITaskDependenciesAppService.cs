using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.MRM.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.MRM
{
    public interface ITaskDependenciesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTaskDependencyForViewDto>> GetAll(GetAllTaskDependenciesInput input);

        Task<GetTaskDependencyForViewDto> GetTaskDependencyForView(int id);

		Task<GetTaskDependencyForEditOutput> GetTaskDependencyForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTaskDependencyDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTaskDependenciesToExcel(GetAllTaskDependenciesForExcelInput input);

		
		Task<List<TaskDependencyTodolistLookupTableDto>> GetAllTodolistForTableDropdown();
		
    }
}