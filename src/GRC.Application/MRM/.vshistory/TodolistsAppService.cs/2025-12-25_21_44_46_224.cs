using GRC.Authorization.Users;
using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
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
using Abp.Domain.Uow;
using Microsoft.Extensions.Hosting;
using System.IO;
using Abp.Net.Mail;
using GRC.Notifications;
using GRC.StoreProcedure;
using Abp.Notifications;
using Abp.Linq;
using Abp.UI;
using GRC.DocumentControl;
using Microsoft.Data.SqlClient;
using GRC.RiskManagement;
using GRC.WorkManagement;
using GRC.MOC;
using Microsoft.AspNetCore.Mvc.Rendering;
using Abp.BackgroundJobs;
using GRC.Authorization.Users.Dto;
using GRC.Authorization.Users.Importing;
using GRC.TrainingManagement;
using Abp.Collections.Extensions;
using GRC.Common;
using GRC.DocumentControl.Dtos;
using GRC.Common.Dtos;
using NPOI.SS.Formula.Functions;
using PayPalCheckoutSdk.Orders;
using GRC.Inspection;
using Abp.Organizations;
using GRC.InternalAudit.Dtos;
using NUglify.Helpers;
using GRC.Authorization.Users.Profile.Dto;
using GRC.Storage;
using GRC.FileStorage;
using Abp.Timing;
using Microsoft.AspNetCore.Http;
using Microsoft.WindowsAzure.Storage.Blob;
using Newtonsoft.Json;
using DocumentFormat.OpenXml.Presentation;
using Abp.Localization;

namespace GRC.MRM
{
    [AbpAuthorize(AppPermissions.Pages_Todolists)]
    public class TodolistsAppService : GRCAppServiceBase, ITodolistsAppService
    {
        private readonly IRepository<Todolist> _todolistRepository;
        private readonly ITodolistsExcelExporter _todolistsExcelExporter;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IHostEnvironment _env;
        private readonly IEmailSender _emailSender;
        private readonly IStoreProcedureRepository _storeProcedureRepository;
        private readonly IRepository<ProjectFile> _projectFileRepository;
        private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;
        private readonly IUserEmailer _userEmailer;
        private readonly IAppNotifier _appNotifier;
        private readonly IRepository<GRC.DocumentControl.DocumentManagement> _documentManagementRepository;
        private readonly IRepository<RiskHazard> _riskHazardRepository;
        private readonly IRepository<RiskMitigation> _riskMitigationRepository;
        private readonly IRepository<ManagementOfChange> _managementOfChangeRepository;
        protected readonly IBackgroundJobManager BackgroundJobManager;
        private readonly IRepository<TodoAssignee> _todoAssigneeRepository;
        private readonly IRepository<ApplicationComments> _applicationCommentsRepository;
        private readonly IRepository<IncidentCollaboration> _incidentCollaborationRepository;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<ProjectFileWorkflow> _projectFileWorkflowRepository;
        private const int MaxProfilePictureBytes = 5242880; //5MB
        private readonly ITempFileCacheManager _tempFileCacheManager;
        private readonly IBlobMethods _blobMethods;
        private readonly UserManager _userManager;

        public IAsyncQueryableExecuter AsyncQueryableExecuter
        {
            get;
            set;
        }
        public TodolistsAppService(UserManager userManager, IBlobMethods blobMethods,ITempFileCacheManager tempFileCacheManager,IRepository<ProjectFileWorkflow> projectFileWorkflowRepository,IRepository<IncidentCollaboration> incidentCollaborationRepository, IRepository<ApplicationComments> applicationCommentsRepository, IRepository<TodoAssignee> todoAssigneeRepository, IBackgroundJobManager backgroundJobManager, IRepository<ManagementOfChange> managementOfChangeRepository, IRepository<ProjectFile> projectFileRepository, IRepository<RiskHazard> riskHazardRepository, IRepository<RiskMitigation> riskMitigationRepository, IRepository<GRC.DocumentControl.DocumentManagement> documentManagementRepository, IAppNotifier appNotifier, IUserEmailer userEmailer, IEmailSender emailSender, IStoreProcedureRepository storeProcedureRepository, IUnitOfWorkManager unitOfWorkManager, IHostEnvironment env, IRepository<Todolist> todolistRepository, ITodolistsExcelExporter todolistsExcelExporter, IRepository<User, long> lookup_userRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository)
        {
            _userManager = userManager;
            _tempFileCacheManager = tempFileCacheManager;
            _projectFileWorkflowRepository = projectFileWorkflowRepository;
            _incidentCollaborationRepository = incidentCollaborationRepository;
            _todolistRepository = todolistRepository;
            _todolistsExcelExporter = todolistsExcelExporter;
            _lookup_userRepository = lookup_userRepository;
            _env = env;
            _blobMethods = blobMethods;

            BackgroundJobManager = backgroundJobManager;
            _unitOfWorkManager = unitOfWorkManager;
            _userEmailer = userEmailer;
            _emailSender = emailSender;
            _appNotifier = appNotifier;
            _documentManagementRepository = documentManagementRepository;
            _storeProcedureRepository = storeProcedureRepository;
            _riskMitigationRepository = riskMitigationRepository;
            _riskHazardRepository = riskHazardRepository;
            _projectFileRepository = projectFileRepository;
            _managementOfChangeRepository = managementOfChangeRepository;
            _todoAssigneeRepository = todoAssigneeRepository;
            _applicationCommentsRepository = applicationCommentsRepository;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;

        }

        public async Task<PagedResultDto<GetTodolistForViewDto>> GetAllModule(GetAllTodolistsInput input)
        {

            var filteredTodolists = _todolistRepository.GetAll()
                         .Include(e => e.TodoAssignees)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Title), e => false || e.Description.Equals(input.Title, StringComparison.OrdinalIgnoreCase) || e.Title.Equals(input.TitleFilter, StringComparison.OrdinalIgnoreCase) || e.Title.Equals(input.Title, StringComparison.OrdinalIgnoreCase))
                       // .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                       // .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DueFrom), e => e.DueDate >= DateTime.Parse(input.DueFrom))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DueTo), e => e.DueDate <= DateTime.Parse(input.DueTo))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.From), e => e.CreationTime >= DateTime.Parse(input.From))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.To), e => e.CreationTime <= DateTime.Parse(input.To))
                         .WhereIf(input.Status != null, e => e.Status == input.Status)
                        .WhereIf(input.Priority != null, e => e.Priority == input.Priority)
                        .WhereIf(input.Assignedto != null, e => e.TodoAssignees.Any(d => d.UserId == input.Assignedto))
                        .WhereIf(input.Assignedby != null, e => e.CreatorUserId == input.Assignedby)
                        .WhereIf(input.MaxMasterRecordIdFilter != null, e => e.MasterRecordId == input.MaxMasterRecordIdFilter)
                        .WhereIf(input.MaxModuleIdFilter != null, e => e.ModuleId == input.MaxModuleIdFilter)
                        .Where(e => e.Type == null);

            var pagedAndFilteredTodolists = filteredTodolists
                .OrderBy(input.Sorting ?? "id desc")
                .PageBy(input);

            var todolists = from o in pagedAndFilteredTodolists
                            join o1 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o1.Id into j1
                            from s1 in j1.DefaultIfEmpty()

                            let Assignees = (from o7 in _todoAssigneeRepository.GetAll()
                                             join o51 in _lookup_userRepository.GetAll() on o7.UserId equals o51.Id
                                             where o.Id == o7.TodolistId
                                             select o51).ToList()


                            select new GetTodolistForViewDto()
                            {
                                Todolist = new TodolistDto
                                {
                                    Status = o.Status,
                                    Priority = o.Priority,
                                    Description = o.Description,
                                    Title = o.Title,
                                    ModuleId = o.ModuleId,
                                    Progress = o.Progress ?? 0,
                                    MasterRecordId = o.MasterRecordId,
                                    Id = o.Id,
                                    CreationTime = o.CreationTime,
                                    CreatorUserId = o.CreatorUserId,
                                    AssignedTo = o.AssignedTo,
                                    DueDate = o.DueDate,
                                    AutoCode = o.AutoCode
                                },
                                UserName = s1 == null || s1.FullName == null ? "" : s1.FullName.ToString(),
                                Assignees = ObjectMapper.Map<List<UserListDto>>(Assignees),
                                FileAttachedCount = _applicationCommentsRepository.GetAll().Where(c => (c.MasterRecordId == o.Id || c.MasterRecordId == o.MasterRecordId) && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Task && (c.Comment.Contains("[file]") || c.Comment.Contains("[image]"))).Count(),
                                CommentCount = _applicationCommentsRepository.GetAll().Where(c => (c.MasterRecordId == o.Id || c.MasterRecordId == o.MasterRecordId) && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Task).Count(),
                                //     SubTaskCount = o == null ? 0 : subTaskCounts.ContainsKey(o.Id) ? subTaskCounts[o.Id] : 0
                            };

            var totalCount = await filteredTodolists.CountAsync();

