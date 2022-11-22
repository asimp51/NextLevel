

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
	[AbpAuthorize(AppPermissions.Pages_TaskStatuses)]
    public class TaskStatusesAppService : GRCAppServiceBase, ITaskStatusesAppService
    {
		 private readonly IRepository<TaskStatus> _taskStatusRepository;
		 private readonly ITaskStatusesExcelExporter _taskStatusesExcelExporter;
		 

		  public TaskStatusesAppService(IRepository<TaskStatus> taskStatusRepository, ITaskStatusesExcelExporter taskStatusesExcelExporter ) 
		  {
			_taskStatusRepository = taskStatusRepository;
			_taskStatusesExcelExporter = taskStatusesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTaskStatusForViewDto>> GetAll(GetAllTaskStatusesInput input)
         {
			
			var filteredTaskStatuses = _taskStatusRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.TaskName.Contains(input.Filter) || e.Color.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.TaskNameFilter),  e => e.TaskName == input.TaskNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ColorFilter),  e => e.Color == input.ColorFilter);

			var pagedAndFilteredTaskStatuses = filteredTaskStatuses
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var taskStatuses = from o in pagedAndFilteredTaskStatuses
                         select new GetTaskStatusForViewDto() {
							TaskStatus = new TaskStatusDto
							{
                                TaskName = o.TaskName,
                                Color = o.Color,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTaskStatuses.CountAsync();

            return new PagedResultDto<GetTaskStatusForViewDto>(
                totalCount,
                await taskStatuses.ToListAsync()
            );
         }
		 
		 public async Task<GetTaskStatusForViewDto> GetTaskStatusForView(int id)
         {
            var taskStatus = await _taskStatusRepository.GetAsync(id);

            var output = new GetTaskStatusForViewDto { TaskStatus = ObjectMapper.Map<TaskStatusDto>(taskStatus) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TaskStatuses_Edit)]
		 public async Task<GetTaskStatusForEditOutput> GetTaskStatusForEdit(EntityDto input)
         {
            var taskStatus = await _taskStatusRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTaskStatusForEditOutput {TaskStatus = ObjectMapper.Map<CreateOrEditTaskStatusDto>(taskStatus)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTaskStatusDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TaskStatuses_Create)]
		 protected virtual async Task Create(CreateOrEditTaskStatusDto input)
         {
            var taskStatus = ObjectMapper.Map<TaskStatus>(input);
		var status=	_taskStatusRepository.GetAll().OrderByDescending(c=>c.SerialNo).FirstOrDefault();
			taskStatus.SerialNo = status.SerialNo + 1;

			if (AbpSession.TenantId != null)
			{
				taskStatus.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _taskStatusRepository.InsertAsync(taskStatus);
         }

		 [AbpAuthorize(AppPermissions.Pages_TaskStatuses_Edit)]
		 protected virtual async Task Update(CreateOrEditTaskStatusDto input)
         {
            var taskStatus = await _taskStatusRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, taskStatus);
         }

		 [AbpAuthorize(AppPermissions.Pages_TaskStatuses_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _taskStatusRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTaskStatusesToExcel(GetAllTaskStatusesForExcelInput input)
         {
			
			var filteredTaskStatuses = _taskStatusRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.TaskName.Contains(input.Filter) || e.Color.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.TaskNameFilter),  e => e.TaskName == input.TaskNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ColorFilter),  e => e.Color == input.ColorFilter);

			var query = (from o in filteredTaskStatuses
                         select new GetTaskStatusForViewDto() { 
							TaskStatus = new TaskStatusDto
							{
                                TaskName = o.TaskName,
                                Color = o.Color,
                                Id = o.Id
							}
						 });


            var taskStatusListDtos = await query.ToListAsync();

            return _taskStatusesExcelExporter.ExportToFile(taskStatusListDtos);
         }


    }
}