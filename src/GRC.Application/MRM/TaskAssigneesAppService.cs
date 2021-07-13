using GRC.Authorization.Users;
using System.Collections.Generic;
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
    [AbpAuthorize(AppPermissions.Pages_TaskAssignees)]
    public class TaskAssigneesAppService : GRCAppServiceBase, ITaskAssigneesAppService
    {
        private readonly IRepository<TaskAssignee> _taskAssigneeRepository;
        private readonly ITaskAssigneesExcelExporter _taskAssigneesExcelExporter;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IRepository<AgendaTask, int> _lookup_agendaTaskRepository;


        public TaskAssigneesAppService(IRepository<TaskAssignee> taskAssigneeRepository, ITaskAssigneesExcelExporter taskAssigneesExcelExporter, IRepository<User, long> lookup_userRepository, IRepository<AgendaTask, int> lookup_agendaTaskRepository)
        {
            _taskAssigneeRepository = taskAssigneeRepository;
            _taskAssigneesExcelExporter = taskAssigneesExcelExporter;
            _lookup_userRepository = lookup_userRepository;
            _lookup_agendaTaskRepository = lookup_agendaTaskRepository;

        }

        public async Task<PagedResultDto<GetTaskAssigneeForViewDto>> GetAll(GetAllTaskAssigneesInput input)
        {

            var filteredTaskAssignees = _taskAssigneeRepository.GetAll()
                        .Include(e => e.AssignedToFk)
                        .Include(e => e.AgendaTaskFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssignedToFk != null && e.AssignedToFk.Name == input.UserNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.AgendaTaskTaskTitleFilter), e => e.AgendaTaskFk != null && e.AgendaTaskFk.TaskTitle == input.AgendaTaskTaskTitleFilter);

            var pagedAndFilteredTaskAssignees = filteredTaskAssignees
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var taskAssignees = from o in pagedAndFilteredTaskAssignees
                                join o1 in _lookup_userRepository.GetAll() on o.AssignedTo equals o1.Id into j1
                                from s1 in j1.DefaultIfEmpty()

                                join o2 in _lookup_agendaTaskRepository.GetAll() on o.AgendaTaskId equals o2.Id into j2
                                from s2 in j2.DefaultIfEmpty()

                                select new GetTaskAssigneeForViewDto()
                                {
                                    TaskAssignee = new TaskAssigneeDto
                                    {
                                        Id = o.Id
                                    },
                                    UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                                    AgendaTaskTaskTitle = s2 == null || s2.TaskTitle == null ? "" : s2.TaskTitle.ToString()
                                };

            var totalCount = await filteredTaskAssignees.CountAsync();

            return new PagedResultDto<GetTaskAssigneeForViewDto>(
                totalCount,
                await taskAssignees.ToListAsync()
            );
        }

        public async Task<GetTaskAssigneeForViewDto> GetTaskAssigneeForView(int id)
        {
            var taskAssignee = await _taskAssigneeRepository.GetAsync(id);

            var output = new GetTaskAssigneeForViewDto { TaskAssignee = ObjectMapper.Map<TaskAssigneeDto>(taskAssignee) };

            if (output.TaskAssignee.AssignedTo != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.TaskAssignee.AssignedTo);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            if (output.TaskAssignee.AgendaTaskId != null)
            {
                var _lookupAgendaTask = await _lookup_agendaTaskRepository.FirstOrDefaultAsync((int)output.TaskAssignee.AgendaTaskId);
                output.AgendaTaskTaskTitle = _lookupAgendaTask?.TaskTitle?.ToString();
            }

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_TaskAssignees_Edit)]
        public async Task<GetTaskAssigneeForEditOutput> GetTaskAssigneeForEdit(EntityDto input)
        {
            var taskAssignee = await _taskAssigneeRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetTaskAssigneeForEditOutput { TaskAssignee = ObjectMapper.Map<CreateOrEditTaskAssigneeDto>(taskAssignee) };

            if (output.TaskAssignee.AssignedTo != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.TaskAssignee.AssignedTo);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            if (output.TaskAssignee.AgendaTaskId != null)
            {
                var _lookupAgendaTask = await _lookup_agendaTaskRepository.FirstOrDefaultAsync((int)output.TaskAssignee.AgendaTaskId);
                output.AgendaTaskTaskTitle = _lookupAgendaTask?.TaskTitle?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditTaskAssigneeDto input)
        {
            if (input.Id == null)
            {
                await Create(input);
            }
            else
            {
                await Update(input);
            }
        }

        [AbpAuthorize(AppPermissions.Pages_TaskAssignees_Create)]
        protected virtual async Task Create(CreateOrEditTaskAssigneeDto input)
        {
            var taskAssignee = ObjectMapper.Map<TaskAssignee>(input);


            if (AbpSession.TenantId != null)
            {
                taskAssignee.TenantId = (int?)AbpSession.TenantId;
            }


            await _taskAssigneeRepository.InsertAsync(taskAssignee);
        }

        [AbpAuthorize(AppPermissions.Pages_TaskAssignees_Edit)]
        protected virtual async Task Update(CreateOrEditTaskAssigneeDto input)
        {
            var taskAssignee = await _taskAssigneeRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, taskAssignee);
        }

        [AbpAuthorize(AppPermissions.Pages_TaskAssignees_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _taskAssigneeRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetTaskAssigneesToExcel(GetAllTaskAssigneesForExcelInput input)
        {

            var filteredTaskAssignees = _taskAssigneeRepository.GetAll()
                        .Include(e => e.AssignedToFk)
                        .Include(e => e.AgendaTaskFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssignedToFk != null && e.AssignedToFk.Name == input.UserNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.AgendaTaskTaskTitleFilter), e => e.AgendaTaskFk != null && e.AgendaTaskFk.TaskTitle == input.AgendaTaskTaskTitleFilter);

            var query = (from o in filteredTaskAssignees
                         join o1 in _lookup_userRepository.GetAll() on o.AssignedTo equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         join o2 in _lookup_agendaTaskRepository.GetAll() on o.AgendaTaskId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()

                         select new GetTaskAssigneeForViewDto()
                         {
                             TaskAssignee = new TaskAssigneeDto
                             {
                                 Id = o.Id
                             },
                             UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                             AgendaTaskTaskTitle = s2 == null || s2.TaskTitle == null ? "" : s2.TaskTitle.ToString()
                         });


            var taskAssigneeListDtos = await query.ToListAsync();

            return _taskAssigneesExcelExporter.ExportToFile(taskAssigneeListDtos);
        }


        [AbpAuthorize(AppPermissions.Pages_TaskAssignees)]
        public async Task<List<TaskAssigneeUserLookupTableDto>> GetAllUserForTableDropdown()
        {
            return await _lookup_userRepository.GetAll()
                .Select(user => new TaskAssigneeUserLookupTableDto
                {
                    Id = user.Id,
                    DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_TaskAssignees)]
        public async Task<List<TaskAssigneeAgendaTaskLookupTableDto>> GetAllAgendaTaskForTableDropdown()
        {
            return await _lookup_agendaTaskRepository.GetAll()
                .Select(agendaTask => new TaskAssigneeAgendaTaskLookupTableDto
                {
                    Id = agendaTask.Id,
                    DisplayName = agendaTask == null || agendaTask.TaskTitle == null ? "" : agendaTask.TaskTitle.ToString()
                }).ToListAsync();
        }

    }
}