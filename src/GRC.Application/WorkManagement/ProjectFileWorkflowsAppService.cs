using Abp;
using Abp.Application.Services.Dto;
using Abp.BackgroundJobs;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Abp.Localization;
using Abp.Net.Mail;
using Abp.Notifications;
using Abp.RealTime;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Authorization.Users.Importing;
using GRC.Chat;
using GRC.Dto;
using GRC.HSE;
using GRC.MOC;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.Notifications;
using GRC.WorkManagement;
using GRC.WorkManagement.Dtos;
using GRC.WorkManagement.ProjectFileWorkFlowNotification;
using GRC.WorkManagement.Exporting;
using GRC.FileStorage;
using Ical.Net.CalendarComponents;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1.Pkcs;
using PayPalCheckoutSdk.Orders;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Net.Mail;
using System.Threading.Tasks;

namespace GRC.WorkManagement
{
    public class ProjectFileWorkflowsAppService : GRCAppServiceBase, IProjectFileWorkflowsAppService
    {
		 private readonly IRepository<ProjectFileWorkflow> _projectFileWorkflowRepository;
		 private readonly IProjectFileWorkflowsExcelExporter _projectFileWorkflowsExcelExporter;
		 private readonly IRepository<User,long> _lookup_userRepository;
		 private readonly IRepository<ProjectFile,int> _lookup_projectFileRepository;
		private readonly IEmailSender _emailSender;
		private readonly IUserEmailer _userEmailer;
		private readonly IAppNotifier _appNotifier;
		private readonly UserManager _userManager;
        private readonly IChatCommunicator _chatCommunicator;
        private readonly IOnlineClientManager<ChatChannel> _onlineClientManager;
        private readonly IRepository<ManagementOfChange> _managementOfChangeRepository;
        private readonly ITodolistsAppService _todolistsAppService;
        protected readonly IBackgroundJobManager BackgroundJobManager;
        private readonly IBlobMethods _blobMethods;

        public ProjectFileWorkflowsAppService(IBackgroundJobManager backgroundJobManager,ITodolistsAppService todolistsAppService,IRepository<ManagementOfChange> managementOfChangeRepository,IOnlineClientManager<ChatChannel> onlineClientManager,IChatCommunicator chatCommunicator,UserManager userManager, IAppNotifier appNotifier, IUserEmailer userEmailer, IEmailSender emailSender, IRepository<ProjectFileWorkflow> projectFileWorkflowRepository, IProjectFileWorkflowsExcelExporter projectFileWorkflowsExcelExporter , IRepository<User, long> lookup_userRepository, IRepository<ProjectFile, int> lookup_projectFileRepository, IBlobMethods blobMethods)
		  {
            BackgroundJobManager = backgroundJobManager;
            _projectFileWorkflowRepository = projectFileWorkflowRepository;
			_projectFileWorkflowsExcelExporter = projectFileWorkflowsExcelExporter;
			_lookup_userRepository = lookup_userRepository;
		_lookup_projectFileRepository = lookup_projectFileRepository;
			_emailSender = emailSender;
			_userEmailer = userEmailer;
			_appNotifier = appNotifier;
			_userManager = userManager;
			_chatCommunicator = chatCommunicator;
			_onlineClientManager = onlineClientManager;
			_managementOfChangeRepository = managementOfChangeRepository;
			_todolistsAppService = todolistsAppService;
            _blobMethods = blobMethods;
        }

