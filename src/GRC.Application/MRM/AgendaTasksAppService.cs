

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.MRM.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.MRM
{
	[AbpAuthorize(AppPermissions.Pages_AgendaTasks)]
    public class AgendaTasksAppService : GRCAppServiceBase, IAgendaTasksAppService
    {
		 private readonly IRepository<AgendaTask> _agendaTaskRepository;
		 

		  public AgendaTasksAppService(IRepository<AgendaTask> agendaTaskRepository ) 
		  {
			_agendaTaskRepository = agendaTaskRepository;
			
		  }

		 public async Task<PagedResultDto<GetAgendaTaskForViewDto>> GetAll(GetAllAgendaTasksInput input)
         {
			
			var filteredAgendaTasks = _agendaTaskRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.TaskDetail.Contains(input.Filter) || e.FilePath.Contains(input.Filter) || e.TaskTitle.Contains(input.Filter))
						.WhereIf(input.MinTaskStatusFilter != null, e => e.TaskStatus >= input.MinTaskStatusFilter)
						.WhereIf(input.MaxTaskStatusFilter != null, e => e.TaskStatus <= input.MaxTaskStatusFilter)
						.WhereIf(input.MinTaskPriorityFilter != null, e => e.TaskPriority >= input.MinTaskPriorityFilter)
						.WhereIf(input.MaxTaskPriorityFilter != null, e => e.TaskPriority <= input.MaxTaskPriorityFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.TaskTitleFilter),  e => e.TaskTitle == input.TaskTitleFilter)
						.WhereIf(input.MinModuleIdFilter != null, e => e.ModuleId >= input.MinModuleIdFilter)
						.WhereIf(input.MaxModuleIdFilter != null, e => e.ModuleId <= input.MaxModuleIdFilter)
						.WhereIf(input.MinProgressFilter != null, e => e.Progress >= input.MinProgressFilter)
						.WhereIf(input.MaxProgressFilter != null, e => e.Progress <= input.MaxProgressFilter);

			var pagedAndFilteredAgendaTasks = filteredAgendaTasks
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var agendaTasks = from o in pagedAndFilteredAgendaTasks
                         select new GetAgendaTaskForViewDto() {
							AgendaTask = new AgendaTaskDto
							{
                                TaskStatus = o.TaskStatus,
                                TaskPriority = o.TaskPriority,
                                FilePath = o.FilePath,
                                TaskTitle = o.TaskTitle,
                                ModuleId = o.ModuleId,
                                Progress = o.Progress,
                                Id = o.Id
							}
						};

            var totalCount = await filteredAgendaTasks.CountAsync();

            return new PagedResultDto<GetAgendaTaskForViewDto>(
                totalCount,
                await agendaTasks.ToListAsync()
            );
         }
		 
		 public async Task<GetAgendaTaskForViewDto> GetAgendaTaskForView(int id)
         {
            var agendaTask = await _agendaTaskRepository.GetAsync(id);

            var output = new GetAgendaTaskForViewDto { AgendaTask = ObjectMapper.Map<AgendaTaskDto>(agendaTask) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_AgendaTasks_Edit)]
		 public async Task<GetAgendaTaskForEditOutput> GetAgendaTaskForEdit(EntityDto input)
         {
            var agendaTask = await _agendaTaskRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetAgendaTaskForEditOutput {AgendaTask = ObjectMapper.Map<CreateOrEditAgendaTaskDto>(agendaTask)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditAgendaTaskDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_AgendaTasks_Create)]
		 protected virtual async Task Create(CreateOrEditAgendaTaskDto input)
         {
            var agendaTask = ObjectMapper.Map<AgendaTask>(input);

			
			if (AbpSession.TenantId != null)
			{
				agendaTask.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _agendaTaskRepository.InsertAsync(agendaTask);
         }

		 [AbpAuthorize(AppPermissions.Pages_AgendaTasks_Edit)]
		 protected virtual async Task Update(CreateOrEditAgendaTaskDto input)
         {
            var agendaTask = await _agendaTaskRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, agendaTask);
         }

		 [AbpAuthorize(AppPermissions.Pages_AgendaTasks_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _agendaTaskRepository.DeleteAsync(input.Id);
         } 
    }
}