

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.WorkManagement.Exporting;
using GRC.WorkManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using GRC.StoreProcedure;
using GRC.Authorization.Users;
using GRC.MRM;
using Abp.Net.Mail;
using GRC.Notifications;
using GRC.Authorization.Users.Dto;
using Abp.Linq;
using GRC.DocumentControl.Dtos;
using Abp.Domain.Uow;
using Abp.UI;
using Abp;
using GRC.MRM.Dtos;
using GRC.Common;
using GRC.LookUps;
using GRC.LookUps.Dtos;
using System.Text.RegularExpressions;
using Abp.Notifications;
using System.Globalization;
using static Abp.Zero.Configuration.AbpZeroSettingNames;
using Microsoft.AspNetCore.Mvc.Rendering;
using Abp.Timing;
using Microsoft.AspNetCore.Http;
using Microsoft.WindowsAzure.Storage.Blob;
using System.IO;
using GRC.FileStorage;
using Abp.Localization;

namespace GRC.WorkManagement
{
	[AbpAuthorize(AppPermissions.Pages_Projects)]
    public class ProjectsAppService : GRCAppServiceBase, IProjectsAppService
    {
		 private readonly IRepository<Project> _projectRepository;
		 private readonly IProjectsExcelExporter _projectsExcelExporter;
		private readonly IStoreProcedureRepository _storeProcedureRepository;
		private readonly IRepository<ProjectAssignee> _projectAssigneeRepository;
		private readonly IRepository<User, long> _lookup_userRepository;
		private readonly IRepository<Todolist> _todolistRepository;
		private readonly IEmailSender _emailSender;
		private readonly IUserEmailer _userEmailer;
		private readonly IAppNotifier _appNotifier;
		private readonly UserManager _userManager;
		private readonly IRepository<MRM.TaskStatus> _taskStatusRepository;
		private readonly IRepository<TaskPriority> _taskPriorityRepository;
		private readonly IRepository<ProjectFile> _projectFileRepository;
		private readonly IRepository<ProjectTag> _projectTagRepository;
		private readonly IRepository<ProjectDependency> _projectDependencyRepository;
		private readonly IRepository<ApplicationComments> _applicationCommentsRepository;
		private readonly IRepository<Weekday> _weekdayRepository;
        private readonly IBlobMethods _blobMethods;

        public IAsyncQueryableExecuter AsyncQueryableExecuter
		{
			get;
			set;
		}

		public ProjectsAppService(IBlobMethods blobMethods,UserManager userManager,IRepository<Weekday> weekdayRepository ,IRepository<ApplicationComments> applicationCommentsRepository,IRepository<ProjectDependency> projectDependencyRepository,IRepository<ProjectTag> projectTagRepository,IRepository<ProjectFile> projectFileRepository,IRepository<TaskPriority> taskPriorityRepository,IRepository<MRM.TaskStatus> taskStatusRepository,IAppNotifier appNotifier,IUserEmailer userEmailer,IEmailSender emailSender,IRepository<Todolist> todolistRepository,IRepository<User, long> lookup_userRepository,IRepository<ProjectAssignee> projectAssigneeRepository,IStoreProcedureRepository storeProcedureRepository,IRepository<Project> projectRepository, IProjectsExcelExporter projectsExcelExporter ) 
		  {
			_blobMethods = blobMethods;
            _projectRepository = projectRepository;
			_projectsExcelExporter = projectsExcelExporter;
			_storeProcedureRepository = storeProcedureRepository;
			_projectAssigneeRepository = projectAssigneeRepository;
			_lookup_userRepository = lookup_userRepository;
			_todolistRepository = todolistRepository;
			_emailSender = emailSender;
			_userManager = userManager;
			_userEmailer = userEmailer;
			_appNotifier = appNotifier;
			_taskStatusRepository = taskStatusRepository;
			_taskPriorityRepository = taskPriorityRepository;
			_projectFileRepository = projectFileRepository;
			_projectTagRepository = projectTagRepository;
			_projectDependencyRepository = projectDependencyRepository;
			_applicationCommentsRepository = applicationCommentsRepository;
			_weekdayRepository = weekdayRepository;
		  }