            return new PagedResultDto<GetTodolistForViewDto>(
                totalCount,
                await todolists.ToListAsync()
            );
        }

        public async Task<PagedResultDto<GetTodolistForViewDto>> GetModuleTodo(GetAllTodolistsInput input)
        {

            var filteredTodolists = _todolistRepository.GetAll()
                         .Include(e => e.TodoAssignees)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Title), e => false || e.Title.Contains(input.Title))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.DueFrom), e => e.DueDate >= DateTime.Parse(input.DueFrom))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DueTo), e => e.DueDate <= DateTime.Parse(input.DueTo))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.From), e => e.CreationTime >= DateTime.Parse(input.From))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.To), e => e.CreationTime <= DateTime.Parse(input.To))
                         .WhereIf(input.Status != null, e => e.Status == input.Status)
                        .WhereIf(input.Priority != null, e => e.Priority == input.Priority)
                        .WhereIf(input.Assignedto != null, e => e.TodoAssignees.Any(d => d.UserId == input.Assignedto))
                        .WhereIf(input.Assignedby != null, e => e.CreatorUserId == input.Assignedby)
                        .WhereIf(input.MaxMasterRecordIdFilter != null, e => e.MasterRecordId == input.MaxMasterRecordIdFilter)
                        .WhereIf(input.MaxModuleIdFilter != null, e => e.ModuleId == input.MaxModuleIdFilter)
                        .Where(e => e.Type == null && e.DueDate != null);

            var pagedAndFilteredTodolists = filteredTodolists
                .OrderBy(input.Sorting ?? "id desc")
                .PageBy(input);

            var todolists = from o in pagedAndFilteredTodolists
                            join o1 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o1.Id into j1
                            from s1 in j1.DefaultIfEmpty()

                            let Assignees = (from o7 in _todoAssigneeRepository.GetAll()
                                             join o51 in _lookup_userRepository.GetAll() on o7.UserId equals o51.Id
                                             where o.Id == o7.TodolistId
                                             select o51).ToList()


                            select new GetTodolistForViewDto()
                            {
                                Todolist = new TodolistDto
                                {
                                    Status = o.Status,
                                    Priority = o.Priority,
                                    Description = o.Description,
                                    Title = o.Title,
                                    ModuleId = o.ModuleId,
                                    Progress = o.Progress ?? 0,
                                    MasterRecordId = o.MasterRecordId,
                                    Id = o.Id,
                                    CreationTime = o.CreationTime,
                                    CreatorUserId = o.CreatorUserId,
                                    AssignedTo = o.AssignedTo,
                                    DueDate = o.DueDate,
                                    AutoCode = o.AutoCode
                                },
                                UserName = s1 == null || s1.FullName == null ? "" : s1.FullName.ToString(),
                                Assignees = ObjectMapper.Map<List<UserListDto>>(Assignees),
                                FileAttachedCount = _applicationCommentsRepository.GetAll().Where(c => (c.MasterRecordId == o.Id || c.MasterRecordId == o.MasterRecordId) && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Task && (c.Comment.Contains("[file]") || c.Comment.Contains("[image]"))).Count(),
                                CommentCount = _applicationCommentsRepository.GetAll().Where(c => (c.MasterRecordId == o.Id || c.MasterRecordId == o.MasterRecordId) && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Task).Count(),
                                //     SubTaskCount = o == null ? 0 : subTaskCounts.ContainsKey(o.Id) ? subTaskCounts[o.Id] : 0
                            };

            var totalCount = await filteredTodolists.CountAsync();

            return new PagedResultDto<GetTodolistForViewDto>(
                totalCount,
                await todolists.ToListAsync()
            );
        }

        public async Task<PagedResultDto<GetTodolistForViewDto>> GetAll(GetAllTodolistsInput input)
        {
            // Filter using GetFilteredTasks logic - support manager/subordinate access
            var currentUserId = AbpSession.UserId;
            
            // For "Assigned by me" filter, we need to show ALL tasks created by that user, not just limited ones
            List<int> userTodoIds;
            
            if (input.Assignedby.HasValue && input.Assignedby.Value == currentUserId.Value)
            {
                // "Assigned by me" - show ALL tasks created by current user
                userTodoIds = await _todolistRepository.GetAll()
                    .AsNoTracking()
                    .Where(t => t.CreatorUserId == currentUserId)
                    .Select(t => t.Id)
                    .ToListAsync();
            }
            else
            {
                // Determine which users' tasks to include (both primary and shared assignments)
                List<long> targetUserIds = new List<long>();
                
                if (input.Assignedto.HasValue)
                {
                    // If specific user is selected, show only their tasks
                    userTodoIds = await _todoAssigneeRepository.GetAll()
                        .AsNoTracking()
                        .Where(ta => ta.UserId == input.Assignedto.Value)
                        .Select(ta => ta.TodolistId)
                        .Where(id => id.HasValue)
                        .Select(id => id.Value)
                        .Distinct()
                        .ToListAsync();
                }
                else if (input.ShowAll)
                {
                    // Show All: Get ALL tasks where current user has ANY involvement
                    var currentUser = await _lookup_userRepository.GetAsync(currentUserId.Value);
                    var isAdmin = await _userManager.IsInRoleAsync(currentUser, Authorization.Roles.StaticRoleNames.Tenants.Admin);
                    
                    if (isAdmin)
                    {
                        // Admin can see all tasks in the system
                        userTodoIds = await _todolistRepository.GetAll()
                            .AsNoTracking()
                            .Select(t => t.Id)
                            .ToListAsync();
                    }
                    else
                    {
                        // Non-admin: Get ALL tasks where user has involvement
                        
                        // 1. Tasks assigned TO current user (I am assignee)
                        var assignedToMeIds = await _todoAssigneeRepository.GetAll()
                            .AsNoTracking()
                            .Where(ta => ta.UserId == currentUserId)
                            .Select(ta => ta.TodolistId)
                            .Where(id => id.HasValue)
                            .Select(id => id.Value)
                            .ToListAsync();
                        
                        // 2. Tasks created BY current user (I am assignor)
                        var assignedByMeIds = await _todolistRepository.GetAll()
                            .AsNoTracking()
                            .Where(t => t.CreatorUserId == currentUserId)
                            .Select(t => t.Id)
                            .ToListAsync();
                        
                        // 3. Tasks assigned to my subordinates (I am manager)
                        var currentUserIdString = currentUserId.ToString();
                        var subordinateIds = await _lookup_userRepository.GetAll()
                            .AsNoTracking()
                            .Where(u => u.ManagerId == currentUserId || 
                                       (!string.IsNullOrEmpty(u.ManagerIds) && 
                                        (u.ManagerIds == currentUserIdString || 
                                         u.ManagerIds.StartsWith(currentUserIdString + ",") ||
                                         u.ManagerIds.EndsWith("," + currentUserIdString) ||
                                         u.ManagerIds.Contains("," + currentUserIdString + ","))))
                            .Select(u => u.Id)
                            .ToListAsync();
                        
                        var subordinateTaskIds = await _todoAssigneeRepository.GetAll()
                            .AsNoTracking()
                            .Where(ta => subordinateIds.Contains((long)ta.UserId))
                            .Select(ta => ta.TodolistId)
                            .Where(id => id.HasValue)
                            .Select(id => id.Value)
                            .ToListAsync();
                        
                        // 4. Tasks where I have shared access (any task where I appear in TodoAssignees)
                        // This should be same as assignedToMeIds, but let's be comprehensive
                        var sharedTaskIds = await _todoAssigneeRepository.GetAll()
                            .AsNoTracking()
                            .Where(ta => ta.UserId == currentUserId)
                            .Select(ta => ta.TodolistId)
                            .Where(id => id.HasValue)
                            .Select(id => id.Value)
                            .ToListAsync();
                        
                        // 5. Tasks where I'm mentioned or involved in any capacity
                        // Get tasks where I'm either creator OR assignee OR managing subordinates
                        
                        // Combine all task IDs - comprehensive approach
                        userTodoIds = assignedToMeIds
                            .Union(assignedByMeIds)
                            .Union(subordinateTaskIds)
                            .Union(sharedTaskIds)
                            .Distinct()
                            .ToList();
                    }
                }
                else
                {
                    // Default: Show only current user's tasks (my tasks)
                    userTodoIds = await _todoAssigneeRepository.GetAll()
                        .AsNoTracking()
                        .Where(ta => ta.UserId == currentUserId)
                        .Select(ta => ta.TodolistId)
                        .Where(id => id.HasValue)
                        .Select(id => id.Value)
                        .Distinct()
                        .ToListAsync();
                }
            }
            
            Dictionary<int?, int> subTaskCounts = new Dictionary<int?, int>();

            subTaskCounts = await _todolistRepository.GetAll().Where(c => c.ParentId != null && c.TodoAssignees.Any(d => d.UserId != c.CreatorUserId))
              .GroupBy(x => x.ParentId)
              .Select(groupedRoles => new
              {
                  ParentId = groupedRoles.Key,
                  count = groupedRoles.Count()
              }).ToDictionaryAsync(x => x.ParentId, y => y.count);

            var filteredTodolists = _todolistRepository.GetAll()
                         .Include(e => e.TodoAssignees)
                        .Where(e => userTodoIds.Contains(e.Id))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Title), e => false || e.Title.Contains(input.Title))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DueFrom), e => e.DueDate >= DateTime.Parse(input.DueFrom))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DueTo), e => e.DueDate <= DateTime.Parse(input.DueTo))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.From), e => e.CreationTime >= DateTime.Parse(input.From))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.To), e => e.CreationTime <= DateTime.Parse(input.To))
                         .WhereIf(input.Status != null, e => e.Status == input.Status)
                        .WhereIf(input.Priority != null, e => e.Priority == input.Priority)
                        .WhereIf(input.MaxMasterRecordIdFilter != null, e => e.MasterRecordId == input.MaxMasterRecordIdFilter)
                        .WhereIf(input.MaxModuleIdFilter != null, e => e.ModuleId == input.MaxModuleIdFilter)
                        .Where(e =>  ((e.ParentId == null && (e.DueDate==null && e.ModuleId==6) && e.TodoAssignees.All(c => c.UserId != null)) || e.DueDate != null ));

            // Pre-fetch comment counts - optimized like in GetTasks
            var allComments = await _applicationCommentsRepository.GetAll()
                .AsNoTracking()
                .Where(c => c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Task)
                .Select(c => new { c.MasterRecordId, c.ModuleId, c.Comment })
                .ToListAsync();

            // Group and count in memory (after fetching minimal data)
            var commentData = allComments
                .GroupBy(c => new { c.MasterRecordId, c.ModuleId })
                .Select(g => new
                {
                    g.Key.MasterRecordId,
                    g.Key.ModuleId,
                    CommentCount = g.Count(),
                    FileAttachedCount = g.Count(c => c.Comment != null && (c.Comment.Contains("[file]") || c.Comment.Contains("[image]")))
                })
                .ToList();

            // Group comment data by MasterRecordId and ModuleId for efficient lookup
            var commentLookup = commentData.ToDictionary(
                x => $"{x.MasterRecordId}_{x.ModuleId}",
                x => new { x.CommentCount, x.FileAttachedCount });

            var pagedAndFilteredTodolists = filteredTodolists
                .OrderBy(input.Sorting ?? "id desc")
                .PageBy(input);

            var todolists = from o in pagedAndFilteredTodolists
                            join o1 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o1.Id into j1
                            from s1 in j1.DefaultIfEmpty()

                            let Assignees = (from o7 in _todoAssigneeRepository.GetAll()
                                             join o51 in _lookup_userRepository.GetAll() on o7.UserId equals o51.Id
                                             where o.Id == o7.TodolistId
                                             select o51).ToList()

                            let CommentKey = $"{o.Id}_{(int)GRC.Status.ModuleStatusNames.ChatModuleName.Task}"
                            let MasterRecordKey = $"{o.MasterRecordId}_{(int)GRC.Status.ModuleStatusNames.ChatModuleName.Task}"

                            select new GetTodolistForViewDto()
                            {
                                Todolist = new TodolistDto
                                {
                                    Status = o.Status,
                                    Priority = o.Priority,
                                    Description = o.Description,
                                    Title = o.Title,
                                    ModuleId = o.ModuleId,
                                    Progress = o.Progress ?? 0,
                                    MasterRecordId = o.MasterRecordId,
                                    Id = o.Id,
                                    CreationTime = o.CreationTime,
                                    CreatorUserId = o.CreatorUserId,
                                    AssignedTo = o.AssignedTo,
                                    DueDate = o.DueDate,
                                    AutoCode = o.AutoCode
                                },
                                UserName = s1 == null || s1.FullName == null ? "" : s1.FullName.ToString(),
                                Assignees = ObjectMapper.Map<List<UserListDto>>(Assignees),
                                FileAttachedCount = commentLookup.ContainsKey(CommentKey) ? commentLookup[CommentKey].FileAttachedCount :
                                                   commentLookup.ContainsKey(MasterRecordKey) ? commentLookup[MasterRecordKey].FileAttachedCount : 0,
                                CommentCount = commentLookup.ContainsKey(CommentKey) ? commentLookup[CommentKey].CommentCount :
                                              commentLookup.ContainsKey(MasterRecordKey) ? commentLookup[MasterRecordKey].CommentCount : 0,
                                SubTaskCount = o == null ? 0 : subTaskCounts.ContainsKey(o.Id) ? subTaskCounts[o.Id] : 0
                            };

            var totalCount = await filteredTodolists.CountAsync();

            return new PagedResultDto<GetTodolistForViewDto>(
                totalCount,
                await todolists.ToListAsync()
            );
        }

        public async Task<PagedResultDto<GetTodolistForViewDto>> GetSubTask(GetAllTodolistsInput input)
        {


            var filteredTodolists = _todolistRepository.GetAll()
                         .Include(e => e.TodoAssignees)
                        //	.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        //			.WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        //		.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        //			.WhereIf(input.MinDueDateFilter != null, e => e.DueDate >= input.MinDueDateFilter)
                        //				.WhereIf(input.MaxDueDateFilter != null, e => e.DueDate <= input.MaxDueDateFilter)
                        //					.WhereIf(input.MaxMasterRecordIdFilter != null, e => e.MasterRecordId == input.MaxMasterRecordIdFilter)
                        //					 .WhereIf(input.MaxMasterRecordIdFilter != null, e => e.ModuleId == input.MaxModuleIdFilter)
                        .Where(c => c.ParentId == input.Id && c.DueDate != null && c.TodoAssignees.Any(d => d.UserId != c.CreatorUserId));

            var pagedAndFilteredTodolists = filteredTodolists
                .OrderBy(input.Sorting ?? "id desc")
                .PageBy(input);

            var todolists = from o in pagedAndFilteredTodolists
                            join o1 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o1.Id into j1
                            from s1 in j1.DefaultIfEmpty()
                                //      where o.ParentId == null || o.TodoAssignees.Count() > 0 || (o.ParentId != null && o.TodoAssignees.Any(d => d.UserId != o.CreatorUserId))

                            let Assignees = (from o7 in _todoAssigneeRepository.GetAll()
                                             join o51 in _lookup_userRepository.GetAll() on o7.UserId equals o51.Id
                                             where o.Id == o7.TodolistId
                                             select o51).ToList()


                            select new GetTodolistForViewDto()
                            {
                                Todolist = new TodolistDto
                                {
                                    Status = o.Status,
                                    Priority = o.Priority,
                                    Description = o.Description,
                                    Title = o.Title,
                                    ModuleId = o.ModuleId,
                                    Progress = o.Progress ?? 0,
                                    MasterRecordId = o.MasterRecordId,
                                    Id = o.Id,
                                    CreationTime = o.CreationTime,
                                    CreatorUserId = o.CreatorUserId,
                                    AssignedTo = o.AssignedTo,
                                    DueDate = o.DueDate,
                                    AutoCode = o.AutoCode
                                },
                                UserName = s1 == null || s1.FullName == null ? "" : s1.FullName.ToString(),
                                Assignees = ObjectMapper.Map<List<UserListDto>>(Assignees),
                                //   FileAttachedCount = _applicationCommentsRepository.GetAll().Where(c => c.MasterRecordId == o.Id && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Task && (c.Comment.Contains("[file]") || c.Comment.Contains("[image]"))).Count(),
                                //   CommentCount = _applicationCommentsRepository.GetAll().Where(c => c.MasterRecordId == o.Id && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Task).Count(),
                            };

            var totalCount = await filteredTodolists.CountAsync();

            return new PagedResultDto<GetTodolistForViewDto>(
                totalCount,
                await todolists.ToListAsync()
            );
        }


        public async Task<List<GetTodolistForViewDto>> GetTasks()
        {
            // Filter for current user's tasks only
            var currentUserId = AbpSession.UserId;
            
            // 1. Pre-fetch subTaskCounts for current user's tasks - simplified for EF Core 3.1 compatibility
            var subTasksWithAssignees = await (from todo in _todolistRepository.GetAll().AsNoTracking()
                                              join assignee in _todoAssigneeRepository.GetAll().AsNoTracking()
                                                  on todo.Id equals assignee.TodolistId
                                              join parentAssignee in _todoAssigneeRepository.GetAll().AsNoTracking()
                                                  on todo.ParentId equals parentAssignee.TodolistId
                                              where todo.ParentId != null && assignee.UserId != todo.CreatorUserId &&
                                                    parentAssignee.UserId == currentUserId
                                              select new { todo.ParentId, todo.Id })
                                              .ToListAsync();
            
            var subTaskCounts = subTasksWithAssignees
                .GroupBy(x => x.ParentId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.Id).Distinct().Count());

            // 2. Pre-fetch assignees data for current user's tasks only
            var assigneesData = await (from ta in _todoAssigneeRepository.GetAll().AsNoTracking()
                                      join u in _lookup_userRepository.GetAll().AsNoTracking() on ta.UserId equals u.Id
                                      join userTask in _todoAssigneeRepository.GetAll().AsNoTracking()
                                          on ta.TodolistId equals userTask.TodolistId
                                      where userTask.UserId == currentUserId
                                      select new { ta.TodolistId, User = u })
                                      .ToListAsync();

            // 3. Pre-fetch comment counts - split into separate queries for EF Core 3.1 compatibility
            var allComments = await _applicationCommentsRepository.GetAll()
                .AsNoTracking()
                .Select(c => new { c.MasterRecordId, c.ModuleId, c.Comment })
                .ToListAsync();

            // Group and count in memory (after fetching minimal data)
            var commentData = allComments
                .GroupBy(c => new { c.MasterRecordId, c.ModuleId })
                .Select(g => new
                {
                    g.Key.MasterRecordId,
                    g.Key.ModuleId,
                    CommentCount = g.Count(),
                    FileAttachedCount = g.Count(c => c.Comment != null && (c.Comment.Contains("[file]") || c.Comment.Contains("[image]")))
                })
                .ToList();

            // Group assignees by TodolistId for efficient lookup
            var assigneesLookup = assigneesData.GroupBy(x => x.TodolistId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.User).ToList());

            // Group comment data by MasterRecordId and ModuleId for efficient lookup
            var commentLookup = commentData.ToDictionary(
                x => $"{x.MasterRecordId}_{x.ModuleId}",
                x => new { x.CommentCount, x.FileAttachedCount });

            // Get current user's task IDs from assignees
            var userTodoIds = assigneesData.Select(a => a.TodolistId).Distinct().ToList();

            // 4. Main query - filter for current user's tasks only
            var todos = await (from o in _todolistRepository.GetAll().AsNoTracking()
                              join u in _lookup_userRepository.GetAll().AsNoTracking()
                                  on o.CreatorUserId equals u.Id into userJoin
                              from user in userJoin.DefaultIfEmpty()
                              where userTodoIds.Contains(o.Id) &&
                                    ((o.ParentId == null && o.DueDate == null && o.ModuleId == 6) || o.DueDate != null)
                              select new { Todo = o, User = user })
                              .ToListAsync();

            // Get all todo IDs to fetch children
            var todoIds = todos.Select(t => t.Todo.Id).ToList();
            
            // Fetch children separately for EF Core 3.1 compatibility - use join instead of Any()
            var children = await (from child in _todolistRepository.GetAll().AsNoTracking()
                                 join assignee in _todoAssigneeRepository.GetAll().AsNoTracking()
                                     on child.Id equals assignee.TodolistId
                                 where child.ParentId != null && 
                                       todoIds.Contains(child.ParentId.Value) && 
                                       assignee.UserId != child.CreatorUserId
                                 select child)
                                 .Distinct()
                                 .ToListAsync();

            // Group children by ParentId for efficient lookup
            var childrenLookup = children.GroupBy(c => c.ParentId.Value)
                .ToDictionary(g => g.Key, g => g.ToList());

            // 5. Map to DTOs using pre-fetched data
            var result = todos.Select(item =>
            {
                var o = item.Todo;
                var user = item.User;
                var todoId = o.Id;
                var masterRecordId = o.MasterRecordId;
                var moduleId = o.ModuleId;

                // Get assignees from pre-fetched lookup
                var assignees = assigneesLookup.ContainsKey(todoId) ? assigneesLookup[todoId] : new List<User>();

                // Get comment data from pre-fetched lookup
                var commentKey = $"{todoId}_{moduleId}";
                var masterRecordKey = $"{masterRecordId}_{moduleId}";
                
                var commentInfo = commentLookup.ContainsKey(commentKey) ? commentLookup[commentKey] :
                                 commentLookup.ContainsKey(masterRecordKey) ? commentLookup[masterRecordKey] :
                                 new { CommentCount = 0, FileAttachedCount = 0 };

                return new GetTodolistForViewDto()
                {
                    Todolist = new TodolistDto
                    {
                        Status = o.Status,
                        Priority = o.Priority,
                        Description = o.Description,
                        Title = o.Title,
                        Favorite = o.Favorite,
                        ModuleId = moduleId,
                        Progress = o.Progress ?? 0,
                        MasterRecordId = masterRecordId,
                        Id = todoId,
                        CreationTime = o.CreationTime,
                        CreatorUserId = o.CreatorUserId,
                        AssignedTo = o.AssignedTo,
                        DueDate = o.DueDate,
                        AutoCode = o.AutoCode,
                        TenantId = o.TenantId,
                        ParentId = o.ParentId,
                        FilePath = o.FilePath,
                        Children = ObjectMapper.Map<List<TodolistDto>>(childrenLookup.ContainsKey(todoId) ? childrenLookup[todoId] : new List<Todolist>())
                    },
                    UserName = user?.FullName ?? "",
                    Assignees = ObjectMapper.Map<List<UserListDto>>(assignees),
                    FileAttachedCount = commentInfo.FileAttachedCount,
                    CommentCount = commentInfo.CommentCount,
                    SubTaskCount = subTaskCounts.ContainsKey(todoId) ? subTaskCounts[todoId] : 0
                };
            }).ToList();

            return result;
        }

        public async Task<List<GetTodolistForViewDto>> GetFilteredTasks(int? assignedBy, int? assignedTo, int? status, int? priority, DateTime? from, DateTime? to, DateTime? dueFrom, DateTime? dueTo, string title, bool showAllForManager = false)
        {
            var currentUserId = AbpSession.UserId;
            
            // Determine which users' tasks to include (both primary and shared assignments)
            List<long> targetUserIds = new List<long>();
            
            if (assignedTo.HasValue)
            {
                // If specific user is selected, show only their tasks
                targetUserIds.Add(assignedTo.Value);
            }
            else if (showAllForManager)
            {
                // Show All: Include tasks where current user is assignor, assignee, or manager with shared users
                var currentUserIdString = currentUserId.ToString();
                
                // Check if current user is admin
                var currentUser = await _lookup_userRepository.GetAsync(currentUserId.Value);
                var isAdmin = await _userManager.IsInRoleAsync(currentUser, Authorization.Roles.StaticRoleNames.Tenants.Admin);
                
                // Get subordinate user IDs with proper comma-separated string checking
                List<long> subordinateIds;
                
                if (isAdmin)
                {
                    // Admin can see all users' tasks
                    subordinateIds = await _lookup_userRepository.GetAll()
                        .AsNoTracking()
                        .Select(u => u.Id)
                        .ToListAsync();
                }
                else
                {
                    // Non-admin: Get subordinate user IDs with proper comma-separated string checking
                    subordinateIds = await _lookup_userRepository.GetAll()
                        .AsNoTracking()
                        .Where(u => u.ManagerId == currentUserId || 
                                   (!string.IsNullOrEmpty(u.ManagerIds) && 
                                    (u.ManagerIds == currentUserIdString || 
                                     u.ManagerIds.StartsWith(currentUserIdString + ",") ||
                                     u.ManagerIds.EndsWith("," + currentUserIdString) ||
                                     u.ManagerIds.Contains("," + currentUserIdString + ","))))
                        .Select(u => u.Id)
                        .ToListAsync();
                }
                
                // Include all relevant users: current user + subordinates
                targetUserIds.AddRange(subordinateIds);
                targetUserIds.Add(currentUserId.Value);
                
                // Also need to get tasks where current user is the creator (assignor) but not necessarily assigned
                // This will be handled in the main query below
            }
            else
            {
                // Default: Show only current user's tasks (both primary and shared)
                targetUserIds.Add(currentUserId.Value);
            }
            
            // 1. Pre-fetch subTaskCounts for filtered user's tasks - simplified for EF Core 3.1 compatibility
            var subTasksWithAssignees = await (from todo in _todolistRepository.GetAll().AsNoTracking()
                                              join assignee in _todoAssigneeRepository.GetAll().AsNoTracking()
                                                  on todo.Id equals assignee.TodolistId
                                              join parentAssignee in _todoAssigneeRepository.GetAll().AsNoTracking()
                                                  on todo.ParentId equals parentAssignee.TodolistId
                                              where todo.ParentId != null && assignee.UserId != todo.CreatorUserId &&
                                                    targetUserIds.Contains((long)assignee.UserId)
                                              select new { todo.ParentId, todo.Id })
                                              .ToListAsync();
            
            var subTaskCounts = subTasksWithAssignees
                .GroupBy(x => x.ParentId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.Id).Distinct().Count());

            // 2. Get task IDs where target users are assigned (tasks they are part of)
            var assignedTaskIds = await _todoAssigneeRepository.GetAll()
                .AsNoTracking()
                .Where(ta => targetUserIds.Contains((long)ta.UserId))
                .Select(ta => ta.TodolistId)
                .Distinct()
                .ToListAsync();
            
            // For Show All mode, also include tasks where current user is the creator (assignor)
            var createdTaskIds = new List<int?>();
            if (showAllForManager)
            {
                createdTaskIds = await _todolistRepository.GetAll()
                    .AsNoTracking()
                    .Where(t => t.CreatorUserId == currentUserId)
                    .Select(t => (int?)t.Id)
                    .ToListAsync();
            }
            
            // Combine both lists to get all relevant task IDs
            var targetTaskIds = assignedTaskIds.Union(createdTaskIds).Distinct().ToList();
            
            // 3. Get ALL assignees for those tasks (including external users not in targetUserIds)
            var assigneesData = await (from ta in _todoAssigneeRepository.GetAll().AsNoTracking()
                                      join u in _lookup_userRepository.GetAll().AsNoTracking() on ta.UserId equals u.Id
                                      where targetTaskIds.Contains(ta.TodolistId)
                                      select new { ta.TodolistId, User = u })
                                      .ToListAsync();

            // 4. Pre-fetch comment counts - split into separate queries for EF Core 3.1 compatibility
            var allComments = await _applicationCommentsRepository.GetAll()
                .AsNoTracking()
                .Select(c => new { c.MasterRecordId, c.ModuleId, c.Comment })
                .ToListAsync();

            // Group and count in memory (after fetching minimal data)
            var commentData = allComments
                .GroupBy(c => new { c.MasterRecordId, c.ModuleId })
                .Select(g => new
                {
                    g.Key.MasterRecordId,
                    g.Key.ModuleId,
                    CommentCount = g.Count(),
                    FileAttachedCount = g.Count(c => c.Comment != null && (c.Comment.Contains("[file]") || c.Comment.Contains("[image]")))
                })
                .ToList();

            // Group assignees by TodolistId for efficient lookup
            var assigneesLookup = assigneesData.GroupBy(x => x.TodolistId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.User).ToList());

            // Group comment data by MasterRecordId and ModuleId for efficient lookup
            var commentLookup = commentData.ToDictionary(
                x => $"{x.MasterRecordId}_{x.ModuleId}",
                x => new { x.CommentCount, x.FileAttachedCount });

            // 5. Build filtered query at database level - filter for specified user's tasks
            var baseQuery = _todolistRepository.GetAll()
                .AsNoTracking()
                .Where(o => targetTaskIds.Contains(o.Id) &&
                           ((o.ParentId == null && o.DueDate == null && o.ModuleId == 6) || o.DueDate != null));

            // Apply simple filters at database level
            if (assignedBy.HasValue)
                baseQuery = baseQuery.Where(o => o.CreatorUserId == assignedBy.Value);


            if (status.HasValue)
                baseQuery = baseQuery.Where(o => o.Status == status.Value);

            if (priority.HasValue)
                baseQuery = baseQuery.Where(o => o.Priority == priority.Value);

            if (from.HasValue)
                baseQuery = baseQuery.Where(o => o.CreationTime >= from.Value);

            if (to.HasValue)
                baseQuery = baseQuery.Where(o => o.CreationTime <= to.Value);

            if (dueFrom.HasValue && dueTo.HasValue)
                baseQuery = baseQuery.Where(o => o.DueDate >= dueFrom.Value && o.DueDate <= dueTo.Value);

            if (!string.IsNullOrEmpty(title))
                baseQuery = baseQuery.Where(o => 
                    o.Title.Contains(title) || o.Description.Contains(title));

            // Note: assignedTo filtering is already applied at the beginning by setting filterUserId

            // Execute main query
            var todos = await (from o in baseQuery
                              join u in _lookup_userRepository.GetAll().AsNoTracking()
                                  on o.CreatorUserId equals u.Id into userJoin
                              from user in userJoin.DefaultIfEmpty()
                              select new { Todo = o, User = user })
                              .ToListAsync();

            // User filtering already applied in the main query above

            // Get all todo IDs to fetch children
            var todoIds = todos.Select(t => t.Todo.Id).ToList();
            
            // Fetch children separately for EF Core 3.1 compatibility - use join instead of Any()
            var children = await (from child in _todolistRepository.GetAll().AsNoTracking()
                                 join assignee in _todoAssigneeRepository.GetAll().AsNoTracking()
                                     on child.Id equals assignee.TodolistId
                                 where child.ParentId != null && 
                                       todoIds.Contains(child.ParentId.Value) && 
                                       assignee.UserId != child.CreatorUserId
                                 select child)
                                 .Distinct()
                                 .ToListAsync();

            // Group children by ParentId for efficient lookup
            var childrenLookup = children.GroupBy(c => c.ParentId.Value)
                .ToDictionary(g => g.Key, g => g.ToList());

            // 5. Map to DTOs using pre-fetched data
            var result = todos.Select(item =>
            {
                var o = item.Todo;
                var user = item.User;
                var todoId = o.Id;
                var masterRecordId = o.MasterRecordId;
                var moduleId = o.ModuleId;

                // Get assignees from pre-fetched lookup
                var assignees = assigneesLookup.ContainsKey(todoId) ? assigneesLookup[todoId] : new List<User>();

                // Get comment data from pre-fetched lookup
                var commentKey = $"{todoId}_{moduleId}";
                var masterRecordKey = $"{masterRecordId}_{moduleId}";
                
                var commentInfo = commentLookup.ContainsKey(commentKey) ? commentLookup[commentKey] :
                                 commentLookup.ContainsKey(masterRecordKey) ? commentLookup[masterRecordKey] :
                                 new { CommentCount = 0, FileAttachedCount = 0 };

                return new GetTodolistForViewDto()
                {
                    Todolist = new TodolistDto
                    {
                        Status = o.Status,
                        Priority = o.Priority,
                        Description = o.Description,
                        Title = o.Title,
                        Favorite = o.Favorite,
                        ModuleId = moduleId,
                        Progress = o.Progress ?? 0,
                        MasterRecordId = masterRecordId,
                        Id = todoId,
                        CreationTime = o.CreationTime,
                        CreatorUserId = o.CreatorUserId,
                        AssignedTo = o.AssignedTo,
                        DueDate = o.DueDate,
                        AutoCode = o.AutoCode,
                        TenantId = o.TenantId,
                        ParentId = o.ParentId,
                        FilePath = o.FilePath,
                        Children = ObjectMapper.Map<List<TodolistDto>>(childrenLookup.ContainsKey(todoId) ? childrenLookup[todoId] : new List<Todolist>())
                    },
                    UserName = user?.FullName ?? "",
                    Assignees = ObjectMapper.Map<List<UserListDto>>(assignees),
                    FileAttachedCount = commentInfo.FileAttachedCount,
                    CommentCount = commentInfo.CommentCount,
                    SubTaskCount = subTaskCounts.ContainsKey(todoId) ? subTaskCounts[todoId] : 0
                };
            }).ToList();

            return result;

            //Dictionary<int?, int> subTaskCounts = new Dictionary<int?, int>();


            //subTaskCounts = await _todolistRepository.GetAll().Where(c => c.ParentId != null && c.TodoAssignees.Any(d => d.UserId != c.CreatorUserId))
            //  .GroupBy(x => x.ParentId)
            //  .Select(groupedRoles => new
            //  {
            //      ParentId = groupedRoles.Key,
            //      count = groupedRoles.Count()
            //  }).ToDictionaryAsync(x => x.ParentId, y => y.count);

            //var todolists = from o in _todolistRepository.GetAll().Include(c=>c.Children)
            //                join o1 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o1.Id into j1
            //                from s1 in j1.DefaultIfEmpty()
            //                    // Temparay comment khubaib  04/21/2025
            //                where ((o.ParentId == null && (o.DueDate == null && o.ModuleId == 6) && o.TodoAssignees.All(c => c.UserId != null))
            //                || o.DueDate != null) /*|| (o.ParentId != null && o.TodoAssignees.Any(d => d.UserId != o.CreatorUserId)*/
            //                //where (o.TodoAssignees.Count() != 0 &&
            //                //((o.ParentId == null && o.TodoAssignees.All(c => c.UserId != null)) ||
            //                //(o.DueDate != null && o.TodoAssignees.Any(d => d.UserId != o.CreatorUserId))))

            //                let Assignees = (from o7 in _todoAssigneeRepository.GetAll()
            //                                 join o51 in _lookup_userRepository.GetAll() on o7.UserId equals o51.Id
            //                                 where o.Id == o7.TodolistId
            //                                 select o51).ToList()

            //                select new GetTodolistForViewDto()
            //                {
            //                    Todolist = new TodolistDto
            //                    {
            //                        Status = o.Status,
            //                        Priority = o.Priority,
            //                        Description = o.Description,
            //                        Title = o.Title,
            //                        Favorite = o.Favorite,
            //                        ModuleId = o.ModuleId,
            //                        Progress = o.Progress ?? 0,
            //                        MasterRecordId = o.MasterRecordId,
            //                        Id = o.Id,
            //                        CreationTime = o.CreationTime,
            //                        CreatorUserId = o.CreatorUserId,
            //                        AssignedTo = o.AssignedTo,
            //                        DueDate = o.DueDate,
            //                        AutoCode = o.AutoCode,
            //                        TenantId = o.TenantId,
            //                        ParentId = o.ParentId,
            //                        Children=ObjectMapper.Map<List<TodolistDto>>(o.Children)

            //                    },
            //                    UserName = s1 == null || s1.FullName == null ? "" : s1.FullName.ToString(),
            //                    Assignees = ObjectMapper.Map<List<UserListDto>>(Assignees),
            //                    FileAttachedCount = _applicationCommentsRepository.GetAll().Where(c => (c.MasterRecordId == o.Id || c.MasterRecordId == o.MasterRecordId) && c.ModuleId == o.ModuleId && (c.Comment.Contains("[file]") || c.Comment.Contains("[image]"))).Count(),
            //                    CommentCount = _applicationCommentsRepository.GetAll().Where(c => (c.MasterRecordId == o.Id || c.MasterRecordId == o.MasterRecordId) && c.ModuleId == o.ModuleId).Count(),
            //                    SubTaskCount = o == null ? 0 : subTaskCounts.ContainsKey(o.Id) ? subTaskCounts[o.Id] : 0
            //                };
            //var ddd = await todolists.CountAsync();
            //return await todolists.ToListAsync();
        }


        public async Task<object> GetAllTodo(int TaskId, int ModuleId)
        {
            var UserTodo = (from o in await _todolistRepository.GetAllListAsync()
                            join o1 in await _lookup_userRepository.GetAllListAsync() on o.CreatorUserId equals o1.Id into j1
                            from s1 in j1.DefaultIfEmpty()
                            where o.MasterRecordId == TaskId && o.ModuleId == ModuleId && o.DueDate == null

                            let Assignees = (from o7 in _todoAssigneeRepository.GetAll()
                                             join o51 in _lookup_userRepository.GetAll() on o7.UserId equals o51.Id
                                             where o.Id == o7.TodolistId
                                             select o51).ToList()
                            select new GetTodolistForViewDto()
                            {
                                Todolist = new TodolistDto
                                {
                                    Title = o.Title,
                                    Description = o.Description,
                                    DueDate = o.DueDate,
                                    ModuleId = o.ModuleId,
                                    Status = o.Status,
                                    IsCompleted = o.IsCompleted,
                                    Id = o.Id,
                                    AssignedTo = o.AssignedTo,
                                    AutoCode = o.AutoCode
                                },
                                UserName = s1 == null || s1.FullName == null ? "" : s1.FullName.ToString(),
                                Assignees = ObjectMapper.Map<List<UserListDto>>(Assignees),

                            }).ToList();
            return UserTodo;

        }


        public async Task<List<MyTodolistDto>> GetMyTasks()
        {


            var todolists = from o in _todolistRepository.GetAll()
                                //     join o1 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o1.Id into j1
                                //     from s1 in j1.DefaultIfEmpty()
                            where o.Description != null && o.DueDate != null && o.TodoAssignees.Any(c => c.UserId == AbpSession.UserId)



                            select new MyTodolistDto()
                            {
                                Description = o.Description,

                                PriorityName = o.Priority == 1 ? "Low" : o.Priority == 2 ? "Medium" : o.Priority == 3 ? "High" : "Urgent",
                                //    CreationTime = o.CreationTime,
                                //    CreatorUserId = o.CreatorUserId,
                                DueDate = o.DueDate,
                            };
            //   UserName = s1 == null || s1.FullName == null ? "" : s1.FullName.ToString(),

            return await todolists.ToListAsync(); ;
        }


        public async Task<GetTodolistForViewDto> GetTodolistForView(int id)
        {
            var todolist = await _todolistRepository.GetAsync(id);

            var output = new GetTodolistForViewDto { Todolist = ObjectMapper.Map<TodolistDto>(todolist) };

            if (output.Todolist.AssignedTo != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Todolist.AssignedTo);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_Todolists_Edit)]
        public async Task<GetTodolistForEditOutput> GetTodolistForEdit(EntityDto input)
        {
            var todolist = await _todolistRepository.GetAll().Include(c => c.Children).ThenInclude(c => c.TodoAssignees).ThenInclude(c => c.UserFk).FirstOrDefaultAsync(c => c.Id == input.Id);
            
            var output = new GetTodolistForEditOutput { Todolist = ObjectMapper.Map<CreateOrEditTodolistDto>(todolist) };

            if (todolist.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document)
            {
                var documentManagement = (from pf in _projectFileRepository.GetAll()
                                          where pf.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document && pf.Id == (int)todolist.MasterRecordId
                                          select pf).FirstOrDefault();


                //var pfw = await _projectFileWorkflowRepository.FirstOrDefaultAsync(c => c.ProjectFileId == documentManagement.Id && c.UserId == AbpSession.UserId);
                //if (pfw != null)
                //{
                //    output.Todolist.Usability = pfw.Usability;
                //    output.Todolist.Purpose = pfw.Purpose;
                //    output.Todolist.Practicality = pfw.Practicality;
                //}
            }
            //if (output.Todolist.AssignedTo != null)
            //      {
            //          var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Todolist.AssignedTo);
            //          output.UserName = _lookupUser?.FullName?.ToString();
            //      }

            return output;
        }

        [UnitOfWork]
        public async Task<object> CreateOrEdit(CreateOrEditTodolistDto1 input)
        {
            int Id = 0;

            if (input.Id == null)
            {
                var todolist = ObjectMapper.Map<Todolist>(input);
                if (AbpSession.TenantId != null)
                {
                    todolist.TenantId = (int?)AbpSession.TenantId;
                }
                //Id = await _todolistRepository.InsertOrUpdateAndGetIdAsync(todolist);
                //var todolist = new Todolist(AbpSession.TenantId, input.AssignedTo, input.ParentId);
                todolist.Code = await GetNextChildCodeAsync(todolist.ParentId);
                Id = await _todolistRepository.InsertAndGetIdAsync(todolist);
                await CurrentUnitOfWork.SaveChangesAsync();
                ObjectMapper.Map<TodolistDto>(todolist);


                foreach (var itm in input.User)
                {
                    using (var unitOfWork = _unitOfWorkManager.Begin())
                    {
                        var user = await UserManager.GetUserByIdAsync((long)itm);
                        TodoAssignee todoAssignee = new TodoAssignee();
                        todoAssignee.TodolistId = Id;
                        todoAssignee.UserId = itm;
                        if (AbpSession.TenantId != null)
                        {
                            todoAssignee.TenantId = (int?)AbpSession.TenantId;
                        }
                        await _todoAssigneeRepository.InsertOrUpdateAsync(todoAssignee);
                        await _unitOfWorkManager.Current.SaveChangesAsync();

                        unitOfWork.Complete();
                        //  await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), input.Title, NotificationSeverity.Info);
                        if (input.ParentId != null && itm == AbpSession.UserId)
                        {
                          //  await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), input.Title, NotificationSeverity.Info);
                            await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), new LocalizableString("Title{0}", GRCConsts.LocalizationSourceName), new Dictionary<string, object> { { "0", input.Title } }, Abp.Notifications.NotificationSeverity.Info);

                        }
                        else
                        {
                            await BackgroundJobManager.EnqueueAsync<TaskNotificationJob, TaskNotificationJobArgs>(new TaskNotificationJobArgs
                            {
                                TenantId = (int?)AbpSession.TenantId,
                                Task = input,
                                UserId = itm,
                                NotificationType = 1,
                                SenderId = AbpSession.UserId
                            });
                        }
                    }




                }

                //            if (input.AssignedTo != null)
                //{
                ////	var user = await UserManager.GetUserByIdAsync(input.AssignedTo.Value);
                ////	await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), input.Title, NotificationSeverity.Info);
                //                await BackgroundJobManager.EnqueueAsync<TaskNotificationJob, TaskNotificationJobArgs>(new TaskNotificationJobArgs
                //                {
                //                    TenantId = (int?)AbpSession.TenantId,
                //                    Task = input,
                //                    SenderId = AbpSession.UserId
                //                });
                //            }
                if (input.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Risk)
                {

                    var total = await _riskMitigationRepository.FirstOrDefaultAsync(c => c.RiskHazardId == input.MasterRecordId && c.Description.Equals(todolist.Description));
                    if (total != null)
                    {
                        total.TaskAssigned = true;
                        await _riskMitigationRepository.UpdateAsync(total);
                    }
                }
                return todolist;

            }
            else
            {
                var todolist = await _todolistRepository.FirstOrDefaultAsync(c=>c.Id==(int)input.Id);

                if (input.IsCompleted)
                {
                    input.Status = 4;
                    input.Completiondate = DateTime.Now;

                }
                if (input.Status == 4)
                {
                    input.Progress = 100;
                    input.Completiondate = DateTime.Now;
                    input.IsCompleted = true;

                }
                if (input.Progress == 100)
                {
                    input.IsCompleted = true;
                    input.Completiondate = DateTime.Now;
                    input.Status = 4;
                }
                if (todolist.Status == 4)
                {
                    input.IsCompleted = false;
                    input.Progress = 0;


                }
                if(todolist.DueDate==null)
                {
                    input.Weightage = 2;
                }
                ObjectMapper.Map(input, todolist);
                // await _todoAssigneeRepository.HardDeleteAsync(c => c.TodolistId == input.Id);
                // await CurrentUnitOfWork.SaveChangesAsync();

                foreach (var itm in input.User)
                {
                    using (var unitOfWork = _unitOfWorkManager.Begin())
                    {
                        //if(usersData.Contains(input)
                        var userData = await _todoAssigneeRepository.FirstOrDefaultAsync(x => x.UserId == itm && x.TodolistId == input.Id);
                        if (userData == null)
                        {
                            var user = await UserManager.GetUserByIdAsync((long)itm);
                            TodoAssignee todoAssignee = new TodoAssignee();
                            todoAssignee.TodolistId = input.Id;
                            todoAssignee.UserId = itm;
                            if (AbpSession.TenantId != null)
                            {
                                todoAssignee.TenantId = (int?)AbpSession.TenantId;
                            }
                            await _todoAssigneeRepository.InsertOrUpdateAsync(todoAssignee);
                            await _unitOfWorkManager.Current.SaveChangesAsync();

                           // await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), input.Title, NotificationSeverity.Info);
                            await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), new LocalizableString("Title{0}", GRCConsts.LocalizationSourceName), new Dictionary<string, object> { { "0", input.Title } }, Abp.Notifications.NotificationSeverity.Info);

                            if (input.ParentId != null && itm == AbpSession.UserId)
                            {
                                //await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), input.Title, NotificationSeverity.Info);
                                await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), new LocalizableString("Title{0}", GRCConsts.LocalizationSourceName), new Dictionary<string, object> { { "0", input.Title } }, Abp.Notifications.NotificationSeverity.Info);

                            }
                            else
                            {
                                await BackgroundJobManager.EnqueueAsync<TaskNotificationJob, TaskNotificationJobArgs>(new TaskNotificationJobArgs
                                {
                                    TenantId = (int?)AbpSession.TenantId,
                                    Task = input,
                                    UserId = itm,
                                    NotificationType = 1,
                                    SenderId = AbpSession.UserId
                                });
                            }

                        }
                        unitOfWork.Complete();

                    }


                }


                await CurrentUnitOfWork.SaveChangesAsync();
                if (input.Status == 4 && input.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.MOC)
                {
                    var user = await UserManager.GetUserByIdAsync(todolist.CreatorUserId.Value);
                    todolist.IsCompleted = true;
                  //  await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), todolist.Title + " (This task is completed)", NotificationSeverity.Info);
                    await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), new LocalizableString("{0}Thistaskiscompleted", GRCConsts.LocalizationSourceName), new Dictionary<string, object> { { "0", todolist.Title } }, Abp.Notifications.NotificationSeverity.Info);

                    var moc = (from m in _managementOfChangeRepository.GetAll()
                               where m.Id == input.MasterRecordId && input.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.MOC
                               select m).FirstOrDefault();
                    moc.IsApproved = 4;
                    await _managementOfChangeRepository.UpdateAsync(moc);


                }
                else if (input.Status == 4)
                {
                    var user = await UserManager.GetUserByIdAsync(todolist.CreatorUserId.Value);

                    todolist.IsCompleted = true;
                    todolist.Completiondate = DateTime.Now;

                   // await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), todolist.Title + " (This task is completed)", NotificationSeverity.Info);
                    await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), new LocalizableString("{0}Thistaskiscompleted", GRCConsts.LocalizationSourceName), new Dictionary<string, object> { { "0", todolist.Title } }, Abp.Notifications.NotificationSeverity.Info);

                }
                Id = input.Id.Value;
                if (input.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document)
                {
                    var total = (from td in _todolistRepository.GetAll()
                                 where td.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document && td.MasterRecordId == input.MasterRecordId
                                 select td).Count();
                    var comp = (from td in _todolistRepository.GetAll()
                                where td.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document && td.MasterRecordId == input.MasterRecordId && td.IsCompleted == true
                                select td).Count();
                    var progress = (comp * 100) / total;
                    var documentManagement = (from pf in _projectFileRepository.GetAll()
                                              where pf.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document && pf.Id == (int)input.MasterRecordId
                                              select pf).FirstOrDefault();
                    documentManagement.Progress = progress;
                    await _projectFileRepository.UpdateAsync(documentManagement);

                    //var pfw = await _projectFileWorkflowRepository.FirstOrDefaultAsync(c => c.ProjectFileId == documentManagement.Id && c.UserId == AbpSession.UserId);
                    //pfw.Usability =input.Usability;
                    //pfw.Purpose = input.Purpose;
                    //pfw.Practicality= input.Practicality;
                    //await _projectFileWorkflowRepository.UpdateAsync(pfw);
                }

                return todolist;

            }

        }

        public async Task UploadImage(UpdateProfilePictureInput input)
        {


            byte[] byteArray;

            var imageBytes = _tempFileCacheManager.GetFile(input.FileToken);

            if (imageBytes == null)
            {
                throw new UserFriendlyException("There is no such image file with the token: " + input.FileToken);
            }

            byteArray = imageBytes;

            if (byteArray.Length > MaxProfilePictureBytes)
            {
                throw new UserFriendlyException(L("ResizedProfilePicture_Warn_SizeLimit",
                    AppConsts.ResizedMaxProfilePictureBytesUserFriendlyValue));
            }

            var OU = await _todolistRepository.FirstOrDefaultAsync((int)input.Id);

            var URL = await UploadDocument(byteArray, "/Task/"+ OU.AutoCode,input.FileName,input.FileExtention,input.ContentType);

            OU.FilePath = URL;
            await _todolistRepository.UpdateAsync(OU);

        }

        public async Task<string> UploadDocument(byte[] files,string documentFolder,string FileName,string FileExtention,string ContentType)
        {
            var URL = "";

            //https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
            // Connect to Azure
            var container = await _blobMethods.SetUpContainer();

                    FileName = documentFolder + "/" + FileName + FileExtention;

                    var DisplayString = L("DocumentUploadedBy", UserManager.GetUserById((long)AbpSession.UserId).FullName, Clock.Now.ToLocalTime().ToString("ddd d MMM yyyy H:mm"));
                    var MediaType = ContentType;


                    // post to BlobStorage
                    var metaData = new Dictionary<string, string>();
                    metaData.Add("MediaType", MediaType);
                    metaData.Add("TenantId", AbpSession.TenantId.ToString());
                    metaData.Add("UserId", AbpSession.UserId.ToString());
                    metaData.Add("DisplayString", DisplayString);
                    metaData.Add("DocumentFolder", documentFolder);

                    var blob = await _blobMethods.UploadFromByteArray(files, FileName, MediaType, metaData, "no-cache");

                    // Get a reference to a blob 
                    CloudBlockBlob blockBlob = container.GetBlockBlobReference(FileName);
                    URL = blob.Uri.ToString();
              
            return URL;
        }

        public async Task<GetApplicationCommentsForViewDto> GetApplicationCommentsForView(int id)
        {
            var applicationComments = await _applicationCommentsRepository.GetAsync(id);

            var output = new GetApplicationCommentsForViewDto { ApplicationComments = ObjectMapper.Map<ApplicationCommentsDto>(applicationComments) };

            if (output.ApplicationComments.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ApplicationComments.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            if (output.ApplicationComments.TargetUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ApplicationComments.TargetUserId);
            }

            return output;
        }



        [AbpAuthorize(AppPermissions.Pages_Todolists_Create)]
        protected virtual async Task Create(CreateOrEditTodolistDto1 input)
        {
            var todolist = ObjectMapper.Map<Todolist>(input);


            if (AbpSession.TenantId != null)
            {
                todolist.TenantId = (int?)AbpSession.TenantId;
            }


            await _todolistRepository.InsertAsync(todolist);
        }

        [UnitOfWork]
        public async Task<object> Update(CreateOrEditTodolistDto1 input)
        {
            var todolist = await _todolistRepository.FirstOrDefaultAsync((int)input.Id);

            if (todolist.ModuleId != (int)GRC.Status.ModuleStatusNames.ChatModuleName.Checklist)
            {
                var user = await UserManager.GetUserByIdAsync(todolist.CreatorUserId.Value);

                if (todolist.Status == 4)
                {
                    todolist.IsCompleted = false;
                    todolist.Progress = 0;

                  //  await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), todolist.Title + " (This task is open again)", NotificationSeverity.Info);
                    await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), new LocalizableString("{0}Thistaskisopenagain", GRCConsts.LocalizationSourceName), new Dictionary<string, object> { { "0", todolist.Title } }, Abp.Notifications.NotificationSeverity.Info);

                }
                todolist.Status = input.Status;
                if (input.Status == 4 && todolist.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.MOC)
                {
                    todolist.IsCompleted = true;
                   // await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), todolist.Title + " (This task is completed)", NotificationSeverity.Info);
                    await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), new LocalizableString("{0}Thistaskiscompleted", GRCConsts.LocalizationSourceName), new Dictionary<string, object> { { "0", todolist.Title } }, Abp.Notifications.NotificationSeverity.Info);



                    var moc = (from m in _managementOfChangeRepository.GetAll()
                               where m.Id == todolist.MasterRecordId && todolist.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.MOC
                               select m).FirstOrDefault();
                    if (moc != null)
                    {
                        moc.IsApproved = 4;
                        await _managementOfChangeRepository.UpdateAsync(moc);
                    }

                }
                else if (input.Status == 4)
                {
                    todolist.IsCompleted = true;
                    todolist.Progress = 100;

                  //  await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), todolist.Title + " (This task is completed)", NotificationSeverity.Info);
                    await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), new LocalizableString("{0}Thistaskiscompleted", GRCConsts.LocalizationSourceName), new Dictionary<string, object> { { "0", todolist.Title } }, Abp.Notifications.NotificationSeverity.Info);
                }

                //await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), todolist.Title + " (This task is completed)", NotificationSeverity.Info);


                await _todolistRepository.UpdateAsync(todolist);
                await CurrentUnitOfWork.SaveChangesAsync();

            }
            else
            {
                throw new UserFriendlyException("You didnt consent to read the document");

            }

            if (todolist.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document)
            {
                var total = (from td in _todolistRepository.GetAll()
                             where td.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document && td.MasterRecordId == todolist.MasterRecordId
                             select td).Count();
                var comp = (from td in _todolistRepository.GetAll()
                            where td.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document && td.MasterRecordId == todolist.MasterRecordId && td.IsCompleted == true
                            select td).Count();
                var progress = (comp * 100) / total;
                var documentManagement = (from pf in _projectFileRepository.GetAll()
                                          where pf.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document && pf.Id == (int)todolist.MasterRecordId
                                          select pf).FirstOrDefault();
                if (documentManagement != null)
                {
                    documentManagement.Progress = progress;
                    await _projectFileRepository.UpdateAsync(documentManagement);

                    var pfw = await _projectFileWorkflowRepository.FirstOrDefaultAsync(c => c.ProjectFileId == documentManagement.Id && c.UserId == AbpSession.UserId);
                    pfw.Usability = input.Usability ?? 0;
                    pfw.Purpose = input.Purpose ?? 0;
                    pfw.Practicality = input.Practicality ?? 0;
                    await _projectFileWorkflowRepository.UpdateAsync(pfw);
                }
            }

            return await _todolistRepository.FirstOrDefaultAsync(c=>c.Id==todolist.ParentId);
        }

        [UnitOfWork]
        public async Task UpdateProgress(CreateOrEditTodolistDto1 input)
        {
            var todolist = await _todolistRepository.FirstOrDefaultAsync((int)input.Id);
            todolist.Progress = input.Progress;
            if (input.Progress == 100)
            {
                todolist.IsCompleted = true;
                todolist.Status = 4;
                todolist.Completiondate = DateTime.Now;

                var user = await UserManager.GetUserByIdAsync(todolist.CreatorUserId.Value);
             //   await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), todolist.Title + " (This task is completed)", NotificationSeverity.Info);
                await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), new LocalizableString("{0}Thistaskiscompleted", GRCConsts.LocalizationSourceName), new Dictionary<string, object> { { "0", todolist.Title } }, Abp.Notifications.NotificationSeverity.Info);

            }
            await _todolistRepository.UpdateAsync(todolist);
            await CurrentUnitOfWork.SaveChangesAsync();

        }

        public async Task UpdateFavorite(UpdateFavorite input)
        {

            var todolist = await _todolistRepository.FirstOrDefaultAsync((int)input.Id);
            todolist.Favorite = input.Favorite;
            await _todolistRepository.UpdateAsync(todolist);


        }

        [UnitOfWork]
        public async Task<object> UpdateWeightage(UpdateWeightage input)
        {

            var todolist = await _todolistRepository.FirstOrDefaultAsync((int)input.Id);
            todolist.Weightage = input.Weightage;
            await _todolistRepository.UpdateAsync(todolist);
            return await _todolistRepository.FirstOrDefaultAsync(c => c.Id == todolist.ParentId);


        }

        public async Task<List<TodolistDto>> GetTodoTree(int Id)
        {

            var parameters = new SqlParameter[] {
                new  SqlParameter("@StartId", Id)
            };
            var data = ObjectMapper.Map<List<TodolistDto>>(await _storeProcedureRepository.GetStoreProcedureService("GetTodoTree", parameters));
            return data;

        }

        public async Task AddDocTask(CreateOrEditTodolistDto1 input)
        {
            foreach (var itm in input.UserIds)
            {
                var todolist = (from td in _todolistRepository.GetAll()
                                join a in _todoAssigneeRepository.GetAll() on td.Id equals a.TodolistId
                                where td.MasterRecordId == input.MasterRecordId
                                && td.ModuleId == input.ModuleId
                               && a.UserId == itm
                                select td).Count();
                if (todolist == 0)
                {
                    var todo = new Todolist();
                    todo.Title = input.Title;
                    todo.MasterRecordId = (int)input.MasterRecordId;
                    todo.ModuleId = (int)input.ModuleId;
                    todo.Description = input.Description;
                    todo.Status = 1;
                    //		todo.AssignedTo = itm;
                    if (AbpSession.TenantId != null)
                    {
                        todo.TenantId = (int?)AbpSession.TenantId;
                    }
                    //Id = await _todolistRepository.InsertOrUpdateAndGetIdAsync(todolist);
                    //var todolist = new Todolist(AbpSession.TenantId, input.AssignedTo, input.ParentId);
                    todo.Code = await GetNextChildCodeAsync(todo.ParentId);
                    await _todolistRepository.InsertAsync(todo);
                    await CurrentUnitOfWork.SaveChangesAsync();

                    using (var unitOfWork = _unitOfWorkManager.Begin())
                    {
                        //if(usersData.Contains(input)
                        //   var userData = await _todoAssigneeRepository.FirstOrDefaultAsync(x => x.UserId == itm && x.TodolistId == todo.Id);
                        //     if (userData == null)
                        //     {
                        var user = await UserManager.GetUserByIdAsync((long)itm);
                        TodoAssignee todoAssignee = new TodoAssignee();
                        todoAssignee.TodolistId = todo.Id;
                        todoAssignee.UserId = itm;
                        if (AbpSession.TenantId != null)
                        {
                            todoAssignee.TenantId = (int?)AbpSession.TenantId;
                        }
                        await _todoAssigneeRepository.InsertOrUpdateAsync(todoAssignee);
                        await _unitOfWorkManager.Current.SaveChangesAsync();

                     //   await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), input.Title, NotificationSeverity.Info);
                        await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), new LocalizableString("Title{0}", GRCConsts.LocalizationSourceName), new Dictionary<string, object> { { "0", input.Title } }, Abp.Notifications.NotificationSeverity.Info);

                        await BackgroundJobManager.EnqueueAsync<TaskNotificationJob, TaskNotificationJobArgs>(new TaskNotificationJobArgs
                        {
                            TenantId = (int?)AbpSession.TenantId,
                            Task = input,
                            UserId = itm,
                            NotificationType = 1,
                            SenderId = AbpSession.UserId
                        });


                        //   }
                        unitOfWork.Complete();

                    }

                  
                }

            }
            var total = (from td in _todolistRepository.GetAll()
                         where td.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document && td.MasterRecordId == input.MasterRecordId
                         select td).Count();
            var comp = (from td in _todolistRepository.GetAll()
                        where td.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document && td.MasterRecordId == input.MasterRecordId && td.IsCompleted == true
                        select td).Count();
            var progress = (comp * 100) / total;
            var documentManagement = (from pf in _projectFileRepository.GetAll()
                                      where pf.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document && pf.Id == (int)input.MasterRecordId
                                      select pf).FirstOrDefault();
            documentManagement.Progress = progress;
            await _projectFileRepository.UpdateAsync(documentManagement);

        }

        public async Task AddIncidentTask(CreateOrEditTodolistDto1 input)
        {
            foreach (var itm in input.UserIds)
            {
                var todolist = (from td in _todolistRepository.GetAll()
                                join a in _todoAssigneeRepository.GetAll() on td.Id equals a.TodolistId
                                where td.MasterRecordId == input.MasterRecordId
                                && td.ModuleId == input.ModuleId
                                && td.Type == 1
                               && a.UserId == itm
                                select td).Count();
                if (todolist == 0)
                {
                    var todo = new Todolist();
                    todo.Title = input.Title;
                    todo.MasterRecordId = (int)input.MasterRecordId;
                    todo.ModuleId = (int)input.ModuleId;
                    todo.Description = input.Description;
                    todo.Status = 1;
                    todo.Type = input.Type;
                    if (AbpSession.TenantId != null)
                    {
                        todo.TenantId = (int?)AbpSession.TenantId;
                    }
                    //Id = await _todolistRepository.InsertOrUpdateAndGetIdAsync(todolist);
                    //var todolist = new Todolist(AbpSession.TenantId, input.AssignedTo, input.ParentId);
                    todo.Code = await GetNextChildCodeAsync(todo.ParentId);
                    await _todolistRepository.InsertAsync(todo);
                    await CurrentUnitOfWork.SaveChangesAsync();

                    using (var unitOfWork = _unitOfWorkManager.Begin())
                    {
                        //if(usersData.Contains(input)
                        //   var userData = await _todoAssigneeRepository.FirstOrDefaultAsync(x => x.UserId == itm && x.TodolistId == todo.Id);
                        //     if (userData == null)
                        //     {
                        var user = await UserManager.GetUserByIdAsync((long)itm);
                        TodoAssignee todoAssignee = new TodoAssignee();
                        todoAssignee.TodolistId = todo.Id;
                        todoAssignee.UserId = itm;
                        if (AbpSession.TenantId != null)
                        {
                            todoAssignee.TenantId = (int?)AbpSession.TenantId;
                        }
                        await _todoAssigneeRepository.InsertOrUpdateAsync(todoAssignee);
                        await _unitOfWorkManager.Current.SaveChangesAsync();

                      //  await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), input.Title, NotificationSeverity.Info);
                        await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), new LocalizableString("Title{0}", GRCConsts.LocalizationSourceName), new Dictionary<string, object> { { "0", input.Title } }, Abp.Notifications.NotificationSeverity.Info);

                        await BackgroundJobManager.EnqueueAsync<TaskNotificationJob, TaskNotificationJobArgs>(new TaskNotificationJobArgs
                        {
                            TenantId = (int?)AbpSession.TenantId,
                            Task = input,
                            UserId = itm,
                            NotificationType = 1,
                            SenderId = AbpSession.UserId
                        });


                        //   }
                        unitOfWork.Complete();

                    }
                }

            }
            //var total = (from td in _todolistRepository.GetAll()
            //             where td.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Incident && td.MasterRecordId == input.MasterRecordId
            //             select td).Count();
            //var comp = (from td in _todolistRepository.GetAll()
            //            where td.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Incident && td.MasterRecordId == input.MasterRecordId && td.IsCompleted == true
            //            select td).Count();
            //var progress = (comp * 100) / total;


        }

        [UnitOfWork]
        public async Task<object> UpdateTaskProgress(EntityDto input)
        {
            return await _todolistRepository.FirstOrDefaultAsync(c => c.Id == (int)input.Id);
        //    return await _todolistRepository.FirstOrDefaultAsync(c=>c.Id==todolist.ParentId);
         
        }

        public async Task updateTaskHistory(UpdateHistory input)
        {

            var todolist = await _todolistRepository.FirstOrDefaultAsync((int)input.Id);
            var taskHistory = todolist.TaskHistory != null
       ? JsonConvert.DeserializeObject<List<HistoryItem>>(todolist.TaskHistory)
       : new List<HistoryItem>();

            // 3. Add the new history entry
            foreach(var itm in input.TaskHistory)
            { 
                taskHistory.Add(new HistoryItem
                {
                    Time = itm.Time,
                    Duration = itm.Duration,
                    Description = itm.Description
                });
        }
            todolist.TaskHistory = JsonConvert.SerializeObject(taskHistory);
            await _todolistRepository.UpdateAsync(todolist);


        }
       



        [AbpAuthorize(AppPermissions.Pages_Todolists_Delete)]
        public async Task Delete(EntityDto input)
        {
            var todolist = await _todolistRepository.FirstOrDefaultAsync((int)input.Id);
            if (todolist.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Risk)
            {
                using (_unitOfWorkManager.Current.DisableFilter(AbpDataFilters.SoftDelete))
                {

                    //var mitigation = _riskMitigationRepository.GetAll()
                    //    .Where(m => _riskHazardRepository.GetAll().Any(h => h.Id == todolist.MasterRecordId && h.Id == m.RiskHazardId) &&
                    //                (Fuzz.Ratio(m.Description, "Environmental Monitoring") > 80 ||
                    //                 Fuzz.Ratio(m.Description, "Regular environmental monitoring to be conducted to identify any signs of contamination and take immediate corrective action in distillation plant") > 80))
                    //    .FirstOrDefault();
                    var mitigation = (from h in _riskHazardRepository.GetAll()
                                      join m in _riskMitigationRepository.GetAll() on h.Id equals m.RiskHazardId
                                      where h.Id == todolist.MasterRecordId && (m.Description.Contains(todolist.Description) || m.Description.Contains(todolist.Title))
                                      select m).FirstOrDefault();
                    if (mitigation != null)
                    {
                        mitigation.TaskAssigned = false;
                        await _riskMitigationRepository.UpdateAsync(mitigation);
                    }
                }
               
                
            }
            if(todolist.ParentId==null)
            await _todolistRepository.DeleteAsync(c => c.ParentId == input.Id);
            else
             await _todolistRepository.DeleteAsync(c => c.ParentId == input.Id);

            await _todolistRepository.DeleteAsync(input.Id);
        }


        public async Task<List<long?>> GetAllUserForTableDropdown(int TaskId)
        {
            return await (from ssr in _todoAssigneeRepository.GetAll()
                          where ssr.TodolistId == TaskId
                          select ssr.UserId).ToListAsync();

        }
        //      public async Task<List<TodolistDto>> GetTasks()
        //{
        //	var Tasks = ObjectMapper.Map<List<TodolistDto>>(_todolistRepository.GetAll()
        //													 .Include(e => e.TodoAssignees)
        //													 .Where(c => (c.ParentId == null) || (c.Parent != null && c.TodoAssignees.Any(d => d.UserId == c.CreatorUserId))));

        //														 //	   where /*at.AssignedTo == AbpSession.UserId.Value &&*/ at.ModuleId != 2
        //													 //.Select(c=>c).ToList());
        //	return Tasks;
        //}


        public async Task CreateList(List<CreateOrEditTodolistDto1> input)
        {
            var percentage = 100 / input.Count;
            foreach (var obj in input)
            {
                var todolist = ObjectMapper.Map<Todolist>(obj);


                if (AbpSession.TenantId != null)
                {
                    todolist.TenantId = (int?)AbpSession.TenantId;
                }
                todolist.Code = await GetNextChildCodeAsync(todolist.ParentId);
                todolist.WeightagePercentage = percentage;

                await _todolistRepository.InsertAsync(todolist);

                await _unitOfWorkManager.Current.SaveChangesAsync();

                TodoAssignee todoAssignee = new TodoAssignee();
                todoAssignee.TodolistId = todolist.Id;
                todoAssignee.UserId = todolist.AssignedTo;
                if (AbpSession.TenantId != null)
                {
                    todoAssignee.TenantId = (int?)AbpSession.TenantId;
                }
                await _todoAssigneeRepository.InsertAsync(todoAssignee);
                await CurrentUnitOfWork.SaveChangesAsync();

            }
        }

        public async Task<FileDto> GetTodolistsToExcel(GetAllTodolistsForExcelInput input)
        {

            var filteredTodolists = _todolistRepository.GetAll()
                        .Include(e => e.AssignedToFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(input.MinDueDateFilter != null, e => e.DueDate >= input.MinDueDateFilter)
                        .WhereIf(input.MaxDueDateFilter != null, e => e.DueDate <= input.MaxDueDateFilter)
                        .WhereIf(input.MinTaskIdFilter != null, e => e.ModuleId >= input.MinTaskIdFilter)
                        .WhereIf(input.MaxTaskIdFilter != null, e => e.ModuleId <= input.MaxTaskIdFilter)
                        .WhereIf(input.MinProgressFilter != null, e => e.Progress >= input.MinProgressFilter)
                        .WhereIf(input.MaxProgressFilter != null, e => e.Progress <= input.MaxProgressFilter)
                        .WhereIf(input.IsCompletedFilter > -1, e => (input.IsCompletedFilter == 1 && e.IsCompleted) || (input.IsCompletedFilter == 0 && !e.IsCompleted))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssignedToFk != null && e.AssignedToFk.Name == input.UserNameFilter);

            var query = (from o in filteredTodolists
                         join o1 in _lookup_userRepository.GetAll() on o.AssignedTo equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         select new GetTodolistForViewDto()
                         {
                             Todolist = new TodolistDto
                             {
                                 Title = o.Title,
                                 Description = o.Description,
                                 DueDate = o.DueDate,
                                 ModuleId = o.ModuleId,
                                 Status = o.Status,
                                 IsCompleted = o.IsCompleted,
                                 Id = o.Id,
                                 Priority = o.Priority,
                                 Progress = (int)o.Progress,
                                 CreationTime = o.CreationTime,
                                 CreatorUserId = o.CreatorUserId,
                                 AssignedTo = o.AssignedTo,
                                 AutoCode = o.AutoCode
                             },
                             UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
                         });


            var todolistListDtos = await query.ToListAsync();

            return _todolistsExcelExporter.ExportToFile(todolistListDtos);
        }


        [AbpAuthorize(AppPermissions.Pages_Todolists)]
        public async Task<List<TodolistUserLookupTableDto>> GetAllUserForTableDropdown()
        {
            var currentUserId = AbpSession.UserId.Value;
            var currentUserIdString = currentUserId.ToString();
            
            // Check if current user is admin
            var currentUser = await _lookup_userRepository.GetAsync(currentUserId);
            var isAdmin = await _userManager.IsInRoleAsync(currentUser, Authorization.Roles.StaticRoleNames.Tenants.Admin);
            
            IQueryable<User> usersQuery;
            
            if (isAdmin)
            {
                // Admin can see all users
                usersQuery = _lookup_userRepository.GetAll();
            }
            else
            {
                // Non-admin users can only see their subordinates (with proper comma-separated string checking)
                usersQuery = _lookup_userRepository.GetAll()
                    .Where(u => u.ManagerId == currentUserId || 
                               (!string.IsNullOrEmpty(u.ManagerIds) && 
                                (u.ManagerIds == currentUserIdString || 
                                 u.ManagerIds.StartsWith(currentUserIdString + ",") ||
                                 u.ManagerIds.EndsWith("," + currentUserIdString) ||
                                 u.ManagerIds.Contains("," + currentUserIdString + ","))));
            }
            
            return await usersQuery
                .Select(user => new TodolistUserLookupTableDto
                {
                    Id = user.Id,
                    DisplayName = user == null || user.FullName == null ? "" : user.FullName.ToString()
                }).ToListAsync();
        }



        public virtual async Task<string> GetNextChildCodeAsync(int? parentId)
        {
            Todolist Todolist = await GetLastChildOrNullAsync(parentId);
            if (Todolist == null)
            {
                string parentCode = (!parentId.HasValue) ? null : (await GetCodeAsync((int)parentId.Value));
                return Todolist.AppendCode(parentCode, Todolist.CreateCode(1));
            }

            return Todolist.CalculateNextCode(Todolist.Code);
        }

        public virtual string GetNextChildCode(int? parentId)
        {
            Todolist lastChildOrNull = GetLastChildOrNull(parentId);
            if (lastChildOrNull == null)
            {
                return Todolist.AppendCode(parentId.HasValue ? GetCode(parentId.Value) : null, Todolist.CreateCode(1));
            }

            return Todolist.CalculateNextCode(lastChildOrNull.Code);
        }
        public async Task<IEnumerable<Employee>> UserListWithDepartment()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = ObjectMapper.Map<List<Employee>>(await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartment", parameters));
            var groupedData = data.GroupBy(c => new { c.DisplayName, c.Id, c.ParentId }).ToList();
            List<Employee> result = new List<Employee>();

            foreach (var group in groupedData)
            {
                var parentNode = new Employee
                {
                    Id = group.Key.Id,
                    ParentId = group.Key.ParentId,
                    Fullname = group.Key.DisplayName,
                    Icon = "home",
                    Expanded = false,
                    HasTeam = true,
                    selectable = false,
                };
                result.Add(parentNode);
                if (group.Key.ParentId != null)
                {
                    foreach (var itm in group)
                    {
                        var childNode = new Employee
                        {
                            Id = (itm.Id + "-" + itm.UserId),
                            ParentId = group.Key.Id,
                            UserId = itm.UserId,
                            Fullname = itm.Fullname,
                            DesignationTitle = itm.DesignationTitle,
                            Expanded = false,
                            HasTeam = true,
                            selectable = true,
                        };
                        result.Add(childNode);
                    }
                }
                //var parentNode = new Employee
                //{
                //    Id = group.Key.Id,
                //    ParentId = group.Key.ParentId,
                //    Fullname = group.Key.DisplayName,
                //    Icon = "home",
                //    Expanded = true,
                //    HasTeam = true,
                //    selectable = false,
                //    ChildNodes = group.Select(item => new Employee
                //    {
                //        Id = item.Id,
                //        ParentId = item.ParentId == null ? item.Id : item.ParentId,
                //        UserId=item.UserId,
                //        Fullname = item.Fullname,
                //        DesignationTitle = item.DesignationTitle,
                //        Expanded = true,
                //        HasTeam = true,
                //        selectable = true,
                //    }).ToList()
                //};

            }
            return result;
            //var selectListGroups = data
            //      .Select(i => i.Department)
            //      .Distinct()
            //      .ToDictionary(i => i,
            //          i => new SelectListGroup
            //          {
            //              Name = i
            //          });
            //return data
            //           .Select(user => new SelectListItem
            //           {
            //               Value = user.Id.ToString(),
            //               Text = user == null || user.FullName == null ? "" : user.FullName.ToString(),
            //               Group = selectListGroups[user.Department],
            //               Disabled = !user.ActivateLogin
            //           });


        }

        private List<Employee> GetTreeData(string parentId, List<Employee> items)
        {
            return items
                .Where(x => x.ParentId == parentId)
                .Select(x => new Employee
                {
                    Id = x.Id,
                    ParentId = x.ParentId,
                    Fullname = x.DisplayName,
                    DesignationTitle = x.ParentId == null ? "" : x.DesignationTitle,
                    Icon = "home",
                    Expanded = true,
                    HasTeam = true,
                    selectable = x.ParentId == null ? false : true,
                    ChildNodes = GetTreeData(x.Id, items)
                }).ToList();
        }
        public virtual async Task<Todolist> GetLastChildOrNullAsync(int? parentId)
        {
            IOrderedQueryable<Todolist> queryable = from ou in _todolistRepository.GetAll()
                                                    where ou.ParentId == parentId
                                                    orderby ou.Code descending
                                                    select ou;
            return await AsyncQueryableExecuter.FirstOrDefaultAsync(queryable);
        }

        public virtual Todolist GetLastChildOrNull(int? parentId)
        {
            return (from ou in _todolistRepository.GetAll()
                    where ou.ParentId == parentId
                    orderby ou.Code descending
                    select ou).FirstOrDefault();
        }

        public virtual async Task<string> GetCodeAsync(int id)
        {
            return (await _todolistRepository.GetAsync(id)).Code;
        }

        public virtual string GetCode(int id)
        {
            return _todolistRepository.Get(id).Code;
        }


        public async Task<List<GetTodolistForViewDto>> TodoCountbyHazard(int Id)
        {
            var Task = await (from t in _todolistRepository.GetAll()
                              where t.MasterRecordId == Id && t.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Risk
                              && t.Status != 4
                              select new GetTodolistForViewDto()
                              {
                                  Todolist = new TodolistDto
                                  {
                                      Status = t.Status,
                                      Priority = t.Priority,
                                      Description = t.Description,
                                      Title = t.Title,
                                      ModuleId = t.ModuleId,
                                      Progress = t.Progress.Value,
                                      MasterRecordId = t.MasterRecordId,
                                      Id = t.Id,
                                      CreationTime = t.CreationTime,
                                      CreatorUserId = t.CreatorUserId,
                                      AssignedTo = t.AssignedTo,
                                      DueDate = t.DueDate,
                                      AutoCode = t.AutoCode
                                  },
                              }).ToListAsync();


            return Task;

        }
        public async Task<dynamic> TodoCountbyStatus()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("TodoCountbyStatus", parameters);

            return data;

        }

        public async Task<dynamic> TodoUserStatus()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("TodoUserStatus", parameters);

            return data;

        }

        public async Task<dynamic> TodoRiskCountbyStatus(int RiskId)
        {
            var parameters = new SqlParameter[] {
                 new  SqlParameter("@RiskId", RiskId)

            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("TodoRiskCountbyStatus", parameters);

            return data;

        }

        public async Task<dynamic> TodoRiskUserStatus(int RiskId)
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0),
                new  SqlParameter("@RiskId", RiskId)

            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("TodoRiskUserStatus", parameters);

            return data;

        }

        public async Task<dynamic> RiskTaskCount(int RiskId)
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@RiskId", RiskId),
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("RiskTaskCount", parameters);

            return data;

        }
        public async Task<TodoUserTaskStatusDto> TodoSpecificeUserStatus(int? assignedTo1)
        {
            try
            {
                var todoStatus = _todolistRepository.GetAll();

                if (assignedTo1 == null)
                {

                    var taskStatusNewCount = todoStatus.Where(x => x.Status == 1).Count();
                    var inProgressCount = todoStatus.Where(x => x.Status == 2).Count();
                    var onHoldCount = todoStatus.Where(x => x.Status == 3).Count();
                    var completedCount = todoStatus.Where(x => x.Status == 4).Count();
                    var overDueCount = todoStatus.Where(x => x.Status == 5).Count();
                    return new TodoUserTaskStatusDto
                    {
                        New = taskStatusNewCount,
                        InProgress = inProgressCount,
                        OnHold = onHoldCount,
                        Completed = completedCount,
                        OverDue = overDueCount
                    };
                }
                else
                {
                    var taskStatusNewCount = todoStatus.Where(x => x.Status == 1 && x.AssignedTo == assignedTo1).Count();
                    var inProgressCount = todoStatus.Where(x => x.Status == 2 && x.AssignedTo == assignedTo1).Count();
                    var onHoldCount = todoStatus.Where(x => x.Status == 3 && x.AssignedTo == assignedTo1).Count();
                    var completedCount = todoStatus.Where(x => x.Status == 4 && x.AssignedTo == assignedTo1).Count();
                    var overDueCount = todoStatus.Where(x => x.Status == 5 && x.AssignedTo == assignedTo1).Count();
                    return new TodoUserTaskStatusDto
                    {
                        New = taskStatusNewCount,
                        InProgress = inProgressCount,
                        OnHold = onHoldCount,
                        Completed = completedCount,
                        OverDue = overDueCount
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
                Console.WriteLine("Stack Trace: " + ex.StackTrace);
                throw;
            }
        }
        public async Task<List<DocumentManagementOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown()
        {

            return await _lookup_organizationUnitRepository.GetAll().Where(c => c.ParentId == null)
            .Select(organizationUnit => new DocumentManagementOrganizationUnitLookupTableDto
            {
                Id = organizationUnit.Id,
                DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
            }).ToListAsync();
        }
        public async Task<IEnumerable<SelectListItem>> UserListWithDesignationByCompany(string companyId)
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@ParentOrganizationUnitIds",  companyId)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDesignationCompany", parameters);
            if (data == null || !data.Any())
            {
                return Enumerable.Empty<SelectListItem>();  // Return an empty list if no data is found
            }
            var selectListGroups = data
                  .Select(i => i.Designation)
                  .Distinct()
                  .ToDictionary(i => i,
                      i => new SelectListGroup
                      {
                          Name = i
                      });
            return data.Select(user => new SelectListItem
            {
                Value = user.Id.ToString(),
                Text = user == null || user.FullName == null ? "" : user.FullName.ToString(),
                Group = selectListGroups[user.Designation],
                Disabled = !user.ActivateLogin
            });


        }
        public async Task<IEnumerable<SelectListItem>> UserListWithDepartmentCompany(string companyId)
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@ParentOrganizationUnitIds", companyId)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartmentCompany", parameters);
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
        public async Task<List<TodoListDepartmentDto>> GetAllDeparmentByCompany(string companyId)
        {
            var companyIds = companyId.Split(',').Select(id => id.Trim()).Where(id => !string.IsNullOrEmpty(id)).ToList();
            return await _lookup_organizationUnitRepository.GetAll().Where(dep => companyIds.Contains(dep.ParentId.ToString()))
             .Select(dep => new TodoListDepartmentDto
             {
                 Id = dep.Id,
                 DisplayName = dep.DisplayName ?? ""
             }).ToListAsync();
        }
        public async Task<List<TodolistUserLookupTableDto>> GetAllUserForDeparmentTableDropdown(int deparment, string companyId)
        {
            var companyIds = companyId.Split(',').Select(id => id.Trim()).Where(id => !string.IsNullOrEmpty(id)).ToList();
            return await _lookup_userRepository.GetAll().Where(x => x.OrganizationUnitId == deparment && companyIds.Contains(x.ParentOrganizationUnitId.ToString()))
                .Select(user => new TodolistUserLookupTableDto
                {
                    Id = user.Id,
                    DisplayName = user == null || user.FullName == null ? "" : user.FullName.ToString()
                }).ToListAsync();

        }
        public async Task<List<TodolistUserLookupTableDto>> GetAllUserForDeparmentTableDropdownM(string deparment, string companyId)
        {
            //var companyIds = companyId.Split(',').Select(id => id.Trim()).Where(id => !string.IsNullOrEmpty(id)).ToList();
            //return await _lookup_userRepository.GetAll().Where(x => x.OrganizationUnitId.ToString() == deparment && companyIds.Contains(x.ParentOrganizationUnitId.ToString()))
            //    .Select(user => new TodolistUserLookupTableDto
            //    {
            //        Id = user.Id,
            //        DisplayName = user == null || user.FullName == null ? "" : user.FullName.ToString()
            //    }).ToListAsync();

            var departmentIds = deparment.Split(',').Select(id => id.Trim()).Where(id => !string.IsNullOrEmpty(id)).ToList();
            var companyIds = companyId.Split(',').Select(id => id.Trim()).Where(id => !string.IsNullOrEmpty(id)).ToList();

            return await _lookup_userRepository.GetAll()
                .Where(x => departmentIds.Contains(x.OrganizationUnitId.ToString()) && companyIds.Contains(x.ParentOrganizationUnitId.ToString()))
                .Select(user => new TodolistUserLookupTableDto
                {
                    Id = user.Id,
                    DisplayName = user.FullName ?? ""
                }).ToListAsync();

        }
        public async Task<List<TodoListDepartmentDto>> GetAllDepartment()
        {

            return await _lookup_organizationUnitRepository.GetAll().Select(x => new TodoListDepartmentDto
            {
                Id = x.Id,
                DisplayName = x.DisplayName
            }).ToListAsync();
        }
        public async Task<List<TodolistUserLookupTableDto>> GetAllUserForTableDropdownAssignTo()
        {
            return await _todolistRepository.GetAll().Where(user => user.AssignedTo != null)
                .Select(user => new TodolistUserLookupTableDto
                {
                    Id = (long)user.AssignedTo,
                    DisplayName = user == null || user.AssignedToFk.FullName == null ? "" : user.AssignedToFk.FullName.ToString()
                }).Distinct().ToListAsync();
        }
        public async Task<List<TodolistUserLookupTableDto>> GetAllUserForTableDropdownAssignedBy()
        {
            var currentUserId = AbpSession.UserId.Value;
            var currentUserIdString = currentUserId.ToString();
            
            // Check if current user is admin
            var currentUser = await _lookup_userRepository.GetAsync(currentUserId);
            var isAdmin = await _userManager.IsInRoleAsync(currentUser, Authorization.Roles.StaticRoleNames.Tenants.Admin);
            
            IQueryable<User> usersQuery;
            
            if (isAdmin)
            {
                // Admin can see all users
                usersQuery = _lookup_userRepository.GetAll();
            }
            else
            {
                // Non-admin users can only see their subordinates (with proper comma-separated string checking)
                usersQuery = _lookup_userRepository.GetAll()
                    .Where(u => u.ManagerId == currentUserId || 
                               (!string.IsNullOrEmpty(u.ManagerIds) && 
                                (u.ManagerIds == currentUserIdString || 
                                 u.ManagerIds.StartsWith(currentUserIdString + ",") ||
                                 u.ManagerIds.EndsWith("," + currentUserIdString) ||
                                 u.ManagerIds.Contains("," + currentUserIdString + ","))));
            }
            
            return await usersQuery
                .Select(user => new TodolistUserLookupTableDto
                {
                    Id = (long)user.Id,
                    DisplayName = user == null || user.FullName == null ? "" : user.FullName.ToString()
                }).ToListAsync();
        }
        public async Task<List<TodolistUserLookupTableDto>> GetAllUserForDeparmentTableDropdownDep(string deparment)
        {

            var departmentIds = deparment.Split(',').Select(id => id.Trim()).Where(id => !string.IsNullOrEmpty(id)).ToList();

            return await _lookup_userRepository.GetAll()
                .Where(x => departmentIds.Contains(x.OrganizationUnitId.ToString()))
                .Select(user => new TodolistUserLookupTableDto
                {
                    Id = user.Id,
                    DisplayName = user.FullName ?? ""
                }).ToListAsync();

        }
        public async Task<List<TodolistDto>> GetTaskByReport(string Assignedby, string assignedTo1, string Status, string Priority,
                                       DateTime? From, DateTime? To, string Title, string companyID, string departmentID)
        {

            var statuses = new List<SelectListItem>
            {
              new SelectListItem { Value = "1",  Text= "New" },
              new SelectListItem { Value = "2", Text = "In Progress" },
              new SelectListItem { Value = "3", Text = "On Hold" },
              new SelectListItem { Value = "5", Text = "Overdue" },
              new SelectListItem { Value = "4", Text = "Completed" },
            };
            var priority = new List<SelectListItem>
            {
              new SelectListItem { Value = "1", Text = "Low" },
              new SelectListItem { Value = "2", Text = "Medium" },
              new SelectListItem { Value = "3", Text = "High" },
              new SelectListItem { Value = "4", Text = "Urgent" }
            };
            var TaskStatusList = new List<TaskStatusRe>
             {
        new TaskStatusRe { Id = 1,  StatusName= "New" },
        new TaskStatusRe { Id = 2,  StatusName = "In Progress" },
        new TaskStatusRe { Id = 3, StatusName = "On Hold" },
        new TaskStatusRe { Id = 5, StatusName = "Overdue" },
        new TaskStatusRe { Id = 4, StatusName = "Completed" },


              };
            var TaskPriorityList = new List<TaskPriorityRe>
             {
        new TaskPriorityRe { Id = 1,  PriorityName= "Low" },
        new TaskPriorityRe { Id = 2, PriorityName = "Medium" },
        new TaskPriorityRe { Id = 3, PriorityName = "High" },
        new TaskPriorityRe { Id = 4, PriorityName = "Urgent" },


              };

            string astatName = string.Empty;
            string cName = string.Empty;
            string dName = string.Empty;
            string assignedByName = string.Empty;
            string assignedToName = string.Empty;
            string priritName = string.Empty;
            var alluser = await _lookup_userRepository.GetAllListAsync();
            var comp = (from u in _lookup_userRepository.GetAll()
                        join c in _lookup_organizationUnitRepository.GetAll()
                        on u.ParentOrganizationUnitId equals c.Id
                        select new
                        {
                            UserId = u.Id,
                            UserName = u.FullName,
                            CompanyId = c.Id,
                            CompanyName = c.DisplayName
                        }).ToList();
            var dep = (from u in _lookup_userRepository.GetAll()
                       join c in _lookup_organizationUnitRepository.GetAll()
                       on u.OrganizationUnitId equals c.Id
                       select new
                       {
                           UserId = u.Id,
                           UserName = u.FullName,
                           DepartmentId = c.Id,
                           DepartmentName = c.DisplayName
                       }).ToList();
            if (Assignedby != null || assignedTo1 != null || Status != null || Priority != null || companyID != null || departmentID != null ||
                                       From != null || To != null || Title != null)
            {


                // CompanyName
                if (companyID != null)
                {
                    var companyids = companyID.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
                    var companyName = _lookup_organizationUnitRepository.GetAll().Where(u => companyids.Contains((long)u.Id)).Select(u => u.DisplayName).Where(name => !string.IsNullOrEmpty(name));
                    cName = string.Join(", ", companyName);
                }

                // DepartmentName
                if (departmentID != null)
                {
                    var departids = departmentID.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
                    var departmentName = _lookup_organizationUnitRepository.GetAll().Where(u => departids.Contains((long)u.Id)).Select(u => u.DisplayName).Where(name => !string.IsNullOrEmpty(name));
                    dName = string.Join(", ", departmentName);

                }

                // Assigned By
                if (Assignedby != null)
                {
                    try
                    {
                        var by = Assignedby.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
                        var assByName = alluser.Where(u => by.Contains((long)u.Id)).Select(u => u.FullName).Where(name => !string.IsNullOrEmpty(name));
                        assignedByName = string.Join(", ", assByName);
                    }
                    catch (Exception ex)
                    {
                        var error = ex.Message.ToString();
                    }
                }
                // Assigned to
                if (assignedTo1 != null)
                {

                    try
                    {
                        var to = assignedTo1.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
                        var assToName = alluser.Where(u => to.Contains((long)u.Id)).Select(u => u.FullName).Where(name => !string.IsNullOrEmpty(name));
                        assignedToName = string.Join(", ", assToName);
                    }
                    catch (Exception ex)
                    {
                        var error = ex.Message.ToString();
                    }
                }

                // status
                if (Status != null)
                {
                    var st = Status.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
                    var staName = statuses.Where(u => st.Contains(long.Parse(u.Value))).Select(u => u.Text).Where(name => !string.IsNullOrEmpty(name));
                    astatName = string.Join(", ", staName);

                }

                // Priority
                if (Priority != null)
                {
                    var pri = Priority.Split(',').Select(item => item.Trim()).Where(id => long.TryParse(id, out _)).Select(long.Parse).ToList();
                    var priName = priority.Where(u => pri.Contains(long.Parse(u.Value))).Select(u => u.Text).Where(name => !string.IsNullOrEmpty(name));
                    priritName = string.Join(", ", priName);
                }


                var assignedByList = !string.IsNullOrEmpty(Assignedby) ? Assignedby.Split(',').Select(long.Parse).ToList() : new List<long>();
                var assignedToList = !string.IsNullOrEmpty(assignedTo1) ? assignedTo1.Split(',').Select(long.Parse).ToList() : new List<long>();
                var statusList = !string.IsNullOrEmpty(Status) ? Status.Split(',').Select(int.Parse).ToList() : new List<int>();
                var priorityList = !string.IsNullOrEmpty(Priority) ? Priority.Split(',').Select(int.Parse).ToList() : new List<int>();


                var todoList = await _todolistRepository.GetAllListAsync();
                var todoAssignees = await _todoAssigneeRepository.GetAllListAsync();

                if(assignedTo1 != null && Status != null && Priority != null && Assignedby == null && From ==null && To ==null && Title ==null)
                {
                    var ddd = (from tl in todoList
                               join assign in todoAssignees on tl.Id equals assign.TodolistId
                               where (assignedToList.Contains(tl.AssignedTo ?? 0) && statusList.Contains(tl.Status ?? 0) && priorityList.Contains(tl.Priority ?? 0)) 
                                  //|| (assignedToList.Contains(tl.AssignedTo ?? 0) && priorityList.Contains(tl.Priority ?? 0))
                               select new TodolistDto
                               {
                                   Title = tl.Title,
                                   Description = tl.Description,
                                   AutoCode = tl.AutoCode ,
                                   TenantId = tl.TenantId,
                                   Status = tl.Status,     
                                   Favorite =  tl.Favorite,
                                   Priority =  tl.Priority,
                                   Progress = tl.Progress,
                                   CreatedOn = tl.CreationTime.ToString("dd/MM/yyyy"),
                                   StartDate = tl.Startdate,
                                   DueDate = tl.DueDate,
                                   Completiondate = tl.Completiondate,
                                   Company = comp.Where(x => x.UserId == tl.AssignedTo).Select(x => x.CompanyName).FirstOrDefault(),
                                   Department = dep.Where(x => x.UserId == tl.AssignedTo).Select(x => x.DepartmentName).FirstOrDefault(),
                                   RICompany = companyID == null ? "All" : cName,
                                   RIDepartment = departmentID == null ? "All" : dName,
                                   AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                                   AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                                   StautusTypeName = Status == null ? "All" : astatName,
                                   PriorityTypeName = Priority == null ? "All" : priritName,
                                   AssignedByName = alluser.Where(x => x.Id == tl.CreatorUserId).Select(x => x.FullName).FirstOrDefault(),
                                   AssigneeName = alluser.Where(x => x.Id == tl.AssignedTo).Select(x => x.FullName).FirstOrDefault(),
                                   DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                               }).ToList();
                    if (!ddd.Any())
                    {
                        ddd.Add(new TodolistDto
                        {
                            Title = string.Empty,
                            Description = string.Empty,
                            AutoCode = string.Empty,
                            TenantId = null,
                            DueDate = null,
                            CreationTime = DateTime.Now,
                            Id = 0,
                            ParentId = 0,
                            CreatorUserId = null,
                            Assignees = null,
                            Status = null,
                            StatusName = string.Empty,
                            RId = null,
                            Favorite = false,
                            FileAttachedCount = 0,
                            CommentCount = 0,
                            SubTaskCount = 0,
                            Priority = null,
                            Progress = null,
                            CreatedOn = null,
                            Company = null,
                            Department = null,
                            RICompany = companyID == null ? "All" : cName,
                            RIDepartment = departmentID == null ? "All" : dName,
                            AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                            AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                            StautusTypeName = Status == null ? "All" : astatName,
                            PriorityTypeName = Priority == null ? "All" : priritName,
                            AssignedByName = null,
                            DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                        });
                    }
                    return ddd;
                }
                if (assignedTo1 != null && Status == null && Priority == null && Assignedby == null && From == null && To == null && Title == null)
                {
                    var ddd = (from tl in todoList
                               join assign in todoAssignees on tl.Id equals assign.TodolistId
                               where assignedToList.Contains(tl.AssignedTo ?? 0) 
                               select new TodolistDto
                               {
                                   Title = tl.Title,
                                   Description = tl.Description,
                                   AutoCode = tl.AutoCode,
                                   TenantId = tl.TenantId,
                                   Status = tl.Status,
                                   StartDate = tl.Startdate,
                                   DueDate = tl.DueDate,
                                   Completiondate = tl.Completiondate,
                                   Favorite = tl.Favorite,
                                   Priority = tl.Priority,
                                   Progress = tl.Progress,
                                   CreatedOn = tl.CreationTime.ToString("dd/MM/yyyy"),
                                   Company = comp.Where(x => x.UserId == tl.AssignedTo).Select(x => x.CompanyName).FirstOrDefault(),
                                   Department = dep.Where(x => x.UserId == tl.AssignedTo).Select(x => x.DepartmentName).FirstOrDefault(),
                                   RICompany = companyID == null ? "All" : cName,
                                   RIDepartment = departmentID == null ? "All" : dName,
                                   AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                                   AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                                   StautusTypeName = Status == null ? "All" : astatName,
                                   PriorityTypeName = Priority == null ? "All" : priritName,
                                   AssignedByName = alluser.Where(x => x.Id == tl.CreatorUserId).Select(x => x.FullName).FirstOrDefault(),
                                   AssigneeName = alluser.Where(x => x.Id == tl.AssignedTo).Select(x => x.FullName).FirstOrDefault(),
                                   DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                               }).ToList();
                    if (!ddd.Any())
                    {
                        ddd.Add(new TodolistDto
                        {
                            Title = string.Empty,
                            Description = string.Empty,
                            AutoCode = string.Empty,
                            TenantId = null,
                            DueDate = null,
                            CreationTime = DateTime.Now,
                            Id = 0,
                            ParentId = 0,
                            CreatorUserId = null,
                            Assignees = null,
                            Status = null,
                            StatusName = string.Empty,
                            RId = null,
                            Favorite = false,
                            FileAttachedCount = 0,
                            CommentCount = 0,
                            SubTaskCount = 0,
                            Priority = null,
                            Progress = null,
                            CreatedOn = null,
                            Company = null,
                            Department = null,
                            RICompany = companyID == null ? "All" : cName,
                            RIDepartment = departmentID == null ? "All" : dName,
                            AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                            AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                            StautusTypeName = Status == null ? "All" : astatName,
                            PriorityTypeName = Priority == null ? "All" : priritName,
                            AssignedByName = null,
                            DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                        });
                    }
                    return ddd;
                }
                if (assignedTo1 != null && Status != null && Priority == null && Assignedby == null && From == null && To == null && Title == null)
                {
                    var ddd = (from tl in todoList
                               join assign in todoAssignees on tl.Id equals assign.TodolistId
                               where assignedToList.Contains(tl.AssignedTo ?? 0) && statusList.Contains(tl.Status ?? 0)
                               select new TodolistDto
                               {
                                   Title = tl.Title,
                                   Description = tl.Description,
                                   AutoCode = tl.AutoCode,
                                   TenantId = tl.TenantId,
                                   Status = tl.Status,
                                   StartDate = tl.Startdate,
                                   DueDate = tl.DueDate,
                                   Completiondate = tl.Completiondate,
                                   Favorite = tl.Favorite,
                                   Priority = tl.Priority,
                                   Progress = tl.Progress,
                                   CreatedOn = tl.CreationTime.ToString("dd/MM/yyyy"),
                                   Company = comp.Where(x => x.UserId == tl.AssignedTo).Select(x => x.CompanyName).FirstOrDefault(),
                                   Department = dep.Where(x => x.UserId == tl.AssignedTo).Select(x => x.DepartmentName).FirstOrDefault(),
                                   RICompany = companyID == null ? "All" : cName,
                                   RIDepartment = departmentID == null ? "All" : dName,
                                   AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                                   AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                                   StautusTypeName = Status == null ? "All" : astatName,
                                   PriorityTypeName = Priority == null ? "All" : priritName,
                                   AssignedByName = alluser.Where(x => x.Id == tl.CreatorUserId).Select(x => x.FullName).FirstOrDefault(),
                                   AssigneeName = alluser.Where(x => x.Id == tl.AssignedTo).Select(x => x.FullName).FirstOrDefault(),
                                   DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                               }).ToList();
                    if (!ddd.Any())
                    {
                        ddd.Add(new TodolistDto
                        {
                            Title = string.Empty,
                            Description = string.Empty,
                            AutoCode = string.Empty,
                            TenantId = null,
                            DueDate = null,
                            CreationTime = DateTime.Now,
                            Id = 0,
                            ParentId = 0,
                            CreatorUserId = null,
                            Assignees = null,
                            Status = null,
                            StatusName = string.Empty,
                            RId = null,
                            Favorite = false,
                            FileAttachedCount = 0,
                            CommentCount = 0,
                            SubTaskCount = 0,
                            Priority = null,
                            Progress = null,
                            CreatedOn = null,
                            Company = null,
                            Department = null,
                            RICompany = companyID == null ? "All" : cName,
                            RIDepartment = departmentID == null ? "All" : dName,
                            AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                            AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                            StautusTypeName = Status == null ? "All" : astatName,
                            PriorityTypeName = Priority == null ? "All" : priritName,
                            AssignedByName = null,
                            DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                        });
                    }
                    return ddd;
                }
                if (assignedTo1 != null && Status == null && Priority != null && Assignedby == null && From == null && To == null && Title == null)
                {
                    var ddd = (from tl in todoList
                               join assign in todoAssignees on tl.Id equals assign.TodolistId
                               where assignedToList.Contains(tl.AssignedTo ?? 0) && priorityList.Contains(tl.Priority ?? 0)
                               select new TodolistDto
                               {
                                   Title = tl.Title,
                                   Description = tl.Description,
                                   AutoCode = tl.AutoCode,
                                   TenantId = tl.TenantId,
                                   Status = tl.Status,
                                   StartDate = tl.Startdate,
                                   DueDate = tl.DueDate,
                                   Completiondate = tl.Completiondate,
                                   Favorite = tl.Favorite,
                                   Priority = tl.Priority,
                                   Progress = tl.Progress,
                                   CreatedOn = tl.CreationTime.ToString("dd/MM/yyyy"),
                                   Company = comp.Where(x => x.UserId == tl.AssignedTo).Select(x => x.CompanyName).FirstOrDefault(),
                                   Department = dep.Where(x => x.UserId == tl.AssignedTo).Select(x => x.DepartmentName).FirstOrDefault(),
                                   RICompany = companyID == null ? "All" : cName,
                                   RIDepartment = departmentID == null ? "All" : dName,
                                   AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                                   AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                                   StautusTypeName = Status == null ? "All" : astatName,
                                   PriorityTypeName = Priority == null ? "All" : priritName,
                                   AssignedByName = alluser.Where(x => x.Id == tl.CreatorUserId).Select(x => x.FullName).FirstOrDefault(),
                                   AssigneeName = alluser.Where(x => x.Id == tl.AssignedTo).Select(x => x.FullName).FirstOrDefault(),
                                   DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                               }).ToList();
                    if (!ddd.Any())
                    {
                        ddd.Add(new TodolistDto
                        {
                            Title = string.Empty,
                            Description = string.Empty,
                            AutoCode = string.Empty,
                            TenantId = null,
                            DueDate = null,
                            CreationTime = DateTime.Now,
                            Id = 0,
                            ParentId = 0,
                            CreatorUserId = null,
                            Assignees = null,
                            Status = null,
                            StatusName = string.Empty,
                            RId = null,
                            Favorite = false,
                            FileAttachedCount = 0,
                            CommentCount = 0,
                            SubTaskCount = 0,
                            Priority = null,
                            Progress = null,
                            CreatedOn = null,
                            Company = null,
                            Department = null,
                            RICompany = companyID == null ? "All" : cName,
                            RIDepartment = departmentID == null ? "All" : dName,
                            AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                            AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                            StautusTypeName = Status == null ? "All" : astatName,
                            PriorityTypeName = Priority == null ? "All" : priritName,
                            AssignedByName = null,
                            DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} To {To:yyyy-MM-dd}",
                        });
                    }
                    return ddd;
                }
                if (Status != null && Priority != null && assignedTo1 == null && Assignedby == null && From == null && To == null && Title == null)
                {
                    var ddd = (from tl in todoList
                               join assign in todoAssignees on tl.Id equals assign.TodolistId
                               where statusList.Contains(tl.Status ?? 0) && priorityList.Contains(tl.Priority ?? 0)
                               select new TodolistDto
                               {
                                   Title = tl.Title,
                                   Description = tl.Description,
                                   AutoCode = tl.AutoCode,
                                   TenantId = tl.TenantId,
                                   Status = tl.Status,
                                   StartDate = tl.Startdate,
                                   DueDate = tl.DueDate,
                                   Completiondate = tl.Completiondate,
                                   Favorite = tl.Favorite,
                                   Priority = tl.Priority,
                                   Progress = tl.Progress,
                                   CreatedOn = tl.CreationTime.ToString("dd/MM/yyyy"),
                                   Company = comp.Where(x => x.UserId == tl.AssignedTo).Select(x => x.CompanyName).FirstOrDefault(),
                                   Department = dep.Where(x => x.UserId == tl.AssignedTo).Select(x => x.DepartmentName).FirstOrDefault(),
                                   RICompany = companyID == null ? "All" : cName,
                                   RIDepartment = departmentID == null ? "All" : dName,
                                   AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                                   AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                                   StautusTypeName = Status == null ? "All" : astatName,
                                   PriorityTypeName = Priority == null ? "All" : priritName,
                                   AssignedByName = alluser.Where(x => x.Id == tl.CreatorUserId).Select(x => x.FullName).FirstOrDefault(),
                                   AssigneeName = alluser.Where(x => x.Id == tl.AssignedTo).Select(x => x.FullName).FirstOrDefault(),
                                   DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                               }).ToList();
                    if (!ddd.Any())
                    {
                        ddd.Add(new TodolistDto
                        {
                            Title = string.Empty,
                            Description = string.Empty,
                            AutoCode = string.Empty,
                            TenantId = null,
                            DueDate = null,
                            CreationTime = DateTime.Now,
                            Id = 0,
                            ParentId = 0,
                            CreatorUserId = null,
                            Assignees = null,
                            Status = null,
                            StatusName = string.Empty,
                            RId = null,
                            Favorite = false,
                            FileAttachedCount = 0,
                            CommentCount = 0,
                            SubTaskCount = 0,
                            Priority = null,
                            Progress = null,
                            CreatedOn = null,
                            Company = null,
                            Department = null,
                            RICompany = companyID == null ? "All" : cName,
                            RIDepartment = departmentID == null ? "All" : dName,
                            AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                            AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                            StautusTypeName = Status == null ? "All" : astatName,
                            PriorityTypeName = Priority == null ? "All" : priritName,
                            AssignedByName = null,
                            DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                        });
                    }
                    return ddd;
                }
                if (Status != null && Priority == null && From ==null && To ==null && Title ==null && assignedTo1==null && Assignedby ==null)
                {
                    var ddd = (from tl in todoList
                               join assign in todoAssignees on tl.Id equals assign.TodolistId
                               where statusList.Contains(tl.Status ?? 0)
                               select new TodolistDto
                               {
                                   Title = tl.Title,
                                   Description = tl.Description,
                                   AutoCode = tl.AutoCode,
                                   TenantId = tl.TenantId,
                                   Status = tl.Status,
                                   StartDate = tl.Startdate,
                                   DueDate = tl.DueDate,
                                   Completiondate = tl.Completiondate,
                                   Favorite = tl.Favorite,
                                   Priority = tl.Priority,
                                   Progress = tl.Progress,
                                   CreatedOn = tl.CreationTime.ToString("dd/MM/yyyy"),
                                   Company = comp.Where(x => x.UserId == tl.AssignedTo).Select(x => x.CompanyName).FirstOrDefault(),
                                   Department = dep.Where(x => x.UserId == tl.AssignedTo).Select(x => x.DepartmentName).FirstOrDefault(),
                                   RICompany = companyID == null ? "All" : cName,
                                   RIDepartment = departmentID == null ? "All" : dName,
                                   AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                                   AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                                   StautusTypeName = Status == null ? "All" : astatName,
                                   PriorityTypeName = Priority == null ? "All" : priritName,
                                   AssignedByName = alluser.Where(x => x.Id == tl.CreatorUserId).Select(x => x.FullName).FirstOrDefault(),
                                   AssigneeName = alluser.Where(x => x.Id == tl.AssignedTo).Select(x => x.FullName).FirstOrDefault(),
                                   DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",

                               }).ToList();
                    if (!ddd.Any())
                    {
                        ddd.Add(new TodolistDto
                        {
                            Title = string.Empty,
                            Description = string.Empty,
                            AutoCode = string.Empty,
                            TenantId = null,
                            DueDate = null,
                            CreationTime = DateTime.Now,
                            Id = 0,
                            ParentId = 0,
                            CreatorUserId = null,
                            Assignees = null,
                            Status = null,
                            StatusName = string.Empty,
                            RId = null,
                            Favorite = false,
                            FileAttachedCount = 0,
                            CommentCount = 0,
                            SubTaskCount = 0,
                            Priority = null,
                            Progress = null,
                            CreatedOn = null,
                            Company = null,
                            Department = null,
                            RICompany = companyID == null ? "All" : cName,
                            RIDepartment = departmentID == null ? "All" : dName,
                            AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                            AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                            StautusTypeName = Status == null ? "All" : astatName,
                            PriorityTypeName = Priority == null ? "All" : priritName,
                            AssignedByName = null,
                            DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} To {To:yyyy-MM-dd}",
                        });
                    }
                    return ddd;
                }
                if (Status == null && Priority! == null && From == null && To == null && Title == null && assignedTo1 == null && Assignedby == null)
                {
                    var ddd = (from tl in todoList
                               join assign in todoAssignees on tl.Id equals assign.TodolistId
                               where priorityList.Contains(tl.Priority ?? 0)
                               select new TodolistDto
                               {
                                   Title = tl.Title,
                                   Description = tl.Description,
                                   AutoCode = tl.AutoCode,
                                   TenantId = tl.TenantId,
                                   Status = tl.Status,
                                   StartDate = tl.Startdate,
                                   DueDate = tl.DueDate,
                                   Completiondate = tl.Completiondate,
                                   Favorite = tl.Favorite,
                                   Priority = tl.Priority,
                                   Progress = tl.Progress,
                                   CreatedOn = tl.CreationTime.ToString("dd/MM/yyyy"),
                                   Company = comp.Where(x => x.UserId == tl.AssignedTo).Select(x => x.CompanyName).FirstOrDefault(),
                                   Department = dep.Where(x => x.UserId == tl.AssignedTo).Select(x => x.DepartmentName).FirstOrDefault(),
                                   RICompany = companyID == null ? "All" : cName,
                                   RIDepartment = departmentID == null ? "All" : dName,
                                   AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                                   AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                                   StautusTypeName = Status == null ? "All" : astatName,
                                   PriorityTypeName = Priority == null ? "All" : priritName,
                                   AssignedByName = alluser.Where(x => x.Id == tl.CreatorUserId).Select(x => x.FullName).FirstOrDefault(),
                                   AssigneeName = alluser.Where(x => x.Id == tl.AssignedTo).Select(x => x.FullName).FirstOrDefault(),
                                   DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                               }).ToList();
                    if (!ddd.Any())
                    {
                        ddd.Add(new TodolistDto
                        {
                            Title = string.Empty,
                            Description = string.Empty,
                            AutoCode = string.Empty,
                            TenantId = null,
                            DueDate = null,
                            CreationTime = DateTime.Now,
                            Id = 0,
                            ParentId = 0,
                            CreatorUserId = null,
                            Assignees = null,
                            Status = null,
                            StatusName = string.Empty,
                            RId = null,
                            Favorite = false,
                            FileAttachedCount = 0,
                            CommentCount = 0,
                            SubTaskCount = 0,
                            Priority = null,
                            Progress = null,
                            CreatedOn = null,
                            Company = null,
                            Department = null,
                            RICompany = companyID == null ? "All" : cName,
                            RIDepartment = departmentID == null ? "All" : dName,
                            AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                            AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                            StautusTypeName = Status == null ? "All" : astatName,
                            PriorityTypeName = Priority == null ? "All" : priritName,
                            AssignedByName = null,
                            DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                        });
                    }
                    return ddd;
                }
                if (From != null && To != null && Status != null && Priority != null && Title == null && assignedTo1 != null && Assignedby != null)
                {
                    var ddd = (from tl in todoList
                               join assign in todoAssignees on tl.Id equals assign.TodolistId
                               where  (tl.CreationTime >= From && tl.CreationTime <= To && statusList.Contains(tl.Status ?? 0) && priorityList.Contains(tl.Priority ?? 0) && assignedToList.Contains(tl.AssignedTo ?? 0) && assignedByList.Contains(tl.CreatorUserId ?? 0))
                               select new TodolistDto
                               {
                                   Title = tl.Title,
                                   Description = tl.Description,
                                   AutoCode = tl.AutoCode,
                                   TenantId = tl.TenantId,
                                   Status = tl.Status,
                                   StartDate = tl.Startdate,
                                   DueDate = tl.DueDate,
                                   Completiondate = tl.Completiondate,
                                   Favorite = tl.Favorite,
                                   Priority = tl.Priority,
                                   Progress = tl.Progress,
                                   CreatedOn = tl.CreationTime.ToString("dd/MM/yyyy"),
                                   Company = comp.Where(x => x.UserId == tl.AssignedTo).Select(x => x.CompanyName).FirstOrDefault(),
                                   Department = dep.Where(x => x.UserId == tl.AssignedTo).Select(x => x.DepartmentName).FirstOrDefault(),
                                   RICompany = companyID == null ? "All" : cName,
                                   RIDepartment = departmentID == null ? "All" : dName,
                                   AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                                   AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                                   StautusTypeName = Status == null ? "All" : astatName,
                                   PriorityTypeName = Priority == null ? "All" : priritName,
                                   AssignedByName = alluser.Where(x => x.Id == tl.CreatorUserId).Select(x => x.FullName).FirstOrDefault(),
                                   AssigneeName = alluser.Where(x => x.Id == tl.AssignedTo).Select(x => x.FullName).FirstOrDefault(),
                                   DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                               }).ToList();
                    if (!ddd.Any())
                    {
                        ddd.Add(new TodolistDto
                        {
                            Title = string.Empty,
                            Description = string.Empty,
                            AutoCode = string.Empty,
                            TenantId = null,
                            DueDate = null,
                            CreationTime = DateTime.Now,
                            Id = 0,
                            ParentId = 0,
                            CreatorUserId = null,
                            Assignees = null,
                            Status = null,
                            StatusName = string.Empty,
                            RId = null,
                            Favorite = false,
                            FileAttachedCount = 0,
                            CommentCount = 0,
                            SubTaskCount = 0,
                            Priority = null,
                            Progress = null,
                            CreatedOn = null,
                            Company = null,
                            Department = null,
                            RICompany = companyID == null ? "All" : cName,
                            RIDepartment = departmentID == null ? "All" : dName,
                            AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                            AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                            StautusTypeName = Status == null ? "All" : astatName,
                            PriorityTypeName = Priority == null ? "All" : priritName,
                            AssignedByName = null,
                            DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                        });
                    }
                    return ddd;
                }
                if (From != null && To != null && Status != null && Priority != null &&  Title == null && assignedTo1 == null && Assignedby == null)
                {
                    var ddd = (from tl in todoList
                               join assign in todoAssignees on tl.Id equals assign.TodolistId
                               where(tl.CreationTime >= From && tl.CreationTime <= To && statusList.Contains(tl.Status ?? 0) && priorityList.Contains(tl.Priority ?? 0))
                               select new TodolistDto
                               {
                                   Title = tl.Title,
                                   Description = tl.Description,
                                   AutoCode = tl.AutoCode,
                                   TenantId = tl.TenantId,
                                   Status = tl.Status,
                                   StartDate = tl.Startdate,
                                   DueDate = tl.DueDate,
                                   Completiondate = tl.Completiondate,
                                   Favorite = tl.Favorite,
                                   Priority = tl.Priority,
                                   Progress = tl.Progress,
                                   CreatedOn = tl.CreationTime.ToString("dd/MM/yyyy"),
                                   Company = comp.Where(x => x.UserId == tl.AssignedTo).Select(x => x.CompanyName).FirstOrDefault(),
                                   Department = dep.Where(x => x.UserId == tl.AssignedTo).Select(x => x.DepartmentName).FirstOrDefault(),
                                   RICompany = companyID == null ? "All" : cName,
                                   RIDepartment = departmentID == null ? "All" : dName,
                                   AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                                   AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                                   StautusTypeName = Status == null ? "All" : astatName,
                                   PriorityTypeName = Priority == null ? "All" : priritName,
                                   AssignedByName = alluser.Where(x => x.Id == tl.CreatorUserId).Select(x => x.FullName).FirstOrDefault(),
                                   AssigneeName = alluser.Where(x => x.Id == tl.AssignedTo).Select(x => x.FullName).FirstOrDefault(),
                                   DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                               }).ToList();
                    if (!ddd.Any())
                    {
                        ddd.Add(new TodolistDto
                        {
                            Title = string.Empty,
                            Description = string.Empty,
                            AutoCode = string.Empty,
                            TenantId = null,
                            DueDate = null,
                            CreationTime = DateTime.Now,
                            Id = 0,
                            ParentId = 0,
                            CreatorUserId = null,
                            Assignees = null,
                            Status = null,
                            StatusName = string.Empty,
                            RId = null,
                            Favorite = false,
                            FileAttachedCount = 0,
                            CommentCount = 0,
                            SubTaskCount = 0,
                            Priority = null,
                            Progress = null,
                            CreatedOn = null,
                            Company = null,
                            Department = null,
                            RICompany = companyID == null ? "All" : cName,
                            RIDepartment = departmentID == null ? "All" : dName,
                            AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                            AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                            StautusTypeName = Status == null ? "All" : astatName,
                            PriorityTypeName = Priority == null ? "All" : priritName,
                            AssignedByName = null,
                            DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                        });
                    }
                    return ddd;
                }
                if (From != null && To != null && Status != null && Priority == null && Title == null && assignedTo1 == null && Assignedby == null)
                {
                    var ddd = (from tl in todoList
                               join assign in todoAssignees on tl.Id equals assign.TodolistId
                               where (tl.CreationTime >= From && tl.CreationTime <= To && statusList.Contains(tl.Status ?? 0))
                               select new TodolistDto
                               {
                                   Title = tl.Title,
                                   Description = tl.Description,
                                   AutoCode = tl.AutoCode,
                                   TenantId = tl.TenantId,
                                   Status = tl.Status,
                                   StartDate = tl.Startdate,
                                   DueDate = tl.DueDate,
                                   Completiondate = tl.Completiondate,
                                   Favorite = tl.Favorite,
                                   Priority = tl.Priority,
                                   Progress = tl.Progress,
                                   CreatedOn = tl.CreationTime.ToString("dd/MM/yyyy"),
                                   Company = comp.Where(x => x.UserId == tl.AssignedTo).Select(x => x.CompanyName).FirstOrDefault(),
                                   Department = dep.Where(x => x.UserId == tl.AssignedTo).Select(x => x.DepartmentName).FirstOrDefault(),
                                   RICompany = companyID == null ? "All" : cName,
                                   RIDepartment = departmentID == null ? "All" : dName,
                                   AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                                   AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                                   StautusTypeName = Status == null ? "All" : astatName,
                                   PriorityTypeName = Priority == null ? "All" : priritName,
                                   AssignedByName = alluser.Where(x => x.Id == tl.CreatorUserId).Select(x => x.FullName).FirstOrDefault(),
                                   AssigneeName = alluser.Where(x => x.Id == tl.AssignedTo).Select(x => x.FullName).FirstOrDefault(),
                                   DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                               }).ToList();
                    if (!ddd.Any())
                    {
                        ddd.Add(new TodolistDto
                        {
                            Title = string.Empty,
                            Description = string.Empty,
                            AutoCode = string.Empty,
                            TenantId = null,
                            DueDate = null,
                            CreationTime = DateTime.Now,
                            Id = 0,
                            ParentId = 0,
                            CreatorUserId = null,
                            Assignees = null,
                            Status = null,
                            StatusName = string.Empty,
                            RId = null,
                            Favorite = false,
                            FileAttachedCount = 0,
                            CommentCount = 0,
                            SubTaskCount = 0,
                            Priority = null,
                            Progress = null,
                            CreatedOn = null,
                            Company = null,
                            Department = null,
                            RICompany = companyID == null ? "All" : cName,
                            RIDepartment = departmentID == null ? "All" : dName,
                            AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                            AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                            StautusTypeName = Status == null ? "All" : astatName,
                            PriorityTypeName = Priority == null ? "All" : priritName,
                            AssignedByName = null,
                            DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                        });
                    }
                    return ddd;
                }
                if (From != null && To != null && Status == null && Priority != null && Title == null && assignedTo1 == null && Assignedby == null)
                {
                    var ddd = (from tl in todoList
                               join assign in todoAssignees on tl.Id equals assign.TodolistId
                               where (tl.CreationTime >= From && tl.CreationTime <= To && priorityList.Contains(tl.Priority ?? 0))
                               select new TodolistDto
                               {
                                   Title = tl.Title,
                                   Description = tl.Description,
                                   AutoCode = tl.AutoCode,
                                   TenantId = tl.TenantId,
                                   Status = tl.Status,
                                   StartDate = tl.Startdate,
                                   DueDate = tl.DueDate,
                                   Completiondate = tl.Completiondate,
                                   Favorite = tl.Favorite,
                                   Priority = tl.Priority,
                                   Progress = tl.Progress,
                                   CreatedOn = tl.CreationTime.ToString("dd/MM/yyyy"),
                                   Company = comp.Where(x => x.UserId == tl.AssignedTo).Select(x => x.CompanyName).FirstOrDefault(),
                                   Department = dep.Where(x => x.UserId == tl.AssignedTo).Select(x => x.DepartmentName).FirstOrDefault(),
                                   RICompany = companyID == null ? "All" : cName,
                                   RIDepartment = departmentID == null ? "All" : dName,
                                   AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                                   AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                                   StautusTypeName = Status == null ? "All" : astatName,
                                   PriorityTypeName = Priority == null ? "All" : priritName,
                                   AssignedByName = alluser.Where(x => x.Id == tl.CreatorUserId).Select(x => x.FullName).FirstOrDefault(),
                                   AssigneeName = alluser.Where(x => x.Id == tl.AssignedTo).Select(x => x.FullName).FirstOrDefault(),
                                   DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",

                               }).ToList();
                    if (!ddd.Any())
                    {
                        ddd.Add(new TodolistDto
                        {
                            Title = string.Empty,
                            Description = string.Empty,
                            AutoCode = string.Empty,
                            TenantId = null,
                            DueDate = null,
                            CreationTime = DateTime.Now,
                            Id = 0,
                            ParentId = 0,
                            CreatorUserId = null,
                            Assignees = null,
                            Status = null,
                            StatusName = string.Empty,
                            RId = null,
                            Favorite = false,
                            FileAttachedCount = 0,
                            CommentCount = 0,
                            SubTaskCount = 0,
                            Priority = null,
                            Progress = null,
                            CreatedOn = null,
                            Company = null,
                            Department = null,
                            RICompany = companyID == null ? "All" : cName,
                            RIDepartment = departmentID == null ? "All" : dName,
                            AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                            AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                            StautusTypeName = Status == null ? "All" : astatName,
                            PriorityTypeName = Priority == null ? "All" : priritName,
                            AssignedByName = null,
                            DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                        });
                    }
                    return ddd;
                }
                if (From != null && To != null && Status == null && Priority == null && Title == null && assignedTo1 != null && Assignedby == null)
                {
                    var ddd = (from tl in todoList
                               join assign in todoAssignees on tl.Id equals assign.TodolistId
                               where (tl.CreationTime >= From && tl.CreationTime <= To && assignedToList.Contains(tl.AssignedTo ?? 0))
                               select new TodolistDto
                               {
                                   Title = tl.Title,
                                   Description = tl.Description,
                                   AutoCode = tl.AutoCode,
                                   TenantId = tl.TenantId,
                                   Status = tl.Status,
                                   StartDate = tl.Startdate,
                                   DueDate = tl.DueDate,
                                   Completiondate = tl.Completiondate,
                                   Favorite = tl.Favorite,
                                   Priority = tl.Priority,
                                   Progress = tl.Progress,
                                   CreatedOn = tl.CreationTime.ToString("dd/MM/yyyy"),
                                   Company = comp.Where(x => x.UserId == tl.AssignedTo).Select(x => x.CompanyName).FirstOrDefault(),
                                   Department = dep.Where(x => x.UserId == tl.AssignedTo).Select(x => x.DepartmentName).FirstOrDefault(),
                                   RICompany = companyID == null ? "All" : cName,
                                   RIDepartment = departmentID == null ? "All" : dName,
                                   AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                                   AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                                   StautusTypeName = Status == null ? "All" : astatName,
                                   PriorityTypeName = Priority == null ? "All" : priritName,
                                   AssignedByName = alluser.Where(x => x.Id == tl.CreatorUserId).Select(x => x.FullName).FirstOrDefault(),
                                   AssigneeName = alluser.Where(x => x.Id == tl.AssignedTo).Select(x => x.FullName).FirstOrDefault(),
                                   DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                               }).ToList();
                    if (!ddd.Any())
                    {
                        ddd.Add(new TodolistDto
                        {
                            Title = string.Empty,
                            Description = string.Empty,
                            AutoCode = string.Empty,
                            TenantId = null,
                            DueDate = null,
                            CreationTime = DateTime.Now,
                            Id = 0,
                            ParentId = 0,
                            CreatorUserId = null,
                            Assignees = null,
                            Status = null,
                            StatusName = string.Empty,
                            RId = null,
                            Favorite = false,
                            FileAttachedCount = 0,
                            CommentCount = 0,
                            SubTaskCount = 0,
                            Priority = null,
                            Progress = null,
                            CreatedOn = null,
                            Company = null,
                            Department = null,
                            RICompany = companyID == null ? "All" : cName,
                            RIDepartment = departmentID == null ? "All" : dName,
                            AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                            AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                            StautusTypeName = Status == null ? "All" : astatName,
                            PriorityTypeName = Priority == null ? "All" : priritName,
                            AssignedByName = null,
                            DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                        });
                    }
                    return ddd;
                }
                if (From != null && To != null && Status == null && Priority == null && Title == null && assignedTo1 == null && Assignedby != null)
                {
                    var ddd = (from tl in todoList
                               join assign in todoAssignees on tl.Id equals assign.TodolistId
                               where (tl.CreationTime >= From && tl.CreationTime <= To && assignedByList.Contains(tl.CreatorUserId ?? 0))
                               select new TodolistDto
                               {
                                   Title = tl.Title,
                                   Description = tl.Description,
                                   AutoCode = tl.AutoCode,
                                   TenantId = tl.TenantId,
                                   Status = tl.Status,
                                   StartDate = tl.Startdate,
                                   DueDate = tl.DueDate,
                                   Completiondate = tl.Completiondate,
                                   Favorite = tl.Favorite,
                                   Priority = tl.Priority,
                                   Progress = tl.Progress,
                                   CreatedOn = tl.CreationTime.ToString("dd/MM/yyyy"),
                                   Company = comp.Where(x => x.UserId == tl.AssignedTo).Select(x => x.CompanyName).FirstOrDefault(),
                                   Department = dep.Where(x => x.UserId == tl.AssignedTo).Select(x => x.DepartmentName).FirstOrDefault(),
                                   RICompany = companyID == null ? "All" : cName,
                                   RIDepartment = departmentID == null ? "All" : dName,
                                   AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                                   AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                                   StautusTypeName = Status == null ? "All" : astatName,
                                   PriorityTypeName = Priority == null ? "All" : priritName,
                                   AssignedByName = alluser.Where(x => x.Id == tl.CreatorUserId).Select(x => x.FullName).FirstOrDefault(),
                                   AssigneeName = alluser.Where(x => x.Id == tl.AssignedTo).Select(x => x.FullName).FirstOrDefault(),
                                   DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                               }).ToList();
                    if (!ddd.Any())
                    {
                        ddd.Add(new TodolistDto
                        {
                            Title = string.Empty,
                            Description = string.Empty,
                            AutoCode = string.Empty,
                            TenantId = null,
                            DueDate = null,
                            CreationTime = DateTime.Now,
                            Id = 0,
                            ParentId = 0,
                            CreatorUserId = null,
                            Assignees = null,
                            Status = null,
                            StatusName = string.Empty,
                            RId = null,
                            Favorite = false,
                            FileAttachedCount = 0,
                            CommentCount = 0,
                            SubTaskCount = 0,
                            Priority = null,
                            Progress = null,
                            CreatedOn = null,
                            Company = null,
                            Department = null,
                            RICompany = companyID == null ? "All" : cName,
                            RIDepartment = departmentID == null ? "All" : dName,
                            AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                            AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                            StautusTypeName = Status == null ? "All" : astatName,
                            PriorityTypeName = Priority == null ? "All" : priritName,
                            AssignedByName = null,
                            DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                        });
                    }
                    return ddd;
                }
                if (From != null && To != null && Status != null && Priority == null && Title == null && assignedTo1 != null && Assignedby == null)
                {
                    var ddd = (from tl in todoList
                               join assign in todoAssignees on tl.Id equals assign.TodolistId
                               where (tl.CreationTime >= From && tl.CreationTime <= To && statusList.Contains(tl.Status ?? 0) && assignedToList.Contains(tl.AssignedTo ?? 0))
                               select new TodolistDto
                               {
                                   Title = tl.Title,
                                   Description = tl.Description,
                                   AutoCode = tl.AutoCode,
                                   TenantId = tl.TenantId,
                                   Status = tl.Status,
                                   StartDate = tl.Startdate,
                                   DueDate = tl.DueDate,
                                   Completiondate = tl.Completiondate,
                                   Favorite = tl.Favorite,
                                   Priority = tl.Priority,
                                   Progress = tl.Progress,
                                   CreatedOn = tl.CreationTime.ToString("dd/MM/yyyy"),
                                   Company = comp.Where(x => x.UserId == tl.AssignedTo).Select(x => x.CompanyName).FirstOrDefault(),
                                   Department = dep.Where(x => x.UserId == tl.AssignedTo).Select(x => x.DepartmentName).FirstOrDefault(),
                                   RICompany = companyID == null ? "All" : cName,
                                   RIDepartment = departmentID == null ? "All" : dName,
                                   AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                                   AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                                   StautusTypeName = Status == null ? "All" : astatName,
                                   PriorityTypeName = Priority == null ? "All" : priritName,
                                   AssignedByName = alluser.Where(x => x.Id == tl.CreatorUserId).Select(x => x.FullName).FirstOrDefault(),
                                   AssigneeName = alluser.Where(x => x.Id == tl.AssignedTo).Select(x => x.FullName).FirstOrDefault(),
                                   DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                               }).ToList();
                    if (!ddd.Any())
                    {
                        ddd.Add(new TodolistDto
                        {
                            Title = string.Empty,
                            Description = string.Empty,
                            AutoCode = string.Empty,
                            TenantId = null,
                            DueDate = null,
                            CreationTime = DateTime.Now,
                            Id = 0,
                            ParentId = 0,
                            CreatorUserId = null,
                            Assignees = null,
                            Status = null,
                            StatusName = string.Empty,
                            RId = null,
                            Favorite = false,
                            FileAttachedCount = 0,
                            CommentCount = 0,
                            SubTaskCount = 0,
                            Priority = null,
                            Progress = null,
                            CreatedOn = null,
                            Company = null,
                            Department = null,
                            RICompany = companyID == null ? "All" : cName,
                            RIDepartment = departmentID == null ? "All" : dName,
                            AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                            AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                            StautusTypeName = Status == null ? "All" : astatName,
                            PriorityTypeName = Priority == null ? "All" : priritName,
                            AssignedByName = null,
                            DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                        });
                    }
                    return ddd;
                }
                if (From != null && To != null && Status == null && Priority != null && Title == null && assignedTo1 != null && Assignedby == null)
                {
                    var ddd = (from tl in todoList
                               join assign in todoAssignees on tl.Id equals assign.TodolistId
                               where (tl.CreationTime >= From && tl.CreationTime <= To && priorityList.Contains(tl.Priority ?? 0) && assignedToList.Contains(tl.AssignedTo ?? 0))
                               select new TodolistDto
                               {
                                   Title = tl.Title,
                                   Description = tl.Description,
                                   AutoCode = tl.AutoCode,
                                   TenantId = tl.TenantId,
                                   Status = tl.Status,
                                   StartDate = tl.Startdate,
                                   DueDate = tl.DueDate,
                                   Completiondate = tl.Completiondate,
                                   Favorite = tl.Favorite,
                                   Priority = tl.Priority,
                                   Progress = tl.Progress,
                                   CreatedOn = tl.CreationTime.ToString("dd/MM/yyyy"),
                                   Company = comp.Where(x => x.UserId == tl.AssignedTo).Select(x => x.CompanyName).FirstOrDefault(),
                                   Department = dep.Where(x => x.UserId == tl.AssignedTo).Select(x => x.DepartmentName).FirstOrDefault(),
                                   RICompany = companyID == null ? "All" : cName,
                                   RIDepartment = departmentID == null ? "All" : dName,
                                   AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                                   AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                                   StautusTypeName = Status == null ? "All" : astatName,
                                   PriorityTypeName = Priority == null ? "All" : priritName,
                                   AssignedByName = alluser.Where(x => x.Id == tl.CreatorUserId).Select(x => x.FullName).FirstOrDefault(),
                                   AssigneeName = alluser.Where(x => x.Id == tl.AssignedTo).Select(x => x.FullName).FirstOrDefault(),
                                   DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                               }).ToList();
                    if (!ddd.Any())
                    {
                        ddd.Add(new TodolistDto
                        {
                            Title = string.Empty,
                            Description = string.Empty,
                            AutoCode = string.Empty,
                            TenantId = null,
                            DueDate = null,
                            CreationTime = DateTime.Now,
                            Id = 0,
                            ParentId = 0,
                            CreatorUserId = null,
                            Assignees = null,
                            Status = null,
                            StatusName = string.Empty,
                            RId = null,
                            Favorite = false,
                            FileAttachedCount = 0,
                            CommentCount = 0,
                            SubTaskCount = 0,
                            Priority = null,
                            Progress = null,
                            CreatedOn = null,
                            Company = null,
                            Department = null,
                            RICompany = companyID == null ? "All" : cName,
                            RIDepartment = departmentID == null ? "All" : dName,
                            AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                            AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                            StautusTypeName = Status == null ? "All" : astatName,
                            PriorityTypeName = Priority == null ? "All" : priritName,
                            AssignedByName = null,
                            DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                        });
                    }
                    return ddd;
                }
                if (From != null && To != null && Status != null && Priority == null && Title == null && assignedTo1 == null && Assignedby != null)
                {
                    var ddd = (from tl in todoList
                               join assign in todoAssignees on tl.Id equals assign.TodolistId
                               where (tl.CreationTime >= From && tl.CreationTime <= To && statusList.Contains(tl.Status ?? 0) && assignedByList.Contains(tl.CreatorUserId ?? 0))
                               select new TodolistDto
                               {
                                   Title = tl.Title,
                                   Description = tl.Description,
                                   AutoCode = tl.AutoCode,
                                   TenantId = tl.TenantId,
                                   StartDate = tl.Startdate,
                                   DueDate = tl.DueDate,
                                   Completiondate = tl.Completiondate,
                                   Favorite = tl.Favorite,
                                   Priority = tl.Priority,
                                   Progress = tl.Progress,
                                   CreatedOn = tl.CreationTime.ToString("dd/MM/yyyy"),
                                   Company = comp.Where(x => x.UserId == tl.AssignedTo).Select(x => x.CompanyName).FirstOrDefault(),
                                   Department = dep.Where(x => x.UserId == tl.AssignedTo).Select(x => x.DepartmentName).FirstOrDefault(),
                                   RICompany = companyID == null ? "All" : cName,
                                   RIDepartment = departmentID == null ? "All" : dName,
                                   AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                                   AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                                   StautusTypeName = Status == null ? "All" : astatName,
                                   PriorityTypeName = Priority == null ? "All" : priritName,
                                   AssignedByName = alluser.Where(x => x.Id == tl.CreatorUserId).Select(x => x.FullName).FirstOrDefault(),
                                   AssigneeName = alluser.Where(x => x.Id == tl.AssignedTo).Select(x => x.FullName).FirstOrDefault(),
                                   DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                               }).ToList();
                    if (!ddd.Any())
                    {
                        ddd.Add(new TodolistDto
                        {
                            Title = string.Empty,
                            Description = string.Empty,
                            AutoCode = string.Empty,
                            TenantId = null,
                            DueDate = null,
                            CreationTime = DateTime.Now,
                            Id = 0,
                            ParentId = 0,
                            CreatorUserId = null,
                            Assignees = null,
                            Status = null,
                            StatusName = string.Empty,
                            RId = null,
                            Favorite = false,
                            FileAttachedCount = 0,
                            CommentCount = 0,
                            SubTaskCount = 0,
                            Priority = null,
                            Progress = null,
                            CreatedOn = null,
                            Company = null,
                            Department = null,
                            RICompany = companyID == null ? "All" : cName,
                            RIDepartment = departmentID == null ? "All" : dName,
                            AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                            AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                            StautusTypeName = Status == null ? "All" : astatName,
                            PriorityTypeName = Priority == null ? "All" : priritName,
                            AssignedByName = null,
                            DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                        });
                    }
                    return ddd;
                }
                if (From != null && To != null && Status == null && Priority != null && Title == null && assignedTo1 == null && Assignedby != null)
                {
                    var ddd = (from tl in todoList
                               join assign in todoAssignees on tl.Id equals assign.TodolistId
                               where (tl.CreationTime >= From && tl.CreationTime <= To && priorityList.Contains(tl.Priority ?? 0) && assignedByList.Contains(tl.CreatorUserId ?? 0))
                               select new TodolistDto
                               {
                                   Title = tl.Title,
                                   Description = tl.Description,
                                   AutoCode = tl.AutoCode,
                                   TenantId = tl.TenantId,
                                   Status = tl.Status,
                                   StartDate = tl.Startdate,
                                   DueDate = tl.DueDate,
                                   Completiondate = tl.Completiondate,
                                   Favorite = tl.Favorite,
                                   Priority = tl.Priority,
                                   Progress = tl.Progress,
                                   CreatedOn = tl.CreationTime.ToString("dd/MM/yyyy"),
                                   Company = comp.Where(x => x.UserId == tl.AssignedTo).Select(x => x.CompanyName).FirstOrDefault(),
                                   Department = dep.Where(x => x.UserId == tl.AssignedTo).Select(x => x.DepartmentName).FirstOrDefault(),
                                   RICompany = companyID == null ? "All" : cName,
                                   RIDepartment = departmentID == null ? "All" : dName,
                                   AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                                   AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                                   StautusTypeName = Status == null ? "All" : astatName,
                                   PriorityTypeName = Priority == null ? "All" : priritName,
                                   AssignedByName = alluser.Where(x => x.Id == tl.CreatorUserId).Select(x => x.FullName).FirstOrDefault(),
                                   AssigneeName = alluser.Where(x => x.Id == tl.AssignedTo).Select(x => x.FullName).FirstOrDefault(),
                                   DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                               }).ToList();
                    if (!ddd.Any())
                    {
                        ddd.Add(new TodolistDto
                        {
                            Title = string.Empty,
                            Description = string.Empty,
                            AutoCode = string.Empty,
                            TenantId = null,
                            DueDate = null,
                            CreationTime = DateTime.Now,
                            Id = 0,
                            ParentId = 0,
                            CreatorUserId = null,
                            Assignees = null,
                            Status = null,
                            StatusName = string.Empty,
                            RId = null,
                            Favorite = false,
                            FileAttachedCount = 0,
                            CommentCount = 0,
                            SubTaskCount = 0,
                            Priority = null,
                            Progress = null,
                            CreatedOn = null,
                            Company = null,
                            Department = null,
                            RICompany = companyID == null ? "All" : cName,
                            RIDepartment = departmentID == null ? "All" : dName,
                            AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                            AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                            StautusTypeName = Status == null ? "All" : astatName,
                            PriorityTypeName = Priority == null ? "All" : priritName,
                            AssignedByName = null,
                            DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                        });
                    }
                    return ddd;
                }
                if (From == null && To == null && Status == null && Priority == null && Title == null && assignedTo1 == null && Assignedby == null)
                {
                    var ddd = (from tl in todoList
                               join assign in todoAssignees on tl.Id equals assign.TodolistId                     
                               select new TodolistDto
                               {
                                   Title = tl.Title,
                                   Description = tl.Description,
                                   AutoCode = tl.AutoCode,
                                   TenantId = tl.TenantId,
                                   Status = tl.Status,
                                   StartDate = tl.Startdate ,
                                   DueDate =  tl.DueDate,
                                   Completiondate = tl.Completiondate,
                                   Favorite = tl.Favorite,
                                   Priority = tl.Priority,
                                   Progress = tl.Progress,
                                   CreatedOn = tl.CreationTime.ToString("dd/MM/yyyy"),
                                   Company = comp.Where(x => x.UserId == tl.AssignedTo).Select(x => x.CompanyName).FirstOrDefault(),
                                   Department = dep.Where(x => x.UserId == tl.AssignedTo).Select(x => x.DepartmentName).FirstOrDefault(),
                                   RICompany = companyID == null ? "All" : cName,
                                   RIDepartment = departmentID == null ? "All" : dName,
                                   AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                                   AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                                   StautusTypeName = Status == null ? "All" : astatName,
                                   PriorityTypeName = Priority == null ? "All" : priritName,
                                   AssignedByName = alluser.Where(x => x.Id == tl.CreatorUserId).Select(x => x.FullName).FirstOrDefault(),
                                   AssigneeName = alluser.Where(x => x.Id == tl.AssignedTo).Select(x => x.FullName).FirstOrDefault(),
                                   DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                               }).ToList();
                    if (!ddd.Any())
                    {
                        ddd.Add(new TodolistDto
                        {
                            Title = string.Empty,
                            Description = string.Empty,
                            AutoCode = string.Empty,
                            TenantId = null,
                            DueDate = null,
                            CreationTime = DateTime.Now,
                            Id = 0,
                            ParentId = 0,
                            CreatorUserId = null,
                            Assignees = null,
                            Status = null,
                            StatusName = string.Empty,
                            RId = null,
                            Favorite = false,
                            FileAttachedCount = 0,
                            CommentCount = 0,
                            SubTaskCount = 0,
                            Priority = null,
                            Progress = null,
                            CreatedOn = null,
                            Company = null,
                            Department = null,
                            RICompany = companyID == null ? "All" : cName,
                            RIDepartment = departmentID == null ? "All" : dName,
                            AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                            AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                            StautusTypeName = Status == null ? "All" : astatName,
                            PriorityTypeName = Priority == null ? "All" : priritName,
                            AssignedByName = null,
                            DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                        });
                    }
                    return ddd;
                }
                //var ddd = (from tl in todoList
                //           join assign in todoAssignees on tl.Id equals assign.TodolistId 
                //           join st in TaskStatusList on tl.Status equals st.Id 
                //           join pt in TaskPriorityList on tl.Priority equals pt.Id 
                //           where (assignedToList.Contains((long)tl.AssignedTo) && statusList.Contains((int)tl.Status)) ||
                //                 (assignedToList.Contains((long)tl.AssignedTo) && priorityList.Contains((int)tl.Priority)) ||
                //                 (assignedByList.Contains((long)tl.CreatorUserId) && statusList.Contains((int)tl.Status)) ||
                //                 (assignedByList.Contains((long)tl.CreatorUserId) && priorityList.Contains((int)tl.Priority)) ||
                //                  statusList.Contains((int)tl.Status) &&
                //                  priorityList.Contains((int)tl.Priority) && 
                //                 (tl.CreationTime >= From && tl.CreationTime <= To)

                //           select new TodolistDto
                //           {
                //               Title = tl.Title,
                //               Description = tl.Description,
                //               AutoCode = tl.AutoCode ,
                //               TenantId = tl.TenantId,
                //               Status = tl.Status,
                //               StatusName = st != null ? st.StatusName : "Unknown",
                //               PriorityName = pt != null ? pt.PriorityName : "Unknown",
                //               Favorite =  tl.Favorite,
                //               Priority =  tl.Priority,
                //               Progress = tl.Progress,
                //               CreatedOn = tl.CreationTime.ToString("dd/MM/yyyy"),
                //               Company = comp.Where(x => x.UserId == tl.AssignedTo).Select(x => x.CompanyName).FirstOrDefault(),
                //               Department = dep.Where(x => x.UserId == tl.AssignedTo).Select(x => x.DepartmentName).FirstOrDefault(),
                //               RICompany = companyID == null ? "All" : cName,
                //               RIDepartment = departmentID == null ? "All" : dName,
                //               AssignedByTypeName = Assignedby == null ? "All" : assignedByName,
                //               AsigneeToName = assignedTo1 == null ? "All" : assignedToName,
                //               StautusTypeName = Status == null ? "All" : astatName,
                //               PriorityTypeName = Priority == null ? "All" : priritName,
                //               AssignedByName = alluser.Where(x => x.Id == tl.CreatorUserId).Select(x => x.FullName).FirstOrDefault(),
                //               DateRange = (From == null || To == null) ? "All" : $"{From:yyyy-MM-dd} to {To:yyyy-MM-dd}",
                //           }).ToList();


                return null;

            }

            return null;
        }

        public async Task<List<TodolistDto>> TaskReportFilter(string Assignedby, string assignedTo1, string Status, string Priority,
                                       DateTime? From, DateTime? To, string Title, string companyID, string departmentID)
        {
          
            var parameters = new SqlParameter[]
{
                new SqlParameter("@Assignedby", Assignedby),
    new SqlParameter("@assignedTo1", assignedTo1),
    new SqlParameter("@Status", Status),
    new SqlParameter("@Priority", Priority),
    new SqlParameter("@From", From),
    new SqlParameter("@To", To),
    new SqlParameter("@Title", Title),
    new SqlParameter("@companyID", companyID),
    new SqlParameter("@departmentID", departmentID)
};
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetTodoTaskReport", parameters);
           
            return data.Select(tl=> new TodolistDto
            {
                Title = tl.Title,
                Description = tl.Description,
                AutoCode = tl.AutoCode,
                TenantId = tl.TenantId,
                Status = tl.Status,

                Favorite = tl.Favorite,
                Priority = tl.Priority,
                Progress = tl.Progress,
                CreatedOn = tl.CreationTime.ToString("dd/MM/yyyy"),
               
            }).ToList();
        }

    }
}