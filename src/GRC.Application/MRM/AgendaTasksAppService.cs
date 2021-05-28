using GRC.MRM;
					using System.Collections.Generic;
using GRC.Authorization.Users;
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
	[AbpAuthorize(AppPermissions.Pages_AgendaTasks)]
    public class AgendaTasksAppService : GRCAppServiceBase, IAgendaTasksAppService
    {
		 private readonly IRepository<AgendaTask> _agendaTaskRepository;
		 private readonly IAgendaTasksExcelExporter _agendaTasksExcelExporter;
		 private readonly IRepository<AgendaMinute,int> _lookup_agendaMinuteRepository;
		 private readonly IRepository<User,long> _lookup_userRepository;

		private readonly IRepository<Todolist> _todolistRepository;

		public AgendaTasksAppService(IRepository<Todolist> todolistRepository,IRepository<AgendaTask> agendaTaskRepository, IAgendaTasksExcelExporter agendaTasksExcelExporter , IRepository<AgendaMinute, int> lookup_agendaMinuteRepository, IRepository<User, long> lookup_userRepository) 
		  {
			_agendaTaskRepository = agendaTaskRepository;
			_agendaTasksExcelExporter = agendaTasksExcelExporter;
			_lookup_agendaMinuteRepository = lookup_agendaMinuteRepository;
		_lookup_userRepository = lookup_userRepository;
			_todolistRepository = todolistRepository;


		  }

		 public async Task<PagedResultDto<GetAgendaTaskForViewDto>> GetAll(GetAllAgendaTasksInput input)
         {
			
			var filteredAgendaTasks = _agendaTaskRepository.GetAll()
						.Include( e => e.AgendaMinuteFk)
						.Include( e => e.AssignedToFk)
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
						.WhereIf(input.MaxProgressFilter != null, e => e.Progress <= input.MaxProgressFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.AgendaMinuteNotesFilter), e => e.AgendaMinuteFk != null && e.AgendaMinuteFk.Notes == input.AgendaMinuteNotesFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssignedToFk != null && e.AssignedToFk.Name == input.UserNameFilter);

			var pagedAndFilteredAgendaTasks = filteredAgendaTasks
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var agendaTasks = from o in pagedAndFilteredAgendaTasks
                         join o1 in _lookup_agendaMinuteRepository.GetAll() on o.AgendaMinuteId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_userRepository.GetAll() on o.AssignedTo equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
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
							},
                         	AgendaMinuteNotes = s1 == null || s1.Notes == null ? "" : s1.Notes.ToString(),
                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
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

		    if (output.AgendaTask.AgendaMinuteId != null)
            {
                var _lookupAgendaMinute = await _lookup_agendaMinuteRepository.FirstOrDefaultAsync((int)output.AgendaTask.AgendaMinuteId);
                output.AgendaMinuteNotes = _lookupAgendaMinute?.Notes?.ToString();
            }

		    if (output.AgendaTask.AssignedTo != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.AgendaTask.AssignedTo);
                output.UserName = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_AgendaTasks_Edit)]
		 public async Task<GetAgendaTaskForEditOutput> GetAgendaTaskForEdit(EntityDto input)
         {
            var agendaTask = await _agendaTaskRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetAgendaTaskForEditOutput {AgendaTask = ObjectMapper.Map<CreateOrEditAgendaTaskDto>(agendaTask)};

		    if (output.AgendaTask.AgendaMinuteId != null)
            {
                var _lookupAgendaMinute = await _lookup_agendaMinuteRepository.FirstOrDefaultAsync((int)output.AgendaTask.AgendaMinuteId);
                output.AgendaMinuteNotes = _lookupAgendaMinute?.Notes?.ToString();
            }

		    if (output.AgendaTask.AssignedTo != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.AgendaTask.AssignedTo);
                output.UserName = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }

		 public async Task<object> CreateOrEdit(CreateOrEditAgendaTaskDto input)
         {
			//         if(input.Id == null){
			//	await Create(input);
			//}
			//else{
			//	await Update(input);
			//}
			var agendaTask = ObjectMapper.Map<AgendaTask>(input);
			if (AbpSession.TenantId != null)
			{
				agendaTask.TenantId = (int?)AbpSession.TenantId;
			}
			var id = await _agendaTaskRepository.InsertOrUpdateAndGetIdAsync(agendaTask);


            foreach (var item in input.Todo)
            {
				var Todolist = ObjectMapper.Map<Todolist>(input);
				if (AbpSession.TenantId != null)
				{
					Todolist.TenantId = (int?)AbpSession.TenantId;
				}
				Todolist.TaskId = id;
               
                await _todolistRepository.InsertOrUpdateAsync(Todolist);
            }
                return id;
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

		public async Task<FileDto> GetAgendaTasksToExcel(GetAllAgendaTasksForExcelInput input)
         {
			
			var filteredAgendaTasks = _agendaTaskRepository.GetAll()
						.Include( e => e.AgendaMinuteFk)
						.Include( e => e.AssignedToFk)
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
						.WhereIf(input.MaxProgressFilter != null, e => e.Progress <= input.MaxProgressFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.AgendaMinuteNotesFilter), e => e.AgendaMinuteFk != null && e.AgendaMinuteFk.Notes == input.AgendaMinuteNotesFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssignedToFk != null && e.AssignedToFk.Name == input.UserNameFilter);

			var query = (from o in filteredAgendaTasks
                         join o1 in _lookup_agendaMinuteRepository.GetAll() on o.AgendaMinuteId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_userRepository.GetAll() on o.AssignedTo equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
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
							},
                         	AgendaMinuteNotes = s1 == null || s1.Notes == null ? "" : s1.Notes.ToString(),
                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
						 });


            var agendaTaskListDtos = await query.ToListAsync();

            return _agendaTasksExcelExporter.ExportToFile(agendaTaskListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_AgendaTasks)]
			public async Task<List<AgendaTaskAgendaMinuteLookupTableDto>> GetAllAgendaMinuteForTableDropdown()
			{
				return await _lookup_agendaMinuteRepository.GetAll()
					.Select(agendaMinute => new AgendaTaskAgendaMinuteLookupTableDto
					{
						Id = agendaMinute.Id,
						DisplayName = agendaMinute == null || agendaMinute.Notes == null ? "" : agendaMinute.Notes.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_AgendaTasks)]
			public async Task<List<AgendaTaskUserLookupTableDto>> GetAllUserForTableDropdown()
			{
				return await _lookup_userRepository.GetAll()
					.Select(user => new AgendaTaskUserLookupTableDto
					{
						Id = user.Id,
						DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
					}).ToListAsync();
			}
							
    }
}