		public async Task<PagedResultDto<GetProjectForViewDto>> GetAll(GetAllProjectsInput input)
		{
			//var UserAccess = (from o7 in _projectAssigneeRepository.GetAll()
			//				  join o51 in _lookup_userRepository.GetAll() on o7.UserId equals o51.Id
			//				  where o7.ProjectId == input.Id
			//				  select o51.Id).ToArray();

			//OpenAI API Call//////////////////


			//var api = new OpenAIClient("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", null);
			//var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-davinci-003");
			//var result = await api.CompletionEndpoint.CreateCompletionAsync("Can you list all risks associated with the following activity : Cybersecurity Management", engine: model, temperature: 0.7, max_tokens: 1875, frequencyPenalty: 0, presencePenalty: 0);
			//Console.WriteLine(result.ToString().Split('.').Skip(1));
			//var result1 = result.ToString().Split('.').Skip(1).Where(c => char.IsDigit(c, c.Length - 1)).Select(s => s.Substring(0, s.IndexOf("\n"))).ToList();

			var filteredProjects = _projectRepository.GetAll()
						 .Include(e => e.ProjectAssignees)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter) || e.Icon.Contains(input.Filter) || e.Color.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
						.WhereIf(input.MinAccessTypeFilter != null, e => e.AccessType >= input.MinAccessTypeFilter)
						.WhereIf(input.MaxAccessTypeFilter != null, e => e.AccessType <= input.MaxAccessTypeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IconFilter), e => e.Icon == input.IconFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ColorFilter), e => e.Color == input.ColorFilter)
						.WhereIf(input.MinStartdateFilter != null, e => e.Startdate >= input.MinStartdateFilter)
						.WhereIf(input.MaxStartdateFilter != null, e => e.Startdate <= input.MaxStartdateFilter)
						.WhereIf(input.MinEnddateFilter != null, e => e.Enddate >= input.MinEnddateFilter)
						.WhereIf(input.MaxEnddateFilter != null, e => e.Enddate <= input.MaxEnddateFilter)
						.Where(e => e.Type == 1); // && (e.ProjectAssignees.Any(c=>c.UserId==AbpSession.UserId)|| e.CreatorUserId== AbpSession.UserId && e.AccessType == 1)  || e.AccessType==2);

			var pagedAndFilteredProjects = filteredProjects
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var projects = (from o in pagedAndFilteredProjects
							join o7 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o7.Id into j7
							from s7 in j7.DefaultIfEmpty()

							let Assignees = (from o7 in _projectAssigneeRepository.GetAll()
											 join o51 in _lookup_userRepository.GetAll() on o7.UserId equals o51.Id
											 where o.Id == o7.ProjectId
											 select o51).ToList()
							//let UserAccess = (from o7 in _projectAssigneeRepository.GetAll()
							//                  join o51 in _lookup_userRepository.GetAll() on o7.UserId equals o51.Id
							//                  where o.Id == o7.ProjectId
							//                  select o51.Id).ToList()
							select new GetProjectForViewDto()
							{
								Project = new ProjectDto
								{
									Name = o.Name,
									Description = o.Description,
									AccessType = o.AccessType,
									Icon = o.Icon,
									Color = o.Color,
									Startdate = o.Startdate,
									Enddate = o.Enddate,
									Id = o.Id,
									CreatorUserId = o.CreatorUserId,
									CreationTime=o.CreationTime,
									OrganizationUnitId=o.OrganizationUnitId,
									
								},
								FullName = s7 == null || s7.FullName == null ? "" : s7.FullName.ToString(),
								Assignees = ObjectMapper.Map<List<UserListDto>>(Assignees),
								//UserAccess= UserAccess
							});//.Where(e=>e.UserAccess.Contains(AbpSession.UserId.Value));

            var totalCount = await filteredProjects.CountAsync();

            return new PagedResultDto<GetProjectForViewDto>(
                totalCount,
                await projects.ToListAsync()
            );
         }

		public async Task<PagedResultDto<GetProjectForViewDto>> GetAllShared(GetAllProjectsInput input)
		{
			
			var filteredProjects = _projectRepository.GetAll()
						 .Include(e => e.ProjectAssignees)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter) || e.Icon.Contains(input.Filter) || e.Color.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
						.WhereIf(input.MinAccessTypeFilter != null, e => e.AccessType >= input.MinAccessTypeFilter)
						.WhereIf(input.MaxAccessTypeFilter != null, e => e.AccessType <= input.MaxAccessTypeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IconFilter), e => e.Icon == input.IconFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ColorFilter), e => e.Color == input.ColorFilter)
						.WhereIf(input.MinStartdateFilter != null, e => e.Startdate >= input.MinStartdateFilter)
						.WhereIf(input.MaxStartdateFilter != null, e => e.Startdate <= input.MaxStartdateFilter)
						.WhereIf(input.MinEnddateFilter != null, e => e.Enddate >= input.MinEnddateFilter)
						.WhereIf(input.MaxEnddateFilter != null, e => e.Enddate <= input.MaxEnddateFilter)
						.Where(e => e.ParentId != null && e.ProjectAssignees.Any(c => c.UserId == AbpSession.UserId) && (e.Type==4 || e.Type==3 |e.Type==2) && e.ParentId !=e.Id);

			var pagedAndFilteredProjects = filteredProjects
				.OrderBy(input.Sorting ?? "id asc")
				.PageBy(input);

			var projects = (from o in pagedAndFilteredProjects
							join o7 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o7.Id into j7
							from s7 in j7.DefaultIfEmpty()

							let Assignees = (from o7 in _projectAssigneeRepository.GetAll()
											 join o51 in _lookup_userRepository.GetAll() on o7.UserId equals o51.Id
											 where o.Id == o7.ProjectId
											 select o51).ToList()
							//let UserAccess = (from o7 in _projectAssigneeRepository.GetAll()
							//                  join o51 in _lookup_userRepository.GetAll() on o7.UserId equals o51.Id
							//                  where o.Id == o7.ProjectId
							//                  select o51.Id).ToList()
							select new GetProjectForViewDto()
							{
								Project = new ProjectDto
								{
									Name = o.Name,
									Description = o.Description,
									AccessType = o.AccessType,
									Icon = o.Icon,
									Color = o.Color,
									Startdate = o.Startdate,
									Enddate = o.Enddate,
									Id = o.Id,
									CreatorUserId = o.CreatorUserId,
									Type=o.Type,
									CreationTime=o.CreationTime,
									OrganizationUnitId=o.OrganizationUnitId,

								},
								FullName = s7 == null || s7.FullName == null ? "" : s7.FullName.ToString(),
								Assignees = ObjectMapper.Map<List<UserListDto>>(Assignees),
								//UserAccess= UserAccess
							});//.Where(e=>e.UserAccess.Contains(AbpSession.UserId.Value));

			var totalCount = await filteredProjects.CountAsync();

			return new PagedResultDto<GetProjectForViewDto>(
				totalCount,
				await projects.ToListAsync()
			);
		}

		//public async Task<PagedResultDto<GetProjectForViewDto>> GetProjectChilds(GetAllProjectsInput input)
		//{

		//	var parameters = new SqlParameter[] {
		//		new  SqlParameter("@Id", input.Id),
		//	   new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
		//		};

		//		var projects = ObjectMapper.Map<List<ProjectDto>>(await _storeProcedureRepository.GetStoreProcedureService("GetProjectChilds", parameters));
		//		var data = from o in projects
		//				   join o7 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o7.Id into j7
		//				   from s7 in j7.DefaultIfEmpty()
		//				   where o.Type==3

		//				   let Assignees = (from o7 in _projectAssigneeRepository.GetAll()
		//									join o51 in _lookup_userRepository.GetAll() on o7.UserId equals o51.Id
		//									where o.Id == o7.ProjectId
		//									select o51).ToList()
		//				   select new GetProjectForViewDto()
		//				   {
		//					   Project = new ProjectDto
		//					   {
		//						   Name = o.Name,
		//						   Description = o.Description,
		//						   AccessType = o.AccessType,
		//						   Icon = o.Icon,
		//						   Color = o.Color,
		//						   Startdate = o.Startdate,
		//						   Enddate = o.Enddate,
		//						   Id = o.Id,
		//						   CreatorUserId = o.CreatorUserId,
		//						   Type = o.Type,
		//						   Status = o.Status,
		//						   Priority = o.Priority,
		//						   Progress = o.Progress,
		//						   ParentId = o.ParentId,
		//						   CreationTime = o.CreationTime

		//					   },
		//					   FullName = s7 == null || s7.FullName == null ? "" : s7.FullName.ToString(),
		//					   Assignees = ObjectMapper.Map<List<UserListDto>>(Assignees),
		//					   ProjectFiles = ObjectMapper.Map<List<ProjectFileDto>>(_projectFileRepository.GetAll().Where(c => c.ProjectId == Id).ToList())


		//				   };
		//	var totalCount = await data.CountAsync();

		//	return new PagedResultDto<GetProjectForViewDto>(
		//		totalCount,
		//		await data.ToListAsync()
		//	);
		//}



		public async Task<IQueryable<GetProjectForViewDto>> GetBoard(GetAllProjectsInput input)
		{
			var subTaskCounts = await _projectRepository.GetAll().Where(c=>c.Type==4)
			   .GroupBy(x => x.ParentId)
			   .Select(groupedRoles => new
			   {
				   ParentId = groupedRoles.Key,
				   count = groupedRoles.Count()
			   }).ToDictionaryAsync(x => x.ParentId, y => y.count);
		//	var fileAttacheed = //await _projectFileRepository.GetAll().Where(c => c.ProjectId == input.Id).CountAsync();
		//	var comments = await _applicationCommentsRepository.GetAll().Where(c => c.MasterRecordId == input.Id && c.ModuleId==(int)GRC.Status.ModuleStatusNames.ChatModuleName.Project).CountAsync();

			var viewModel = from tl in  _projectRepository.GetAll() 

							join o2 in _taskStatusRepository.GetAll() on tl.Status equals o2.Id into j2
							from s2 in j2.DefaultIfEmpty()

							join o3 in _taskPriorityRepository.GetAll() on tl.Priority equals o3.Id into j3
							from s3 in j3.DefaultIfEmpty()

							let Assignees = (from o7 in _projectAssigneeRepository.GetAll()
                                             join o51 in _lookup_userRepository.GetAll() on o7.UserId equals o51.Id
                                             where tl.Id == o7.ProjectId
                                             select o51).ToList()
                            

                			 where tl.ParentId==input.Id

                            select new GetProjectForViewDto()
							 {
								 Project = new ProjectDto
								 {
									 Name = tl == null ? string.Empty : tl.Name,
									 Description = tl == null ? string.Empty : tl.Description,
									 AccessType = tl == null ? null : tl.AccessType,
									 Icon = tl == null ? string.Empty : tl.Icon,
									 Color = tl == null ? string.Empty : tl.Color,
									 Startdate = tl == null ? null : tl.Startdate,
									 Enddate = tl == null ? null : tl.Enddate,
									 Id = tl == null ? 0: tl.Id,
									 CreatorUserId = tl == null ? 0 : tl.CreatorUserId,
									 Type = tl == null ? null : tl.Type,
									 Progress = tl == null ? null : tl.Progress,
									 ParentId = tl == null ? null : tl.ParentId,
									 Status = tl == null ? null : tl.Status,
									 Priority = tl == null ? null : tl.Priority,

								 },
								 StatusName =s2 == null || s2.TaskName == null ? "" : s2.TaskName.ToString(),
								 PriorityName = s3 == null || s3.PriorityName == null ? "" : s3.PriorityName.ToString(),
								 Assignees = ObjectMapper.Map<List<UserListDto>>(Assignees),
								 FileAttachedCount=  _applicationCommentsRepository.GetAll().Where(c => c.MasterRecordId == tl.Id && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project  && (c.Comment.Contains("[file]") || c.Comment.Contains("[image]"))).Count(),
								 CommentCount = _applicationCommentsRepository.GetAll().Where(c => c.MasterRecordId == tl.Id && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project).Count(),
								 SubTaskCount = tl==null ? 0 : subTaskCounts.ContainsKey(tl.ParentId) ? subTaskCounts[tl.ParentId] : 0
		                      };




			return viewModel.AsQueryable(); ;
		}
		[UnitOfWork]
		public async Task<List<TaskStatusDto>> GetStatus(int? id)
		{
			var TaskStatusList = ObjectMapper.Map<List<TaskStatusDto>>(_taskStatusRepository.GetAll().Where(c=>c.ProjectId==id).OrderBy(c => c.SerialNo));
			if(TaskStatusList.Count()==0)
            {
				List<TaskStatusDto> StatusList = new List<TaskStatusDto>
			    {
				  new TaskStatusDto { TaskName = "New", Color ="#6576ff"  },
				  new TaskStatusDto { TaskName = "Working On It", Color = "#02BCD4" },
				  new TaskStatusDto { TaskName = "On Hold", Color = "#E80231" },
				  new TaskStatusDto { TaskName = "Completed", Color = "#2ECD6F" },
				//  new TaskStatusDto { TaskName = "Cancelled", Color = "rgb(230, 81, 0)" },

		        };
				TaskStatusList.AddRange(StatusList);
				int i = 1;
				foreach (var itm in TaskStatusList)
				{
                    MRM.TaskStatus Status = new MRM.TaskStatus();
					Status.ProjectId = id;
					Status.SerialNo = i;
					Status.TaskName = itm.TaskName;
					Status.Color = itm.Color;

					if (AbpSession.TenantId != null)
					{
						Status.TenantId = (int?)AbpSession.TenantId;
					}
					await _taskStatusRepository.InsertAsync(Status);
					await CurrentUnitOfWork.SaveChangesAsync();

					i++;
				}
				 TaskStatusList = ObjectMapper.Map<List<TaskStatusDto>>(_taskStatusRepository.GetAll().Where(c => c.ProjectId == id).OrderBy(c => c.SerialNo));

			}


			return TaskStatusList;
		}
		public async Task<List<DocumentManagementUserLookupTableDto>> GetStatuses(int? id)
		{
			var TaskStatusList = ObjectMapper.Map<List<TaskStatusDto>>(_taskStatusRepository.GetAll().Where(c => c.ProjectId == id).OrderBy(c => c.SerialNo));
			if (TaskStatusList.Count() == 0)
			{
				List<TaskStatusDto> StatusList = new List<TaskStatusDto>
				{
				 new TaskStatusDto { TaskName = "New", Color ="#6576ff"  },
				  new TaskStatusDto { TaskName = "Working On It", Color = "#02BCD4" },
				  new TaskStatusDto { TaskName = "On Hold", Color = "#E80231" },
				  new TaskStatusDto { TaskName = "Completed", Color = "#2ECD6F" },

				};
				TaskStatusList.AddRange(StatusList);
				int i = 1;
				foreach (var itm in TaskStatusList)
				{
					MRM.TaskStatus Status = new MRM.TaskStatus();
					Status.ProjectId = id;
					Status.SerialNo = i;
					Status.TaskName = itm.TaskName;
					Status.Color = itm.Color;

					if (AbpSession.TenantId != null)
					{
						Status.TenantId = (int?)AbpSession.TenantId;
					}
					await _taskStatusRepository.InsertAsync(Status);
					await CurrentUnitOfWork.SaveChangesAsync();

					i++;
				}
				TaskStatusList = ObjectMapper.Map<List<TaskStatusDto>>(_taskStatusRepository.GetAll().Where(c => c.ProjectId == id).OrderBy(c => c.SerialNo));

			}

			return  TaskStatusList
								.Select(user => new DocumentManagementUserLookupTableDto
								{
									Id = user.Id,
									DisplayName =user.TaskName+"_"+user.Color 
								}).ToList();
		}
		public async Task<List<DocumentManagementUserLookupTableDto>> GetPriorities()
		{
			return await _taskPriorityRepository.GetAll()
					.Select(user => new DocumentManagementUserLookupTableDto
					{
						Id = user.Id,
						DisplayName = user.PriorityName + "_" + user.Color
					}).ToListAsync();
		}



	

		public async Task<ListResultDto<ProjectDto>> GetProjects(EntityDto input)
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@Id", input.Id),
			   new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)

			};
			var projects = ObjectMapper.Map<List<ProjectDto>>(await _storeProcedureRepository.GetStoreProcedureService("GetProjects", parameters));
            Dictionary<int?, int> TaskCounts = new Dictionary<int?, int>();
            if (projects.Count() != 0)
            {
                TaskCounts = await _projectRepository.GetAll().Where(c=>c.Type==4)
                    .GroupBy(x => x.ParentId)
                    .Select(groupedUsers => new
                    {
                        parentId = groupedUsers.Key,
                        count = groupedUsers.Count()
                    }).ToDictionaryAsync(x => x.parentId, y => y.count);
             
            }
            return new ListResultDto<ProjectDto>(
				projects.Select(ou =>
				{
					var projectDto = ObjectMapper.Map<ProjectDto>(ou);
                    projectDto.TaskCount = TaskCounts.ContainsKey(ou.Id) ? TaskCounts[ou.Id] : 0;
                    return projectDto;
				}).ToList());
		}

		public async Task<List<GetProjectForViewDto>> GetProjectChilds(int Id,int action,int? direction)
		{

			if (action == 1)
			{
				var parameters = new SqlParameter[] {
				new  SqlParameter("@Id", Id),
			   new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)

			};

				var projects = ObjectMapper.Map<List<ProjectDto>>(await _storeProcedureRepository.GetStoreProcedureService("GetProjectChilds", parameters));
				var data = from o in projects

						   join o7 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o7.Id into j7
						   from s7 in j7.DefaultIfEmpty()

                           join o8 in _lookup_userRepository.GetAll() on o.AssignedTo equals o8.Id into j8
                           from s8 in j8.DefaultIfEmpty()

                           join o4 in _taskStatusRepository.GetAll() on o.Status equals o4.Id into j4
						   from s4 in j4.DefaultIfEmpty()

						   join o5 in _taskPriorityRepository.GetAll() on o.Priority equals o5.Id into j5
						   from s5 in j5.DefaultIfEmpty()

						   let Assignees = (from o7 in _projectAssigneeRepository.GetAll()
											join o51 in _lookup_userRepository.GetAll() on o7.UserId equals o51.Id
											where o.Id == o7.ProjectId
											select o51).ToList()

						   select new GetProjectForViewDto()
						   {
							   Project = new ProjectDto
							   {
								   Name = o.Name,
								   Description = o.Description,
								   AccessType = o.AccessType,
								   Icon = o.Icon,
								   Color = o.Color,
								   Startdate = o.Startdate,
								   Enddate = o.Enddate,
								   Id = o.Id,
								   CreatorUserId = o.CreatorUserId,
								   Type = o.Type,
								   Status = o.Status,
								   Priority = o.Priority,
								   Progress = o.Progress,
								   ParentId = o.ParentId,
								   CreationTime = o.CreationTime,
								   Duration = o.Duration,
								   AssignedTo=o.AssignedTo,
								   Predecessor=o.Predecessor,
								   Hierarchy=o.Hierarchy
							   },
							   FullName = s7 == null || s7.FullName == null ? "" : s7.FullName.ToString(),
                               AssingedToFullName = s8 == null || s8.FullName == null ? "" : s8.FullName.ToString(),
                               Assignees = ObjectMapper.Map<List<UserListDto>>(Assignees),
							   StatusName = s4 == null || s4.TaskName == null ? "" : s4.TaskName.ToString(),
							   PriorityName = s5 == null || s5.PriorityName == null ? "" : s5.PriorityName.ToString(),
							   StatusColor = s4 == null || s4.Color == null ? "" : s4.Color.ToString(),
							   PriorityColor = s5 == null || s5.Color == null ? "" : s5.Color.ToString(),

							   ProjectFiles = ObjectMapper.Map<List<ProjectFileDto>>(from p in _projectFileRepository.GetAll()
																					 where p.ProjectId == Id &&
																					 p.ActiveFile==true
																					 select new ProjectFileDto
																					 { Id =p.Id,
																					   Bytes=p.Bytes,
																					   ContentType=p.ContentType,
																					   CreationTime=p.CreationTime,
																					   CreatorUserId=p.CreatorUserId,
																					   DocumentNo=p.DocumentNo,
																					   FileExtension=p.FileExtension,
																					   FileName=p.FileName,
																					   FileSize=p.FileSize,
																					   LastModificationTime=p.LastModificationTime,
																					   ResolutionStatus=p.ResolutionStatus,
																					   DocumentName=p.DocumentName,
																					  ProjectFiles = ObjectMapper.Map<List<ProjectFileDto>>(_projectFileRepository.GetAll().Where(c => c.DocumentName == p.DocumentName && c.ProjectId == Id).ToList())
																					 }).ToList()
							   	//	 from p in _projectFileRepository.GetAll() select new { p.FileName, p.FileSize, ChildQuantity = _projectFileRepository.GetAll().Where(c => c.ParentId == p.Id).Count() };


			};
				return data.ToList();

			}

            else if(action==2)

            {
                
                  
				List<ProjectDto> projects;

                 if (direction==1)
				{
					var Pf = await _projectRepository.FirstOrDefaultAsync((int)Id);
                    var parameters = new SqlParameter[] {
                new  SqlParameter("@Id", Pf.ParentId),
               new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)

            };
                    projects = ObjectMapper.Map<List<ProjectDto>>(await _storeProcedureRepository.GetStoreProcedureService("GetHeirarchy", parameters));
                    var data = from o in projects

                               join o7 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o7.Id into j7
                               from s7 in j7.DefaultIfEmpty()

                               join o8 in _lookup_userRepository.GetAll() on o.AssignedTo equals o8.Id into j8
                               from s8 in j8.DefaultIfEmpty()

                               join o4 in _taskStatusRepository.GetAll() on o.Status equals o4.Id into j4
                               from s4 in j4.DefaultIfEmpty()

                               join o5 in _taskPriorityRepository.GetAll() on o.Priority equals o5.Id into j5
                               from s5 in j5.DefaultIfEmpty()

                               let Assignees = (from o7 in _projectAssigneeRepository.GetAll()
                                                join o51 in _lookup_userRepository.GetAll() on o7.UserId equals o51.Id
                                                where o.Id == o7.ProjectId
                                                select o51).ToList()
                               where o.ParentId == Pf.ParentId
                               orderby o.Type descending
                               select new GetProjectForViewDto()
                               {
                                   Project = new ProjectDto
                                   {
                                       Name = o.Name,
                                       Description = o.Description,
                                       AccessType = o.AccessType,
                                       Icon = o.Icon,
                                       Color = o.Color,
                                       Startdate = o.Startdate,
                                       Enddate = o.Enddate,
                                       Id = o.Id,
                                       CreatorUserId = o.CreatorUserId,
                                       Type = o.Type,
                                       Status = o.Status,
                                       Priority = o.Priority,
                                       Progress = o.Progress,
                                       ParentId = o.ParentId,
                                       CreationTime = o.CreationTime,
                                       Duration = o.Duration,
                                       AssignedTo = o.AssignedTo,
                                       Predecessor = o.Predecessor,
                                       Hierarchy = o.Hierarchy

                                   },
                                   FullName = s7 == null || s7.FullName == null ? "" : s7.FullName.ToString(),
                                   AssingedToFullName = s8 == null || s8.FullName == null ? "" : s8.FullName.ToString(),
                                   Assignees = ObjectMapper.Map<List<UserListDto>>(Assignees),
                                   StatusName = s4 == null || s4.TaskName == null ? "" : s4.TaskName.ToString(),
                                   PriorityName = s5 == null || s5.PriorityName == null ? "" : s5.PriorityName.ToString(),
                                   StatusColor = s4 == null || s4.Color == null ? "" : s4.Color.ToString(),
                                   PriorityColor = s5 == null || s5.Color == null ? "" : s5.Color.ToString(),
                                   ProjectFiles = ObjectMapper.Map<List<ProjectFileDto>>(_projectFileRepository.GetAll().Where(c => c.ProjectId == Id && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project).ToList())

                               };
                    return data.ToList();
                }
                else
				{
                    var parameters = new SqlParameter[] {
                new  SqlParameter("@Id", Id),
               new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)

            };
                    projects = ObjectMapper.Map<List<ProjectDto>>(await _storeProcedureRepository.GetStoreProcedureService("GetHeirarchy", parameters));
                    var data = from o in projects

                               join o7 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o7.Id into j7
                               from s7 in j7.DefaultIfEmpty()

                               join o8 in _lookup_userRepository.GetAll() on o.AssignedTo equals o8.Id into j8
                               from s8 in j8.DefaultIfEmpty()

                               join o4 in _taskStatusRepository.GetAll() on o.Status equals o4.Id into j4
                               from s4 in j4.DefaultIfEmpty()

                               join o5 in _taskPriorityRepository.GetAll() on o.Priority equals o5.Id into j5
                               from s5 in j5.DefaultIfEmpty()

                               let Assignees = (from o7 in _projectAssigneeRepository.GetAll()
                                                join o51 in _lookup_userRepository.GetAll() on o7.UserId equals o51.Id
                                                where o.Id == o7.ProjectId
                                                select o51).ToList()
                               where o.ParentId == Id
                               orderby o.Type descending
                               select new GetProjectForViewDto()
                               {
                                   Project = new ProjectDto
                                   {
                                       Name = o.Name,
                                       Description = o.Description,
                                       AccessType = o.AccessType,
                                       Icon = o.Icon,
                                       Color = o.Color,
                                       Startdate = o.Startdate,
                                       Enddate = o.Enddate,
                                       Id = o.Id,
                                       CreatorUserId = o.CreatorUserId,
                                       Type = o.Type,
                                       Status = o.Status,
                                       Priority = o.Priority,
                                       Progress = o.Progress,
                                       ParentId = o.ParentId,
                                       CreationTime = o.CreationTime,
                                       Duration = o.Duration,
                                       AssignedTo = o.AssignedTo,
                                       Predecessor = o.Predecessor,
                                       Hierarchy = o.Hierarchy

                                   },
                                   FullName = s7 == null || s7.FullName == null ? "" : s7.FullName.ToString(),
                                   AssingedToFullName = s8 == null || s8.FullName == null ? "" : s8.FullName.ToString(),
                                   Assignees = ObjectMapper.Map<List<UserListDto>>(Assignees),
                                   StatusName = s4 == null || s4.TaskName == null ? "" : s4.TaskName.ToString(),
                                   PriorityName = s5 == null || s5.PriorityName == null ? "" : s5.PriorityName.ToString(),
                                   StatusColor = s4 == null || s4.Color == null ? "" : s4.Color.ToString(),
                                   PriorityColor = s5 == null || s5.Color == null ? "" : s5.Color.ToString(),
                                   ProjectFiles = ObjectMapper.Map<List<ProjectFileDto>>(_projectFileRepository.GetAll().Where(c => c.ProjectId == Id && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project).ToList())

                               };
                    return data.ToList();
                }
               

			}
            else
            {
				var parameters1 = new SqlParameter[] {
				new  SqlParameter("@Id", Id),
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};
				var space = ObjectMapper.Map<List<ProjectDto>>(await _storeProcedureRepository.GetStoreProcedureService("GetSapceId", parameters1));

				var data = from o in _projectRepository.GetAll()
						   join o7 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o7.Id into j7
						   from s7 in j7.DefaultIfEmpty()
						   join o4 in _taskStatusRepository.GetAll() on o.Status equals o4.Id into j4
						   from s4 in j4.DefaultIfEmpty()

						   join o5 in _taskPriorityRepository.GetAll() on o.Priority equals o5.Id into j5
						   from s5 in j5.DefaultIfEmpty()

						   let Assignees = (from o7 in _projectAssigneeRepository.GetAll()
											join o51 in _lookup_userRepository.GetAll() on o7.UserId equals o51.Id
											where o.Id == o7.ProjectId
											select o51).ToList()
						   where o.ParentId == space.FirstOrDefault().Id
						   select new GetProjectForViewDto()
						   {
							   Project = new ProjectDto
							   {
								   Name = o.Name,
								   Description = o.Description,
								   AccessType = o.AccessType,
								   Icon = o.Icon,
								   Color = o.Color,
								   Startdate = o.Startdate,
								   Enddate = o.Enddate,
								   Id = o.Id,
								   CreatorUserId = o.CreatorUserId,
								   Type = o.Type,
								   Status = o.Status,
								   Priority = o.Priority,
								   Progress = o.Progress,
								   ParentId = o.ParentId,
                                   CreationTime = o.CreationTime,
                                   Duration = o.Duration,
                                   AssignedTo = o.AssignedTo,
                                   Predecessor = o.Predecessor,

                               },

							   Assignees = ObjectMapper.Map<List<UserListDto>>(Assignees),
							   StatusName = s4 == null || s4.TaskName == null ? "" : s4.TaskName.ToString(),
							   PriorityName = s5 == null || s5.PriorityName == null ? "" : s5.PriorityName.ToString(),
							   StatusColor = s4 == null || s4.Color == null ? "" : s4.Color.ToString(),
							   PriorityColor = s5 == null || s5.Color == null ? "" : s5.Color.ToString(),
							   ProjectFiles = ObjectMapper.Map<List<ProjectFileDto>>(_projectFileRepository.GetAll().Where(c => c.ProjectId == Id && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project).ToList())

						   };
				return data.ToList();
			}

		}

        public async Task<GetProjectForEditOutput> GetSpaceId(int? Id)
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@Id", Id),
               new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)

            };

            var project = ObjectMapper.Map<List<Project>>(await _storeProcedureRepository.GetStoreProcedureService("GetSapceId", parameters));
            WeekdayDto[] WeekDay = null;
            var output = new GetProjectForEditOutput { Project = ObjectMapper.Map<CreateOrEditProjectDto>(project.FirstOrDefault()), WorkingDays = WeekDay };

            return output;


        }

        public async Task<GetProjectForViewDto> GetProjectParent(int Id)
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@Id", Id),
			   new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)

			};

				var projects = ObjectMapper.Map<List<ProjectDto>>(await _storeProcedureRepository.GetStoreProcedureService("GetProjectParents", parameters));
				var data = from o in projects
						   join o7 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o7.Id into j7
						   from s7 in j7.DefaultIfEmpty()

						   let Assignees = (from o7 in _projectAssigneeRepository.GetAll()
											join o51 in _lookup_userRepository.GetAll() on o7.UserId equals o51.Id
											where o.Id == o7.ProjectId
											select o51).ToList()
						   select new GetProjectForViewDto()
						   {
							   Project = new ProjectDto
							   {
								   Name = o.Name,
								   Description = o.Description,
								   AccessType = o.AccessType,
								   Icon = o.Icon,
								   Color = o.Color,
								   Startdate = o.Startdate,
								   Enddate = o.Enddate,
								   Id = o.Id,
								   CreatorUserId = o.CreatorUserId,
								   Type = o.Type,
								   Status = o.Status,
								   Priority = o.Priority,
								   Progress = o.Progress,
								   ParentId = o.ParentId,
								   CreationTime = o.CreationTime,
								   Duration = o.Duration
							   },
							   FullName = s7 == null || s7.FullName == null ? "" : s7.FullName.ToString(),
							   Assignees = ObjectMapper.Map<List<UserListDto>>(Assignees),
							   ProjectFiles = ObjectMapper.Map<List<ProjectFileDto>>(_projectFileRepository.GetAll().Where(c => c.RecordId == Id && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project).ToList())


						   };
				return data.FirstOrDefault();

			
		}


        public async Task<string> UploadDocument(IFormFile files, string documentFolder)
        {
            var URL = "";

            //https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
            // Connect to Azure
            var container = await _blobMethods.SetUpContainer();

            if (files.Length > 0)
            {
                //process file
                using (var ms = new MemoryStream())
                {
                    var FileName = files.FileName;
                    //take out the timestamp
                    //  var Timestamp = FindTextBetween(FileName, "[", "]");
                    //   FileName = FileName.Replace("[" + Timestamp + "]", "");

                    var FileNameWithoutExtension = Path.GetFileNameWithoutExtension(FileName);
                    var Extension = Path.GetExtension(FileName);
                    //put the timestamp back in
                    //   FileName = documentFolder + "/" + FileNameWithoutExtension + "[" + GetTimestamp() + "]" + Extension;

                    FileName = documentFolder + "/" + FileNameWithoutExtension + Extension;

                    var DisplayString = L("DocumentUploadedBy", UserManager.GetUserById((long)AbpSession.UserId).FullName, Clock.Now.ToLocalTime().ToString("ddd d MMM yyyy H:mm"));
                    var MediaType = files.ContentType;

                    files.CopyTo(ms);
                    var fileBytes = ms.ToArray();

                    // post to BlobStorage
                    var metaData = new Dictionary<string, string>();
                    metaData.Add("MediaType", MediaType);
                    metaData.Add("TenantId", AbpSession.TenantId.ToString());
                    metaData.Add("UserId", AbpSession.UserId.ToString());
                    metaData.Add("DisplayString", DisplayString);
                    metaData.Add("DocumentFolder", documentFolder);

                    var blob = await _blobMethods.UploadFromByteArray(fileBytes, FileName, MediaType, metaData, "no-cache");

                    // Get a reference to a blob  
                    CloudBlockBlob blockBlob = container.GetBlockBlobReference(files.FileName);
                    URL = blob.Uri.ToString();
                }
            }
            return URL;
        }

        public async Task<object> GetProjectTreeForView(int? id)
		{
			var parameters = new SqlParameter[] {
			 new  SqlParameter("@Id", id),
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};

			var data = await _storeProcedureRepository.GetStoreProcedureService("GetProjectChildsInc", parameters);

			return data;

		}
		public async Task<ProjectDto> MoveProject(MoveProjectInput input)
		{
			await MoveAsync(input.Id, input.NewParentId);

			return await CreateProjectDto(
				await _projectRepository.GetAsync(input.Id)
				);
		}

		protected async Task<ProjectDto> CreateProjectDto(Project project)
		{
			var dto = ObjectMapper.Map<ProjectDto>(project);
			return dto;
		}
		[UnitOfWork]
		public virtual async Task MoveAsync(int id, int? parentId)
		{
			Project project = await _projectRepository.GetAsync(id);
			if (project.ParentId == parentId)
			{
				return;
			}

			List<Project> children = await FindChildrenAsync(id, recursive: true);
			string oldCode = project.Code;
			Project project2 = project;
			project2.Code = await GetNextChildCodeAsync(parentId);
			project2.ParentId = parentId;
			//await ValidateProjectAsync(project);
			foreach (Project item in children)
			{
				item.Code = Project.AppendCode(project.Code, Project.GetRelativeCode(item.Code, oldCode));
			}
		}

        public async Task<List<Project>> FindChildrenAsync(int? parentId, bool recursive = false)
        {
            if (!recursive)
            {
                return await _projectRepository.GetAllListAsync((Project ou) => ou.ParentId == parentId);
            }

            if (!parentId.HasValue)
            {
                return await _projectRepository.GetAllListAsync();
            }

            string code = await GetCodeAsync(parentId.Value);
            return await _projectRepository.GetAllListAsync((Project ou) => ou.Code.StartsWith(code) && ou.Id != parentId.Value);
        }

		public async Task AddProjectAssignees(CreateOrEditProjectDto input)
		{
			await _projectAssigneeRepository.HardDeleteAsync(c => c.ProjectId == input.Id);
			foreach (var itm in input.UserIds)
			{

				ProjectAssignee Reviewer = new ProjectAssignee();
				Reviewer.ProjectId = input.Id;
				Reviewer.UserId = itm;
				if (AbpSession.TenantId != null)
				{
					Reviewer.TenantId = (int?)AbpSession.TenantId;
				}
				await _projectAssigneeRepository.InsertAsync(Reviewer);
				await CurrentUnitOfWork.SaveChangesAsync();

					var user = await UserManager.GetUserByIdAsync(itm);
					//await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "shared with you", NotificationSeverity.Info);
                    await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), new LocalizableString("sharedwithyou", GRCConsts.LocalizationSourceName), null, Abp.Notifications.NotificationSeverity.Info);

            }

        }


        public async Task ModalUpdateStartEndDate(CreateOrEditProjectDto input)
        {
            var project = await _projectRepository.FirstOrDefaultAsync((int)input.Id);
            if (input.StartdateS != null && input.EnddateS != null)
            {
                input.Startdate = DateTime.ParseExact(input.StartdateS, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                input.Enddate = DateTime.ParseExact(input.EnddateS, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            }
            //if (input.Startdate != null && input.Enddate != null)
            //{
            //	project.Duration = input.Enddate.Value.Subtract(input.Startdate.Value).Days;
            //}

            ObjectMapper.Map(input, project);

        }

        public async Task ModalUpdateProgress(CreateOrEditProjectDto input)
        {
            var project = await _projectRepository.FirstOrDefaultAsync((int)input.Id);
            if (input.StartdateS != null && input.EnddateS != null)
            {
                input.Startdate = DateTime.ParseExact(input.StartdateS, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                input.Enddate = DateTime.ParseExact(input.EnddateS, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            }
            //if (input.Startdate != null && input.Enddate != null)
            //{
            //	project.Duration = input.Enddate.Value.Subtract(input.Startdate.Value).Days;
            //}

            ObjectMapper.Map(input, project);

        }


        public async Task<IEnumerable<SelectListItem>> UserListWithDepartment(int? Id,int ?type)
        {
            if ((Id.HasValue && type != 4 && type !=1) || (type == 5 || type == 3 ||type == 2))
            {
                var parameters1 = new SqlParameter[] {
                new  SqlParameter("@Id", Id),
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
                var projects = ObjectMapper.Map<List<ProjectDto>>(await _storeProcedureRepository.GetStoreProcedureService("GetSapceId", parameters1));

                var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0),
                new  SqlParameter("@ProjectId", projects.FirstOrDefault().Id)

            };

                var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartmentForProject", parameters);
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
            else
            {
                var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};
                var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartmentOld", parameters);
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

        }
        public async Task<GetProjectForViewDto> GetProjectForView(int id)
        {
            var project = await _projectRepository.GetAsync(id);

            var output = new GetProjectForViewDto { Project = ObjectMapper.Map<ProjectDto>(project) };

            return output;
        }

		public async Task<WeekdayDto[]> GetWeekDays(int? id)
		{
			var project = await _projectRepository.FirstOrDefaultAsync(e => e.Id == id);
			WeekdayDto[] WeekDay = null;
			
				var parameters1 = new SqlParameter[] {
				new  SqlParameter("@Id", id),
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};
				var Project = ObjectMapper.Map<List<ProjectDto>>(await _storeProcedureRepository.GetStoreProcedureService("GetProjectParents", parameters1));
			if(Project.Count!=0)
				WeekDay = ObjectMapper.Map<WeekdayDto[]>(await _weekdayRepository.GetAll().Where(e => e.ProjectId == Project.FirstOrDefault().Id).ToArrayAsync());
			
			return WeekDay;
		}

		[AbpAuthorize(AppPermissions.Pages_Projects_Edit)]
        public async Task<GetProjectForEditOutput> GetProjectForEdit(EntityDto input)
        {
            var project = await _projectRepository.FirstOrDefaultAsync(e=>e.Id==input.Id);
			WeekdayDto[] WeekDay = null;
			if (project.Type == (int)GRC.Status.ModuleStatusNames.ProjectType.Task)
			{
				var parameters1 = new SqlParameter[] {
				new  SqlParameter("@Id", input.Id),
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};
				var Project = ObjectMapper.Map<List<ProjectDto>>(await _storeProcedureRepository.GetStoreProcedureService("GetProjectParents", parameters1));

				 WeekDay = ObjectMapper.Map<WeekdayDto[]>(await _weekdayRepository.GetAll().Where(e => e.ProjectId == Project.FirstOrDefault().Id).ToArrayAsync());
			}
            else if(project.Type == (int)GRC.Status.ModuleStatusNames.ProjectType.Project)
            {
				WeekDay = ObjectMapper.Map<WeekdayDto[]>(await _weekdayRepository.GetAll().Where(e => e.ProjectId == input.Id).ToArrayAsync());

			}
			var output = new GetProjectForEditOutput { Project = ObjectMapper.Map<CreateOrEditProjectDto>(project),WorkingDays= WeekDay };

            return output;
        }
		public async Task<string[]> WorkingDays(int id)
		{
			var WeekDay = await _weekdayRepository.GetAll().Where(e => e.ProjectId == id).Select(c => c.DayName).ToArrayAsync();
			return WeekDay;
		}

		public async Task<ProjectDto> CreateOrEdit(CreateOrEditProjectDto input)
        {
            if (input.Id == null)
            {
               return  await CreateProject(input);
            }
            else
            {
				return await UpdateProject(input);
            }
        }

  //      [AbpAuthorize(AppPermissions.Pages_Projects_Create)]
		// protected virtual async Task Create(CreateOrEditProjectDto input)
  //       {
  //          var project = ObjectMapper.Map<Project>(input);

			
		//	if (AbpSession.TenantId != null)
		//	{
		//		project.TenantId = (int?) AbpSession.TenantId;
		//	}

		//	project.Code = await GetNextChildCodeAsync(project.ParentId);

		//	var Id = await _projectRepository.InsertAndGetIdAsync(project);
		//	if (input.AssigneesId != null)
		//	{
		//		foreach (var itm in input.AssigneesId)
		//		{
		//			ProjectAssignee Reviewer = new ProjectAssignee();
		//			Reviewer.ProjectId = Id;
		//			Reviewer.UserId = itm;
		//			if (AbpSession.TenantId != null)
		//			{
		//				Reviewer.TenantId = (int?)AbpSession.TenantId;
		//			}
		//			await _projectAssigneeRepository.InsertAsync(Reviewer);
		//		}
		//	}


		//}

		//[AbpAuthorize(AppPermissions.Pages_Projects_Edit)]
		// protected virtual async Task Update(CreateOrEditProjectDto input)
  //       {
  //          var project = await _projectRepository.FirstOrDefaultAsync((int)input.Id);
  //           ObjectMapper.Map(input, project);
		//	if (input.AssigneesId != null)
		//	{
		//		foreach (var itm in input.AssigneesId)
		//		{
		//			ProjectAssignee Reviewer = new ProjectAssignee();
		//			Reviewer.ProjectId = input.Id;
		//			Reviewer.UserId = itm;
		//			if (AbpSession.TenantId != null)
		//			{
		//				Reviewer.TenantId = (int?)AbpSession.TenantId;
		//			}
		//			await _projectAssigneeRepository.InsertAsync(Reviewer);
		//		}
		//	}
		//}

		 [AbpAuthorize(AppPermissions.Pages_Projects_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _projectRepository.DeleteAsync(c=>c.ParentId==input.Id);
			await _projectRepository.DeleteAsync(input.Id);

		}

		[AbpAuthorize(AppPermissions.Pages_Projects_Create)]
        public async Task<ProjectDto> CreateProject(CreateOrEditProjectDto input)
        {
			if (input.StartdateS == null && input.EnddateS == null && input.Type!= (int)GRC.Status.ModuleStatusNames.ProjectType.Folder)
			{
				input.Startdate = DateTime.Now;
				input.Enddate = DateTime.Now;
				input.Duration = 1; //input.Enddate.Value.Subtract(input.Startdate.Value).Days;


			}
            else if(input.Type!=(int)GRC.Status.ModuleStatusNames.ProjectType.Folder)
            {
				input.Startdate = DateTime.ParseExact(input.StartdateS, "dd/MM/yyyy", CultureInfo.InvariantCulture);
				input.Enddate = DateTime.ParseExact(input.EnddateS, "dd/MM/yyyy", CultureInfo.InvariantCulture);
			}

			var project = ObjectMapper.Map<Project>(input);
			
			if (AbpSession.TenantId != null)
            {
                project.TenantId = (int?)AbpSession.TenantId;
            }
			if(input.Type==4 || input.Type==5 || input.Type==2)
            {
				var data=await GetStatus(input.ParentId);
				var stastus = data.FirstOrDefault().Id;
				project.Status = stastus;
			}
            project.Code = await GetNextChildCodeAsync(project.ParentId);
            //if (input.Startdate != null && input.Enddate != null)
            //{
            //    project.Duration = input.Enddate.Value.Subtract(input.Startdate.Value).Days;
            //}
            var Id = await _projectRepository.InsertAndGetIdAsync(project);

			if (project.AccessType == 1 && project.Type == 1)
			{
				if (input.AssigneesId != null)
				{
					foreach (var itm in input.AssigneesId)
					{
						ProjectAssignee Reviewer = new ProjectAssignee();
						Reviewer.ProjectId = Id;
						Reviewer.UserId = itm;
						if (AbpSession.TenantId != null)
						{
							Reviewer.TenantId = (int?)AbpSession.TenantId;
						}
						await _projectAssigneeRepository.InsertAsync(Reviewer);
					}
				}
			}
            else
            {
				if (input.AssigneesId != null)
				{
					foreach (var itm in input.AssigneesId)
					{
						ProjectAssignee Reviewer = new ProjectAssignee();
						Reviewer.ProjectId = Id;
						Reviewer.UserId = itm;
						if (AbpSession.TenantId != null)
						{
							Reviewer.TenantId = (int?)AbpSession.TenantId;
						}
						await _projectAssigneeRepository.InsertAsync(Reviewer);
					}
				}

			}
			if (input.WorkingDays != null && input.Type==2)
			{
				foreach (var itm in input.WorkingDays)
				{
					Weekday day = new Weekday();
					day.ProjectId = Id;
					day.DayName = itm;
					day.DayCode = (itm == "Monday" ? 1 : itm == "Tuesday" ? 2 : itm == "Wednesday" ? 3 : itm == "Thursday" ? 4 : itm == "Friday" ? 5 : itm == "Saturday" ? 6 : 0);
					if (AbpSession.TenantId != null)
					{
						day.TenantId = (int?)AbpSession.TenantId;
					}
					await _weekdayRepository.InsertAsync(day);
				}
			}
			await CurrentUnitOfWork.SaveChangesAsync();
		//	var TaskCount = _projectRepository.GetAll().Where(c => c.ParentId == project.ParentId && c.Type == 4).Count();
            return ObjectMapper.Map<ProjectDto>(project);
        }

        [AbpAuthorize(AppPermissions.Pages_Projects_Edit)]
        public async Task<ProjectDto> UpdateProject(CreateOrEditProjectDto input)
        {
            var project = await _projectRepository.FirstOrDefaultAsync((int)input.Id);
			if (input.StartdateS != null && input.EnddateS != null)
			{
				input.Startdate = DateTime.ParseExact(input.StartdateS, "dd/MM/yyyy", CultureInfo.InvariantCulture);
				input.Enddate = DateTime.ParseExact(input.EnddateS, "dd/MM/yyyy", CultureInfo.InvariantCulture);
			}
            //if (input.Startdate != null && input.Enddate != null)
            //{
            //	project.Duration = input.Enddate.Value.Subtract(input.Startdate.Value).Days;
            //}

            ObjectMapper.Map(input, project);
			await _projectAssigneeRepository.HardDeleteAsync(x => x.ProjectId == input.Id);

			if (input.AssigneesId != null)
            {
                foreach (var itm in input.AssigneesId)
                {
                    ProjectAssignee Reviewer = new ProjectAssignee();
                    Reviewer.ProjectId = input.Id;
                    Reviewer.UserId = itm;
                    if (AbpSession.TenantId != null)
                    {
                        Reviewer.TenantId = (int?)AbpSession.TenantId;
                    }
                    await _projectAssigneeRepository.InsertAsync(Reviewer);
                }
            }

            return await CreateProjectDto(project);
        }

		public async Task<ProjectDto> Update(CreateOrEditProjectDto input)
		{
			var project = await _projectRepository.FirstOrDefaultAsync((int)input.Id);
			project.Status = input.Status;

			await _projectRepository.UpdateAsync(project);
		//	await _projectAssigneeRepository.HardDeleteAsync(x => x.ProjectId == input.Id);

			//if (input.AssigneesId != null)
			//{
			//	foreach (var itm in input.AssigneesId)
			//	{
			//		ProjectAssignee Reviewer = new ProjectAssignee();
			//		Reviewer.ProjectId = input.Id;
			//		Reviewer.UserId = itm;
			//		if (AbpSession.TenantId != null)
			//		{
			//			Reviewer.TenantId = (int?)AbpSession.TenantId;
			//		}
			//		await _projectAssigneeRepository.InsertAsync(Reviewer);
			//	}
			//}

			return await CreateProjectDto(project);
		}

		public async Task DeleteProject(EntityDto<int> input)
		{
			await _projectAssigneeRepository.HardDeleteAsync(x => x.ProjectId == input.Id);
			await _projectRepository.DeleteAsync(input.Id);
		}

		public async Task<dynamic> WMUserByStatusChart(int id)
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@Id", id),
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};

			var data = await _storeProcedureRepository.GetStoreProcedureService("DMCategoryByDepartmentChart", parameters);

			return data;

		}

		public async Task<dynamic> WMByStatusChart(int id)
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@Id", id),
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};

			var data = await _storeProcedureRepository.GetStoreProcedureService("WMBByStatus", parameters);

			return data;

		}

		public async Task<dynamic> WMCountChart(int id)
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@Id", id),
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};

			var data = await _storeProcedureRepository.GetStoreProcedureService("WMBByStatus", parameters);

			return data;

		}


		public async Task UpdateGantt(CreateOrEditProjectGanttDto input)
        {
			if(input.Id!=null)
            {
				var project = await _projectRepository.FirstOrDefaultAsync((int)input.Id);
            
				ObjectMapper.Map(input, project);
			}
            else
            {
				var project = ObjectMapper.Map<Project>(input);
				await _projectRepository.InsertAsync(project);
			}
		
        }

		public async Task<List<ProjectDto>> GetBreadcrumb(int id)
        {
			var project = ObjectMapper.Map<ProjectDto>(await _projectRepository.FirstOrDefaultAsync(id));
			var cbh = new List<ProjectDto>();
			while (project.ParentId != null)
			{
				cbh.Insert(0, project);
				project = ObjectMapper.Map<ProjectDto>(await _projectRepository.FirstOrDefaultAsync((int)project.ParentId));
			}
			return cbh;
		}

        public async Task RemoveUserFromProject(UserToProjectInput input)
        {
            await RemoveFromProjectAsync(input.UserId, input.ProjectId);
        }

        protected virtual async Task RemoveFromProjectAsync(long userId, int ouId)
        {
            await RemoveFromProjectAsync(await GetUserByIdAsync(userId), await _projectRepository.GetAsync(ouId));
        }
		protected virtual async Task RemoveFromProjectAsync(User user, Project ou)
		{
			await _projectAssigneeRepository.DeleteAsync((ProjectAssignee uou) => uou.UserId == user.Id && uou.ProjectId == ou.Id);
		}
		protected  virtual async Task<User> GetUserByIdAsync(long userId)
        {
            User val = await UserManager.FindByIdAsync(userId.ToString());
            if (val == null)
            {
                throw new AbpException("There is no user with id: " + userId);
            }

            return val;
        }



        public async Task AddUsersToProject(UsersToProjectInput input)
        {
            foreach (var userId in input.UserIds)
            {
                await AddToProjectAsync(userId, input.ProjectId);
            }
        }
		protected virtual async Task AddToProjectAsync(long userId, int ouId)
        {
            await AddToProjectAsync(await GetUserByIdAsync(userId), await _projectRepository.GetAsync(ouId));
        }

		protected virtual async Task AddToProjectAsync(User user, Project ou)
        {
            List<Project> list = await GetProjectsAsync(user);
            if (!list.Any((Project cou) => cou.Id == ou.Id))
            {
                ProjectAssignee Reviewer = new ProjectAssignee();
                Reviewer.ProjectId = ou.Id;
                Reviewer.UserId = user.Id;
                Reviewer.TenantId = user.TenantId;

                await _projectAssigneeRepository.InsertAsync(Reviewer);
            }
        }

        [UnitOfWork]
        protected virtual Task<List<Project>> GetProjectsAsync(User user)
        {
            IQueryable<Project> source = from uou in _projectAssigneeRepository.GetAll()
                                         join ou in _projectRepository.GetAll() on uou.ProjectId equals ou.Id
                                         where uou.UserId == user.Id
                                         select ou;
            return Task.FromResult(source.ToList());
        }
        public async Task<List<UserListDto>> GetProjectUsers(int id)
		{
			return ObjectMapper.Map<List<UserListDto>>((from p in _projectRepository.GetAll()
					join pa in _projectAssigneeRepository.GetAll() on p.Id equals pa.ProjectId
					join u in _lookup_userRepository.GetAll() on pa.UserId equals u.Id
					where p.Id == id
					select u).ToList());


		}
		public async Task<List<DocumentManagementUserLookupTableDto>> GetSharedWith(int? Id)
		{
			return (from p in _projectRepository.GetAll()
					join pa in _projectAssigneeRepository.GetAll() on p.Id equals pa.ProjectId
					join u in _lookup_userRepository.GetAll() on pa.UserId equals u.Id
					where p.Id == Id
					select new DocumentManagementUserLookupTableDto
					{
						Id = u.Id,
						DisplayName = u.FullName,
					}).ToList();
		}
		public async Task<UserEditDto[]> GetSelectedUser(int? id)
		{
			return ObjectMapper.Map<UserEditDto[]>((from p in _projectRepository.GetAll()
					join pa in _projectAssigneeRepository.GetAll() on p.Id equals pa.ProjectId
					join u in _lookup_userRepository.GetAll() on pa.UserId equals u.Id
					where p.Id == id
					select u).ToArray());
					 
			
		}
		public async Task<FileDto> GetProjectsToExcel(GetAllProjectsForExcelInput input)
         {
			
			var filteredProjects = _projectRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter) || e.Icon.Contains(input.Filter) || e.Color.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(input.MinAccessTypeFilter != null, e => e.AccessType >= input.MinAccessTypeFilter)
						.WhereIf(input.MaxAccessTypeFilter != null, e => e.AccessType <= input.MaxAccessTypeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IconFilter),  e => e.Icon == input.IconFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ColorFilter),  e => e.Color == input.ColorFilter)
						.WhereIf(input.MinStartdateFilter != null, e => e.Startdate >= input.MinStartdateFilter)
						.WhereIf(input.MaxStartdateFilter != null, e => e.Startdate <= input.MaxStartdateFilter)
						.WhereIf(input.MinEnddateFilter != null, e => e.Enddate >= input.MinEnddateFilter)
						.WhereIf(input.MaxEnddateFilter != null, e => e.Enddate <= input.MaxEnddateFilter);

			var query = (from o in filteredProjects
                         select new GetProjectForViewDto() { 
							Project = new ProjectDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                AccessType = o.AccessType,
                                Icon = o.Icon,
                                Color = o.Color,
                                Startdate = o.Startdate,
                                Enddate = o.Enddate,
                                Id = o.Id
							}
						 });


            var projectListDtos = await query.ToListAsync();

            return _projectsExcelExporter.ExportToFile(projectListDtos);
         }

		public virtual async Task<string> GetNextChildCodeAsync(int? parentId)
		{
			Project project = await GetLastChildOrNullAsync(parentId);
			if (project == null)
			{
				string parentCode = (!parentId.HasValue) ? null : (await GetCodeAsync(parentId.Value));
				return Project.AppendCode(parentCode, Project.CreateCode(1));
			}

			return Project.CalculateNextCode(project.Code);
		}

		public virtual string GetNextChildCode(int? parentId)
		{
			Project lastChildOrNull = GetLastChildOrNull(parentId);
			if (lastChildOrNull == null)
			{
				return Project.AppendCode(parentId.HasValue ? GetCode(parentId.Value) : null, Project.CreateCode(1));
			}

			return Project.CalculateNextCode(lastChildOrNull.Code);
		}

		public virtual async Task<Project> GetLastChildOrNullAsync(int? parentId)
		{
			IOrderedQueryable<Project> queryable = from ou in _projectRepository.GetAll()
												   where ou.ParentId == parentId
												   orderby ou.Code descending
												   select ou;
			return await AsyncQueryableExecuter.FirstOrDefaultAsync(queryable);
		}

		public virtual Project GetLastChildOrNull(int? parentId)
		{
			return (from ou in _projectRepository.GetAll()
					where ou.ParentId == parentId
					orderby ou.Code descending
					select ou).FirstOrDefault();
		}

		public virtual async Task<string> GetCodeAsync(int id)
		{
			return (await _projectRepository.GetAsync(id)).Code;
		}

		public virtual string GetCode(int id)
		{
			return _projectRepository.Get(id).Code;
		}

	}
}