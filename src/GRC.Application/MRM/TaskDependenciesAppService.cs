using GRC.MRM;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.MRM.Exporting;
using GRC.MRM.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.MRM
{
	[AbpAuthorize(AppPermissions.Pages_TaskDependencies)]
    public class TaskDependenciesAppService : GRCAppServiceBase, ITaskDependenciesAppService
    {
		 private readonly IRepository<TaskDependency> _taskDependencyRepository;
		 private readonly ITaskDependenciesExcelExporter _taskDependenciesExcelExporter;
		 private readonly IRepository<Todolist,int> _lookup_todolistRepository;
		 

		  public TaskDependenciesAppService(IRepository<TaskDependency> taskDependencyRepository, ITaskDependenciesExcelExporter taskDependenciesExcelExporter , IRepository<Todolist, int> lookup_todolistRepository) 
		  {
			_taskDependencyRepository = taskDependencyRepository;
			_taskDependenciesExcelExporter = taskDependenciesExcelExporter;
			_lookup_todolistRepository = lookup_todolistRepository;
		
		  }

		 public async Task<PagedResultDto<GetTaskDependencyForViewDto>> GetAll(GetAllTaskDependenciesInput input)
         {
			
			var filteredTaskDependencies = _taskDependencyRepository.GetAll()
						.Include( e => e.TodolistFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinTypeFilter != null, e => e.Type >= input.MinTypeFilter)
						.WhereIf(input.MaxTypeFilter != null, e => e.Type <= input.MaxTypeFilter)
						.WhereIf(input.MinOffsetFilter != null, e => e.Offset >= input.MinOffsetFilter)
						.WhereIf(input.MaxOffsetFilter != null, e => e.Offset <= input.MaxOffsetFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.TodolistTitleFilter), e => e.TodolistFk != null && e.TodolistFk.Title == input.TodolistTitleFilter);

			var pagedAndFilteredTaskDependencies = filteredTaskDependencies
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var taskDependencies = from o in pagedAndFilteredTaskDependencies
                         join o1 in _lookup_todolistRepository.GetAll() on o.TodolistId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetTaskDependencyForViewDto() {
							TaskDependency = new TaskDependencyDto
							{
                                Type = o.Type,
                                Offset = o.Offset,
                                Id = o.Id
							},
                         	TodolistTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString()
						};

            var totalCount = await filteredTaskDependencies.CountAsync();

            return new PagedResultDto<GetTaskDependencyForViewDto>(
                totalCount,
                await taskDependencies.ToListAsync()
            );
         }
		 
		 public async Task<GetTaskDependencyForViewDto> GetTaskDependencyForView(int id)
         {
            var taskDependency = await _taskDependencyRepository.GetAsync(id);

            var output = new GetTaskDependencyForViewDto { TaskDependency = ObjectMapper.Map<TaskDependencyDto>(taskDependency) };

		    if (output.TaskDependency.TodolistId != null)
            {
                var _lookupTodolist = await _lookup_todolistRepository.FirstOrDefaultAsync((int)output.TaskDependency.TodolistId);
                output.TodolistTitle = _lookupTodolist?.Title?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TaskDependencies_Edit)]
		 public async Task<GetTaskDependencyForEditOutput> GetTaskDependencyForEdit(EntityDto input)
         {
            var taskDependency = await _taskDependencyRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTaskDependencyForEditOutput {TaskDependency = ObjectMapper.Map<CreateOrEditTaskDependencyDto>(taskDependency)};

		    if (output.TaskDependency.TodolistId != null)
            {
                var _lookupTodolist = await _lookup_todolistRepository.FirstOrDefaultAsync((int)output.TaskDependency.TodolistId);
                output.TodolistTitle = _lookupTodolist?.Title?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTaskDependencyDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TaskDependencies_Create)]
		 protected virtual async Task Create(CreateOrEditTaskDependencyDto input)
         {
            var taskDependency = ObjectMapper.Map<TaskDependency>(input);

			
			if (AbpSession.TenantId != null)
			{
				taskDependency.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _taskDependencyRepository.InsertAsync(taskDependency);
         }

		 [AbpAuthorize(AppPermissions.Pages_TaskDependencies_Edit)]
		 protected virtual async Task Update(CreateOrEditTaskDependencyDto input)
         {
            var taskDependency = await _taskDependencyRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, taskDependency);
         }

		 [AbpAuthorize(AppPermissions.Pages_TaskDependencies_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _taskDependencyRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTaskDependenciesToExcel(GetAllTaskDependenciesForExcelInput input)
         {
			
			var filteredTaskDependencies = _taskDependencyRepository.GetAll()
						.Include( e => e.TodolistFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinTypeFilter != null, e => e.Type >= input.MinTypeFilter)
						.WhereIf(input.MaxTypeFilter != null, e => e.Type <= input.MaxTypeFilter)
						.WhereIf(input.MinOffsetFilter != null, e => e.Offset >= input.MinOffsetFilter)
						.WhereIf(input.MaxOffsetFilter != null, e => e.Offset <= input.MaxOffsetFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.TodolistTitleFilter), e => e.TodolistFk != null && e.TodolistFk.Title == input.TodolistTitleFilter);

			var query = (from o in filteredTaskDependencies
                         join o1 in _lookup_todolistRepository.GetAll() on o.TodolistId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetTaskDependencyForViewDto() { 
							TaskDependency = new TaskDependencyDto
							{
                                Type = o.Type,
                                Offset = o.Offset,
                                Id = o.Id
							},
                         	TodolistTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString()
						 });


            var taskDependencyListDtos = await query.ToListAsync();

            return _taskDependenciesExcelExporter.ExportToFile(taskDependencyListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_TaskDependencies)]
			public async Task<List<TaskDependencyTodolistLookupTableDto>> GetAllTodolistForTableDropdown()
			{
				return await _lookup_todolistRepository.GetAll()
					.Select(todolist => new TaskDependencyTodolistLookupTableDto
					{
						Id = todolist.Id,
						DisplayName = todolist == null || todolist.Title == null ? "" : todolist.Title.ToString()
					}).ToListAsync();
			}
							
    }
}