		 public async Task<PagedResultDto<GetProjectFileWorkflowForViewDto>> GetAll(GetAllProjectFileWorkflowsInput input)
         {
			
			var filteredProjectFileWorkflows = _projectFileWorkflowRepository.GetAll()
						.Include( e => e.UserFk)
						.Include( e => e.ProjectFileFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Comment.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.CommentFilter),  e => e.Comment == input.CommentFilter)
						.WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
						.WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProjectFileFileNameFilter), e => e.ProjectFileFk != null && e.ProjectFileFk.FileName == input.ProjectFileFileNameFilter);

			var pagedAndFilteredProjectFileWorkflows = filteredProjectFileWorkflows
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var projectFileWorkflows = from o in pagedAndFilteredProjectFileWorkflows
                         join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_projectFileRepository.GetAll() on o.ProjectFileId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetProjectFileWorkflowForViewDto() {
							ProjectFileWorkflow = new ProjectFileWorkflowDto
							{
                                Comment = o.Comment,
                                Status = o.Status,
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	ProjectFileFileName = s2 == null || s2.FileName == null ? "" : s2.FileName.ToString()
						};

            var totalCount = await filteredProjectFileWorkflows.CountAsync();

            return new PagedResultDto<GetProjectFileWorkflowForViewDto>(
                totalCount,
                await projectFileWorkflows.ToListAsync()
            );
         }
		 
		 public async Task<GetProjectFileWorkflowForViewDto> GetProjectFileWorkflowForView(int id)
         {
            var projectFileWorkflow = await _projectFileWorkflowRepository.GetAsync(id);

            var output = new GetProjectFileWorkflowForViewDto { ProjectFileWorkflow = ObjectMapper.Map<ProjectFileWorkflowDto>(projectFileWorkflow) };

		    if (output.ProjectFileWorkflow.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ProjectFileWorkflow.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

		    if (output.ProjectFileWorkflow.ProjectFileId != null)
            {
                var _lookupProjectFile = await _lookup_projectFileRepository.FirstOrDefaultAsync((int)output.ProjectFileWorkflow.ProjectFileId);
                output.ProjectFileFileName = _lookupProjectFile?.FileName?.ToString();
				output.ProjectFile = ObjectMapper.Map<ProjectFileDto>(_lookupProjectFile);

			}

			return output;
         }

		public object GetMyPendingApproval()
		{

			return _projectFileWorkflowRepository.GetAll().Where(c=>c.UserId==AbpSession.UserId && c.Status==null && c.ActivateFlow==true).ToList();


		}
		 public async Task<GetProjectFileWorkflowForEditOutput> GetProjectFileWorkflowForEdit(EntityDto input)
         {
            var projectFileWorkflow = await _projectFileWorkflowRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetProjectFileWorkflowForEditOutput {ProjectFileWorkflow = ObjectMapper.Map<CreateOrEditProjectFileWorkflowDto>(projectFileWorkflow)};

		    if (output.ProjectFileWorkflow.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ProjectFileWorkflow.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

		    if (output.ProjectFileWorkflow.ProjectFileId != null)
            {
                var _lookupProjectFile = await _lookup_projectFileRepository.FirstOrDefaultAsync((int)output.ProjectFileWorkflow.ProjectFileId);
                output.ProjectFileFileName = _lookupProjectFile?.FileName?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditProjectFileWorkflowDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 protected virtual async Task Create(CreateOrEditProjectFileWorkflowDto input)
         {
            var projectFileWorkflow = ObjectMapper.Map<ProjectFileWorkflow>(input);

			
			if (AbpSession.TenantId != null)
			{
				projectFileWorkflow.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _projectFileWorkflowRepository.InsertAsync(projectFileWorkflow);
         }

		 protected virtual async Task Update(CreateOrEditProjectFileWorkflowDto input)
         {

			
			var projectFile = _lookup_projectFileRepository.GetAll()
				.Include(c => c.ProjectFileWorkflows).ThenInclude(c => c.UserFk).Where(c => c.Id == input.ProjectFileId).FirstOrDefault();
            if ((projectFile.FlowType == 2 && input.Status == 2) || (projectFile.FlowType == 1 && input.Status == 2) || (projectFile.FlowType == 1 && projectFile.ProjectFileWorkflows.All(c => c.Status != null) && projectFile.ProjectFileWorkflows.Any(c => c.Status == 2)))
            {
                projectFile.ResolutionStatus = 3;
                projectFile.ApprovalDate = DateTime.Now;

                await _lookup_projectFileRepository.UpdateAsync(projectFile);
                input.FileName = projectFile.DocumentName;
                await BackgroundJobManager.EnqueueAsync<DocumentNotificationJob, TaskNotificationJobArgs>(new TaskNotificationJobArgs
                {
                    TenantId = (int?)AbpSession.TenantId,
                    WorkFlowApproval = input,
                    NotificationType = 4,
                    UserId = projectFile.CreatorUserId,
                    SenderId = AbpSession.UserId
                });
                if (projectFile.ProjectId == null || projectFile.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.MOC)
                {
                    var moc = await _managementOfChangeRepository.FirstOrDefaultAsync((int)projectFile.RecordId);
                    moc.IsApproved = 3;
                    await _managementOfChangeRepository.UpdateAsync(moc);

                }

                var projectFileWorkflow = await _projectFileWorkflowRepository.FirstOrDefaultAsync((int)input.Id);

                // Upload attachment to Azure Blob Storage if present
                if (input.Bytes != null && input.Bytes.Length > 0)
                {
                    var blobUri = await UploadWorkflowAttachmentToAzure(input);
                    if (!string.IsNullOrEmpty(blobUri))
                    {
                        input.Bytes = null; // Clear bytes to avoid storing in DB
                        projectFileWorkflow.FilePath = blobUri;
                    }
                }

                ObjectMapper.Map(input, projectFileWorkflow);
                await CurrentUnitOfWork.SaveChangesAsync();

                // BUG FIX: After rejection, do NOT activate next user - workflow should stop
                // The following block was removed as it incorrectly activated next user after rejection
            }
			else if (projectFile.FlowType == 2 && input.Status == 1 )
			{
				projectFile.ResolutionStatus = 1;
				await _lookup_projectFileRepository.UpdateAsync(projectFile);
                var projectFileWorkflow = await _projectFileWorkflowRepository.FirstOrDefaultAsync((int)input.Id);

                // Upload attachment to Azure Blob Storage if present
                if (input.Bytes != null && input.Bytes.Length > 0)
                {
                    var blobUri = await UploadWorkflowAttachmentToAzure(input);
                    if (!string.IsNullOrEmpty(blobUri))
                    {
                        input.Bytes = null; // Clear bytes to avoid storing in DB
                        projectFileWorkflow.FilePath = blobUri;
                    }
                }

                ObjectMapper.Map(input, projectFileWorkflow);
                await CurrentUnitOfWork.SaveChangesAsync();
				var userdata = projectFile.ProjectFileWorkflows.Where(c => c.Status == null).FirstOrDefault();
				if (userdata != null)
				{
					userdata.ActivateFlow = true;
					var user = await UserManager.GetUserByIdAsync((long)userdata.UserId);
					var usermain = await UserManager.GetUserByIdAsync((long)userdata.CreatorUserId);
					//var projectFileWorkflow = await _projectFileWorkflowRepository.FirstOrDefaultAsync((int)input.Id);
					//	ObjectMapper.Map(input, projectFileWorkflow);
					//	await CurrentUnitOfWork.SaveChangesAsync();
					await _projectFileWorkflowRepository.UpdateAsync(userdata);
					if (projectFile.IsApproved != true)
					//	await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), projectFile.FileName + " need your approval", NotificationSeverity.Info);
                        await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), new LocalizableString("{0}needyourapproval", GRCConsts.LocalizationSourceName), new Dictionary<string, object> { { "0", projectFile.FileName } }, Abp.Notifications.NotificationSeverity.Info);

                    //MailMessage mail = new MailMessage
                    //{
                    //	Subject = "File that need my approval",
                    //	Body = "hello",//mailMessage.ToString(),
                    //	IsBodyHtml = true,
                    //	To = { user.EmailAddress },
                    //	From = new MailAddress(usermain.EmailAddress)
                    //};
                    //await _emailSender.SendAsync(mail);
                    input.FileName = projectFile.DocumentName;
                    await BackgroundJobManager.EnqueueAsync<DocumentNotificationJob, TaskNotificationJobArgs>(new TaskNotificationJobArgs
                    {
                        TenantId = (int?)AbpSession.TenantId,
                        WorkFlowApproval = input,
                        NotificationType = 2,
                        UserId = usermain.Id,
                        SenderId = AbpSession.UserId
                    });
                    var receiver = new UserIdentifier((int?)AbpSession.TenantId, userdata.UserId.Value);
                    var sender = new UserIdentifier(AbpSession.TenantId, AbpSession.UserId.Value);

                    var clients = _onlineClientManager.GetAllByUserId(receiver);
                    if (clients.Any())
                    {
                        await _chatCommunicator.UpdateApproverCount(clients, new ApprovalDetails { Message = projectFile.FileName + " need your approval", UserId = userdata.UserId.Value });
                    }
                    else
                    {
                        await _chatCommunicator.UpdateApproverCount(
               _onlineClientManager.GetAllByUserId(sender),
new ApprovalDetails { Message = projectFile.FileName + " need your approval", UserId = userdata.UserId.Value });
                        await _chatCommunicator.UpdateApproverCount(
              _onlineClientManager.GetAllByUserId(receiver),
new ApprovalDetails { Message = projectFile.FileName + " need your approval", UserId = userdata.UserId.Value });
                    }
                }
                if (projectFile.FlowType == 2 && projectFile.ProjectFileWorkflows.All(c => c.Status != null) && projectFile.ProjectFileWorkflows.All(c => c.Status == 1))
                {
                    var pfc = _lookup_projectFileRepository.GetAll().Where(c => c.CurrentFile == true && c.Id==projectFile.Id).FirstOrDefault();
                    if (pfc != null && projectFile.ModuleId!= (int)GRC.Status.ModuleStatusNames.ChatModuleName.MOC)
                    {
                        pfc.CurrentFile = false;
                        //if (pfc.ResolutionStatus == 2)
                        //    pfc.ResolutionStatus = 5;
                        pfc.ActiveFile = false;
                        await _lookup_projectFileRepository.UpdateAsync(pfc);
                        await CurrentUnitOfWork.SaveChangesAsync();

                        input.FileName = projectFile.DocumentName;
                        await BackgroundJobManager.EnqueueAsync<DocumentNotificationJob, TaskNotificationJobArgs>(new TaskNotificationJobArgs
                        {
                            TenantId = (int?)AbpSession.TenantId,
                            WorkFlowApproval = input,
                            NotificationType = 3,
                            UserId = projectFile.CreatorUserId,
                            SenderId = AbpSession.UserId
                        });
                    }
                    projectFile.ResolutionStatus = 2;
                    projectFile.IsApproved = true;
                    projectFile.ApprovalDate = DateTime.Now;

                    if (projectFile.ModuleId != (int?)GRC.Status.ModuleStatusNames.ChatModuleName.MOC)
                    {
                        projectFile.CurrentFile = true;
                        projectFile.ActiveFile = true;
                    }
                    projectFile.ApprovalDate = DateTime.Now;

                    if (projectFile.MoveAfterId != null)
                    {
                        projectFile.ProjectId = projectFile.MoveAfterId;

                    }
                    if (projectFile.ProjectId == null || projectFile.ModuleId== (int?)GRC.Status.ModuleStatusNames.ChatModuleName.MOC)
                    {
                        var moc = await _managementOfChangeRepository.FirstOrDefaultAsync((int)projectFile.RecordId);
                        moc.IsApproved = 2;
                        await _managementOfChangeRepository.UpdateAsync(moc);
                        CreateOrEditTodolistDto1 task = new CreateOrEditTodolistDto1
                        {
							Title = L("MOCneedtoimplement"),
							MasterRecordId = moc.Id,
							ModuleId = (int)GRC.Status.ModuleStatusNames.ChatModuleName.MOC,
							Description = moc.Description,
							Status = 1,
							AssignedTo = moc.ImplementedById
						};
                        projectFile.Notes = moc.AutoCode;

                        await _todolistsAppService.CreateOrEdit(task);
                    }
                    await _lookup_projectFileRepository.UpdateAsync(projectFile);
                    await CurrentUnitOfWork.SaveChangesAsync();
                }
            }
			else if (projectFile.FlowType == 1 && input.Status == 1)
			{
				var projectFileWorkflow = await _projectFileWorkflowRepository.FirstOrDefaultAsync((int)input.Id);

                // Upload attachment to Azure Blob Storage if present
                if (input.Bytes != null && input.Bytes.Length > 0)
                {
                    var blobUri = await UploadWorkflowAttachmentToAzure(input);
                    if (!string.IsNullOrEmpty(blobUri))
                    {
                        input.Bytes = null; // Clear bytes to avoid storing in DB
                        projectFileWorkflow.FilePath = blobUri;
                    }
                }

				ObjectMapper.Map(input, projectFileWorkflow);
				await CurrentUnitOfWork.SaveChangesAsync();
				if (projectFile.FlowType == 1 && projectFile.ProjectFileWorkflows.Any(c => c.Status != null) && projectFile.ProjectFileWorkflows.All(c => c.Status == 1))
				{
                    var pfc = _lookup_projectFileRepository.GetAll().Where(c => c.CurrentFile == true && c.Id == projectFile.Id).FirstOrDefault();
                    if (pfc != null && projectFile.ModuleId != (int)GRC.Status.ModuleStatusNames.ChatModuleName.MOC)
                    {
                        pfc.CurrentFile = false;
                        //if (pfc.ResolutionStatus == 2)
                        //    pfc.ResolutionStatus = 5;
                        pfc.ActiveFile = false;
                        await _lookup_projectFileRepository.UpdateAsync(pfc);
                        await CurrentUnitOfWork.SaveChangesAsync();
                    }

                    input.FileName = projectFile.DocumentName;
                    await BackgroundJobManager.EnqueueAsync<DocumentNotificationJob, TaskNotificationJobArgs>(new TaskNotificationJobArgs
                    {
                        TenantId = (int?)AbpSession.TenantId,
                        WorkFlowApproval = input,
                        NotificationType = 3,
                        UserId = projectFile.CreatorUserId,
                        SenderId = AbpSession.UserId
                    });
                    projectFile.ResolutionStatus = 2;
					projectFile.IsApproved = true;
                    projectFile.ApprovalDate = DateTime.Now;

                    if (projectFile.ModuleId != (int?)GRC.Status.ModuleStatusNames.ChatModuleName.MOC)
                    {
                        projectFile.CurrentFile = true;
                        projectFile.ActiveFile = true;
                    }
                    projectFile.ApprovalDate = DateTime.Now;
                    if (projectFile.MoveAfterId!=null)
                    {
						projectFile.ProjectId = projectFile.MoveAfterId;

					}
                    if (projectFile.ProjectId == null || projectFile.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.MOC)
                    {
                        var moc = await _managementOfChangeRepository.FirstOrDefaultAsync((int)projectFile.RecordId);
                        moc.IsApproved = 2;
                        await _managementOfChangeRepository.UpdateAsync(moc);
                        projectFile.Notes = moc.AutoCode;

                        CreateOrEditTodolistDto1 task = new CreateOrEditTodolistDto1
                        {
                            Title = L("MOCneedtoimplement"),
                            MasterRecordId = moc.Id,
                            ModuleId = (int)GRC.Status.ModuleStatusNames.ChatModuleName.MOC,
                            Description = moc.Description,
                            Status = 1,
                            AssignedTo = moc.ImplementedById
                        };
                        await _todolistsAppService.CreateOrEdit(task);
                    }
                   
                    await _lookup_projectFileRepository.UpdateAsync(projectFile);
					await CurrentUnitOfWork.SaveChangesAsync();
				}
			}
			

			


		}

         public async Task<bool> Delete(EntityDto input)
         {
            var projectFileWorkflow = await _projectFileWorkflowRepository.FirstOrDefaultAsync((int)input.Id);
           
            if (projectFileWorkflow.Status == null)
            {
                var usermain = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);
                var user = await UserManager.GetUserByIdAsync((long)projectFileWorkflow.UserId);
                await _projectFileWorkflowRepository.DeleteAsync(input.Id);
                await CurrentUnitOfWork.SaveChangesAsync();

                    var projectFile = _lookup_projectFileRepository.GetAll()
               .Include(c => c.ProjectFileWorkflows).Where(c => c.Id == projectFileWorkflow.ProjectFileId.Value).FirstOrDefault();

              //  await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), projectFile.FileName + "is removed from your approvals", NotificationSeverity.Info);
                await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), new LocalizableString("{0}isremovedfromyourapprovals", GRCConsts.LocalizationSourceName), new Dictionary<string, object> { { "0", projectFile.FileName } }, Abp.Notifications.NotificationSeverity.Info);

                // Send email via background job
                await BackgroundJobManager.EnqueueAsync<ProjectFileWorkFlowNotificationJob, ProjectFileWorkflowNotificationJobArgs>(
                    new ProjectFileWorkflowNotificationJobArgs
                    {
                        TenantId = AbpSession.TenantId,
                        UserId = user.Id,
                        SenderId = usermain.Id,
                        NotificationType = ProjectFileWorkflowNotificationJobArgs.RemovedFromApproval,
                        ProjectFileWorkFlow = new GetProjectFileWorkflowViewDto
                        {
                            FileName = projectFile.FileName,
                            ProjectFileId = projectFile.Id,
                            TenantId = AbpSession.TenantId,
                            CreationTime = projectFile.CreationTime,
                            Status = projectFileWorkflow.Status
                        }
                    });

                var receiver = new UserIdentifier((int?)AbpSession.TenantId, (long)projectFileWorkflow.UserId);

                var clients = _onlineClientManager.GetAllByUserId(receiver);

                if (clients.Any())
                {
                    await _chatCommunicator.UpdateApproverCount(clients, new ApprovalDetails { Message = projectFile.FileName + " is removed from your approvals", UserId = (long)projectFileWorkflow.UserId });
                }
            
                if (projectFile.FlowType==2)
                { 
                var userdata = projectFile.ProjectFileWorkflows.Where(c => c.Status == null && c.IsDeleted==false).FirstOrDefault();
                if (userdata != null)
                {
                    userdata.ActivateFlow = true;
                    var user1 = await UserManager.GetUserByIdAsync((long)userdata.UserId);
                    var usermain1 = await UserManager.GetUserByIdAsync((long)userdata.CreatorUserId);
                    //var projectFileWorkflow = await _projectFileWorkflowRepository.FirstOrDefaultAsync((int)input.Id);
                    //	ObjectMapper.Map(input, projectFileWorkflow);
                    //	await CurrentUnitOfWork.SaveChangesAsync();
                    await _projectFileWorkflowRepository.UpdateAsync(userdata);
                    //   if (projectFile.IsApproved != true)
                    //       await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), projectFile.FileName + " need your approval", NotificationSeverity.Info);

                    // Send email via background job to next approver
                    await BackgroundJobManager.EnqueueAsync<ProjectFileWorkFlowNotificationJob, ProjectFileWorkflowNotificationJobArgs>(
                        new ProjectFileWorkflowNotificationJobArgs
                        {
                            TenantId = AbpSession.TenantId,
                            UserId = user1.Id,
                            SenderId = usermain1.Id,
                            NotificationType = ProjectFileWorkflowNotificationJobArgs.NeedApproval,
                            ProjectFileWorkFlow = new GetProjectFileWorkflowViewDto
                            {
                                FileName = projectFile.FileName,
                                ProjectFileId = projectFile.Id,
                                TenantId = AbpSession.TenantId,
                                CreationTime = projectFile.CreationTime,
                                Status = userdata.Status
                            }
                        });

                    var receiver1 = new UserIdentifier((int?)AbpSession.TenantId, userdata.UserId.Value);
                    var sender1 = new UserIdentifier(AbpSession.TenantId, AbpSession.UserId.Value);

                    var clients1 = _onlineClientManager.GetAllByUserId(receiver1);
                    if (clients1.Any())
                    {
                        await _chatCommunicator.UpdateApproverCount(clients1, new ApprovalDetails { Message = projectFile.FileName + " need your approval", UserId = userdata.UserId.Value });
                    }
                    else
                    {
                        await _chatCommunicator.UpdateApproverCount(
               _onlineClientManager.GetAllByUserId(sender1),
new ApprovalDetails { Message = projectFile.FileName + " need your approval", UserId = userdata.UserId.Value });
                        await _chatCommunicator.UpdateApproverCount(
              _onlineClientManager.GetAllByUserId(receiver1),
new ApprovalDetails { Message = projectFile.FileName + " need your approval", UserId = userdata.UserId.Value });
                    }
                }
                }
                var pfc = _lookup_projectFileRepository.GetAll().Where(c => c.CurrentFile == true && c.Id == projectFile.Id /*&& c.ParentId!=null*/).FirstOrDefault();
                var pwf = projectFile.ProjectFileWorkflows.Where(c => c.IsDeleted == false);

                if (pfc != null && projectFile.ModuleId != (int)GRC.Status.ModuleStatusNames.ChatModuleName.MOC)
                {
                    pfc.CurrentFile = false;
                    if (pfc.ResolutionStatus == 2)
                        pfc.ResolutionStatus = 5;
                    pfc.ActiveFile = false;
                    await _lookup_projectFileRepository.UpdateAsync(pfc);
                    await CurrentUnitOfWork.SaveChangesAsync();
                }

                if (pwf.All(c=>c.Status==1))
                {
                    projectFile.CurrentFile = true;
                    projectFile.ActiveFile= true;
                    projectFile.ResolutionStatus = 2;
                    projectFile.ApprovalDate = DateTime.Now;
                    projectFile.IsApproved = true;

                    await _lookup_projectFileRepository.UpdateAsync(projectFile);
                }


                return true;
            }
            else
            {
                return false;

            }
        } 

		public async Task<FileDto> GetProjectFileWorkflowsToExcel(GetAllProjectFileWorkflowsForExcelInput input)
         {
			
			var filteredProjectFileWorkflows = _projectFileWorkflowRepository.GetAll()
						.Include( e => e.UserFk)
						.Include( e => e.ProjectFileFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Comment.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.CommentFilter),  e => e.Comment == input.CommentFilter)
						.WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
						.WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProjectFileFileNameFilter), e => e.ProjectFileFk != null && e.ProjectFileFk.FileName == input.ProjectFileFileNameFilter);

			var query = (from o in filteredProjectFileWorkflows
                         join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_projectFileRepository.GetAll() on o.ProjectFileId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetProjectFileWorkflowForViewDto() { 
							ProjectFileWorkflow = new ProjectFileWorkflowDto
							{
                                Comment = o.Comment,
                                Status = o.Status,
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	ProjectFileFileName = s2 == null || s2.FileName == null ? "" : s2.FileName.ToString()
						 });


            var projectFileWorkflowListDtos = await query.ToListAsync();

            return _projectFileWorkflowsExcelExporter.ExportToFile(projectFileWorkflowListDtos);
         }


			public async Task<List<ProjectFileWorkflowUserLookupTableDto>> GetAllUserForTableDropdown()
			{
				return await _lookup_userRepository.GetAll()
					.Select(user => new ProjectFileWorkflowUserLookupTableDto
					{
						Id = user.Id,
						DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
					}).ToListAsync();
			}
							
			public async Task<List<ProjectFileWorkflowProjectFileLookupTableDto>> GetAllProjectFileForTableDropdown()
			{
				return await _lookup_projectFileRepository.GetAll()
					.Select(projectFile => new ProjectFileWorkflowProjectFileLookupTableDto
					{
						Id = projectFile.Id,
						DisplayName = projectFile == null || projectFile.FileName == null ? "" : projectFile.FileName.ToString()
					}).ToListAsync();
			}

		/// <summary>
		/// Upload workflow attachment to Azure Blob Storage
		/// </summary>
		private async Task<string> UploadWorkflowAttachmentToAzure(CreateOrEditProjectFileWorkflowDto input)
		{
			if (input.Bytes == null || input.Bytes.Length == 0)
				return null;

			try
			{
				var container = await _blobMethods.SetUpContainer();
				var fileName = $"workflow-attachments/{input.ProjectFileId}/{Guid.NewGuid()}{Path.GetExtension(input.FileName)}";
				var blob = await _blobMethods.UploadFromByteArray(input.Bytes, fileName, input.ContentType ?? "application/octet-stream");
				return blob.Uri.AbsoluteUri;
			}
			catch (Exception ex)
			{
				Logger.Error("Error uploading workflow attachment to Azure", ex);
				return null;
			}
		}

		/// <summary>
		/// Get workflow attachment for download
		/// </summary>
		public async Task<ProjectFileWorkflowDto> GetWorkflowAttachment(int workflowId)
		{
			var workflow = await _projectFileWorkflowRepository.FirstOrDefaultAsync(workflowId);
			if (workflow == null)
				return null;

			var dto = new ProjectFileWorkflowDto
			{
				Id = workflow.Id,
				FileName = workflow.FileName,
				FileExtension = workflow.FileExtension,
				ContentType = workflow.ContentType,
				FilePath = workflow.FilePath
			};

			// If file is stored in Azure (has FilePath), download from Azure
			if (!string.IsNullOrEmpty(workflow.FilePath))
			{
				try
				{
					var container = await _blobMethods.SetUpContainer();
					var result = await _blobMethods.DownloadToByteArray(container, workflow.FilePath);
					dto.Bytes = result.Item1;
					dto.ContentType = result.Item2;
				}
				catch (Exception ex)
				{
					Logger.Error($"Error downloading workflow attachment from Azure. WorkflowId: {workflowId}", ex);
				}
			}
			else if (workflow.Bytes != null)
			{
				// Fallback to bytes stored in database (legacy)
				dto.Bytes = workflow.Bytes;
			}

			return dto;
		}

    }
}