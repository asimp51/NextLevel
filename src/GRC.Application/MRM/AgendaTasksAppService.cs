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
using Microsoft.Extensions.Hosting;
using System.IO;
using GRC.ObjectiveManagement;
using Abp.Domain.Uow;
using GRC.StoreProcedure;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.MRM
{
    public class AgendaTasksAppService : GRCAppServiceBase, IAgendaTasksAppService
    {
		 private readonly IRepository<AgendaTask> _agendaTaskRepository;
		 private readonly IAgendaTasksExcelExporter _agendaTasksExcelExporter;
		 private readonly IRepository<User,long> _lookup_userRepository;
		private readonly IRepository<Objective> _objectiveRepository;
		private readonly IUnitOfWorkManager _unitOfWorkManager;
		private readonly IStoreProcedureRepository _storeProcedureRepository;

		private readonly IHostEnvironment _env;

		public AgendaTasksAppService(IStoreProcedureRepository storeProcedureRepository,IUnitOfWorkManager unitOfWorkManager,IRepository<Objective> objectiveRepository,IHostEnvironment env,IRepository<AgendaTask> agendaTaskRepository, IAgendaTasksExcelExporter agendaTasksExcelExporter , IRepository<User, long> lookup_userRepository) 
		  {
			_agendaTaskRepository = agendaTaskRepository;
			_agendaTasksExcelExporter = agendaTasksExcelExporter;
			_lookup_userRepository = lookup_userRepository;
			_env = env;
			_objectiveRepository = objectiveRepository;
			_unitOfWorkManager = unitOfWorkManager;
			_storeProcedureRepository = storeProcedureRepository;
		}

		 public async Task<PagedResultDto<GetAgendaTaskForViewDto>> GetAll(GetAllAgendaTasksInput input)
         {

			var filteredAgendaTasks = _agendaTaskRepository.GetAll()
						.Include(e => e.AssignedToFk)
						.Where(e => e.MasterRecordId == input.Id);
				//(from a in _agendaTaskRepository.GetAll()
				//					   where a.MasterRecordId ==input.Id
				//					   select a).AsQueryable();
				//.Include(e => e.AssignedToFk)
				//.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.TaskDetail.Contains(input.Filter) || e.FilePath.Contains(input.Filter) || e.TaskTitle.Contains(input.Filter) || e.Score.Contains(input.Filter) || e.ResultTypeName.Contains(input.Filter) || e.StartValue.Contains(input.Filter) || e.TargetValue.Contains(input.Filter))
				//.WhereIf(input.MinTaskStatusFilter != null, e => e.TaskStatus >= input.MinTaskStatusFilter)
				//.WhereIf(input.MaxTaskStatusFilter != null, e => e.TaskStatus <= input.MaxTaskStatusFilter)
				//.WhereIf(input.MinTaskPriorityFilter != null, e => e.TaskPriority >= input.MinTaskPriorityFilter)
				//.WhereIf(input.MaxTaskPriorityFilter != null, e => e.TaskPriority <= input.MaxTaskPriorityFilter)
				//.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter), e => e.FilePath == input.FilePathFilter)
				//.WhereIf(!string.IsNullOrWhiteSpace(input.TaskTitleFilter), e => e.TaskTitle == input.TaskTitleFilter)
				//.WhereIf(input.MinModuleIdFilter != null, e => e.ModuleId >= input.MinModuleIdFilter)
				//.WhereIf(input.MaxModuleIdFilter != null, e => e.ModuleId <= input.MaxModuleIdFilter)
				//.WhereIf(input.MinProgressFilter != null, e => e.Progress >= input.MinProgressFilter)
				//.WhereIf(input.MaxProgressFilter != null, e => e.Progress <= input.MaxProgressFilter)
				//.WhereIf(input.MinMasterRecordIdFilter != null, e => e.MasterRecordId >= input.MinMasterRecordIdFilter)
				//.WhereIf(input.MaxMasterRecordIdFilter != null, e => e.MasterRecordId <= input.MaxMasterRecordIdFilter)
				//.WhereIf(!string.IsNullOrWhiteSpace(input.ScoreFilter), e => e.Score == input.ScoreFilter)
				//.WhereIf(input.MinResultTypeFilter != null, e => e.ResultType >= input.MinResultTypeFilter)
				//.WhereIf(input.MaxResultTypeFilter != null, e => e.ResultType <= input.MaxResultTypeFilter)
				//.WhereIf(!string.IsNullOrWhiteSpace(input.ResultTypeNameFilter), e => e.ResultTypeName == input.ResultTypeNameFilter)
				//.WhereIf(!string.IsNullOrWhiteSpace(input.StartValueFilter), e => e.StartValue == input.StartValueFilter)
				//.WhereIf(!string.IsNullOrWhiteSpace(input.TargetValueFilter), e => e.TargetValue == input.TargetValueFilter)
				//.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssignedToFk != null && e.AssignedToFk.Name == input.UserNameFilter);

			var pagedAndFilteredAgendaTasks = filteredAgendaTasks
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var agendaTasks = from o in pagedAndFilteredAgendaTasks
                         join o1 in _lookup_userRepository.GetAll() on o.AssignedTo equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetAgendaTaskForViewDto() {
							AgendaTask = new AgendaTaskDto
							{
                                TaskStatus = o.TaskStatus,
                                TaskPriority = o.TaskPriority,
								TaskDetail=o.TaskDetail,
                                FilePath = o.FilePath == null ? "" :  Path.Combine(_env.ContentRootPath + o.FilePath),
								FileName=o.FilePath==null ?"" : Path.GetFileName(Path.Combine(_env.ContentRootPath + o.FilePath)),
								FileExt = o.FilePath == null ? "" : Path.GetExtension(Path.Combine(_env.ContentRootPath + o.FilePath)),
								TaskTitle = o.TaskTitle,
                                ModuleId = o.ModuleId,
                                Progress = o.Progress,
                                MasterRecordId = o.MasterRecordId,
                                Score = o.Score,
                                ResultType = o.ResultType,
                                ResultTypeName = o.ResultTypeName,
                                StartValue = o.StartValue,
                                TargetValue = o.TargetValue,
                                Id = o.Id,
								AssignedTo=o.AssignedTo
								
							},
                         	UserName = s1 == null || s1.FullName == null ? "" : s1.FullName.ToString(),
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

		    if (output.AgendaTask.AssignedTo != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.AgendaTask.AssignedTo);
                output.UserName = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }
		 
		 public async Task<GetAgendaTaskForEditOutput> GetAgendaTaskForEdit(EntityDto input)
         {
            var agendaTask = await _agendaTaskRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetAgendaTaskForEditOutput {AgendaTask = ObjectMapper.Map<CreateOrEditAgendaTaskDto>(agendaTask)};

		    if (output.AgendaTask!= null && output.AgendaTask.AssignedTo != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.AgendaTask.AssignedTo);
                output.UserName = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }

		public async Task<List<AgendaTaskDto>>  GetTasks()
		{
			var Tasks = ObjectMapper.Map<List<AgendaTaskDto>>((from at in await _agendaTaskRepository.GetAllListAsync()
						 where /*at.AssignedTo == AbpSession.UserId.Value &&*/ at.ModuleId!=(int)GRC.Status.ModuleStatusNames.ChatModuleName.Objective
						 select at).ToList());
			return Tasks;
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

		 protected virtual async Task Create(CreateOrEditAgendaTaskDto input)
         {
            var agendaTask = ObjectMapper.Map<AgendaTask>(input);

			
			if (AbpSession.TenantId != null)
			{
				agendaTask.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _agendaTaskRepository.InsertAsync(agendaTask);
         }

		 //protected virtual async Task Update(CreateOrEditAgendaTaskDto input)
   //      {
   //         var agendaTask = await _agendaTaskRepository.FirstOrDefaultAsync((int)input.Id);
   //          ObjectMapper.Map(input, agendaTask);
   //      }

        public async Task<object> Update(CreateOrEditAgendaTaskDto input)
        {
			AgendaTask agendaTask = await _agendaTaskRepository.FirstOrDefaultAsync((int)input.Id);
			//if(input.ModuleId==1)
   //         {
				ObjectMapper.Map(input, agendaTask);
				return agendaTask;
			//}
   //         else
   //         {
			
		//	}
			

        }

		public async Task<object> UpdateProgress(CreateOrEditAgendaTaskDto input)
		{
			AgendaTask agendaTask = await _agendaTaskRepository.FirstOrDefaultAsync((int)input.Id);
			using (var unitOfWork = _unitOfWorkManager.Begin())
			{
				var result = ((input.Progress - Convert.ToInt32(agendaTask.StartValue)) * 100) / (Convert.ToInt32(agendaTask.TargetValue) - Convert.ToInt32(agendaTask.StartValue));
				agendaTask.Progress = result;
				await _agendaTaskRepository.InsertOrUpdateAsync(agendaTask);
				await _unitOfWorkManager.Current.SaveChangesAsync();

				unitOfWork.Complete();
			}

			var totalRecord = (from a in _objectiveRepository.GetAll()
							   join ag in _agendaTaskRepository.GetAll() on a.Id equals ag.MasterRecordId
							   where a.Id == agendaTask.MasterRecordId && ag.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Objective
							   select ag.Progress).ToList();
			var totalProgress = Math.Round(totalRecord.Average());

			return totalProgress;


		}


         public async Task Delete(EntityDto input)
         {
            await _agendaTaskRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetAgendaTasksToExcel(GetAllAgendaTasksForExcelInput input)
         {
			
			var filteredAgendaTasks = _agendaTaskRepository.GetAll()
						.Include( e => e.AssignedToFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.TaskDetail.Contains(input.Filter) || e.FilePath.Contains(input.Filter) || e.TaskTitle.Contains(input.Filter) || e.Score.Contains(input.Filter) || e.ResultTypeName.Contains(input.Filter) || e.StartValue.Contains(input.Filter) || e.TargetValue.Contains(input.Filter))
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
						.WhereIf(input.MinMasterRecordIdFilter != null, e => e.MasterRecordId >= input.MinMasterRecordIdFilter)
						.WhereIf(input.MaxMasterRecordIdFilter != null, e => e.MasterRecordId <= input.MaxMasterRecordIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ScoreFilter),  e => e.Score == input.ScoreFilter)
						.WhereIf(input.MinResultTypeFilter != null, e => e.ResultType >= input.MinResultTypeFilter)
						.WhereIf(input.MaxResultTypeFilter != null, e => e.ResultType <= input.MaxResultTypeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ResultTypeNameFilter),  e => e.ResultTypeName == input.ResultTypeNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.StartValueFilter),  e => e.StartValue == input.StartValueFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.TargetValueFilter),  e => e.TargetValue == input.TargetValueFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssignedToFk != null && e.AssignedToFk.Name == input.UserNameFilter);

			var query = (from o in filteredAgendaTasks
                         join o1 in _lookup_userRepository.GetAll() on o.AssignedTo equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetAgendaTaskForViewDto() { 
							AgendaTask = new AgendaTaskDto
							{
                                TaskStatus = o.TaskStatus,
                                TaskPriority = o.TaskPriority,
                                FilePath = o.FilePath,
                                TaskTitle = o.TaskTitle,
                                ModuleId = o.ModuleId,
                                Progress = o.Progress,
                                MasterRecordId = o.MasterRecordId,
                                Score = o.Score,
                                ResultType = o.ResultType,
                                ResultTypeName = o.ResultTypeName,
                                StartValue = o.StartValue,
                                TargetValue = o.TargetValue,
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
						 });


            var agendaTaskListDtos = await query.ToListAsync();

            return _agendaTasksExcelExporter.ExportToFile(agendaTaskListDtos);
         }

		public async Task<IEnumerable<SelectListItem>> UserListWithDepartment()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartment", parameters);
            var selectListGroups = data
                    .Select(i => i.Department)
                    .Distinct()
                    .ToDictionary(i => i,
                        i => new SelectListGroup
                        {
                            Name = i
                        });
            return data
                       .Select(user => new SelectListItem
                       {
                           Value = user.Id.ToString(),
                           Text = user == null || user.FullName == null ? "" : user.FullName.ToString(),
                           Group = selectListGroups[user.Department],
                           Disabled = !user.ActivateLogin
                       });

        }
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
