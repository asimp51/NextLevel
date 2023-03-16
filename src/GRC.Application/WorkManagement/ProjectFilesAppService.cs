using GRC.WorkManagement;
using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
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
using Abp.Net.Mail;
using GRC.Authorization.Users;
using GRC.Notifications;
using Abp.Notifications;
using System.Net.Mail;
using GRC.DocumentControl;
using Abp.RealTime;
using GRC.Chat;
using Abp;

namespace GRC.WorkManagement
{
    public class ProjectFilesAppService : GRCAppServiceBase, IProjectFilesAppService
    {
        private readonly IRepository<ProjectFile> _projectFileRepository;
        private readonly IProjectFilesExcelExporter _projectFilesExcelExporter;
        private readonly IRepository<Project, int> _lookup_projectRepository;
        private readonly IStoreProcedureRepository _storeProcedureRepository;
        private readonly IRepository<ProjectFileWorkflow> _projectFileWorkflowRepository;
        private readonly IEmailSender _emailSender;
        private readonly IUserEmailer _userEmailer;
        private readonly IAppNotifier _appNotifier;
        private readonly UserManager _userManager;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IRepository<DocumentManagement> _documentManagementRepository;
        private readonly IChatCommunicator _chatCommunicator;
        private readonly IOnlineClientManager<ChatChannel> _onlineClientManager;

        public ProjectFilesAppService(IOnlineClientManager<ChatChannel> onlineClientManager,IChatCommunicator chatCommunicator,IRepository<DocumentManagement> documentManagementRepository,IRepository<User, long> lookup_userRepository,UserManager userManager,IAppNotifier appNotifier, IUserEmailer userEmailer, IEmailSender emailSender,IRepository<ProjectFileWorkflow> projectFileWorkflowRepository,IStoreProcedureRepository storeProcedureRepository,IRepository<ProjectFile> projectFileRepository, IProjectFilesExcelExporter projectFilesExcelExporter, IRepository<Project, int> lookup_projectRepository)
        {
            _projectFileRepository = projectFileRepository;
            _chatCommunicator = chatCommunicator;
            _onlineClientManager = onlineClientManager;
            _projectFilesExcelExporter = projectFilesExcelExporter;
            _lookup_projectRepository = lookup_projectRepository;
            _storeProcedureRepository = storeProcedureRepository;
            _projectFileWorkflowRepository = projectFileWorkflowRepository;
            _emailSender = emailSender;
            _userEmailer = userEmailer;
            _appNotifier = appNotifier;
            _userManager = userManager;
            _lookup_userRepository = lookup_userRepository;
            _documentManagementRepository = documentManagementRepository;
        }

        public async Task<PagedResultDto<GetProjectFileForViewDto>> GetAll(GetAllProjectFilesInput input)
        {

            var filteredProjectFiles = _projectFileRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.ContentType.Contains(input.Filter) || e.FileExtension.Contains(input.Filter) || e.FileName.Contains(input.Filter))

                        .WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter), e => e.ContentType == input.FilePathFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileExtensionFilter), e => e.FileExtension == input.FileExtensionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileNameFilter), e => e.FileName == input.FileNameFilter);
                      //  .WhereIf(!string.IsNullOrWhiteSpace(input.FileSizeFilter), e => e.FileSize == input.FileSizeFilter)
                      //  .WhereIf(!string.IsNullOrWhiteSpace(input.ProjectNameFilter), e => e.ProjectFk != null && e.ProjectFk.Name == input.ProjectNameFilter);

            var pagedAndFilteredProjectFiles = filteredProjectFiles
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var projectFiles = from o in pagedAndFilteredProjectFiles
                               join o1 in _lookup_projectRepository.GetAll() on o.ProjectId equals o1.Id into j1
                               from s1 in j1.DefaultIfEmpty()
                               where o.ModuleId ==input.ModuleId

                               select new GetProjectFileForViewDto()
                               {
                                   ProjectFile = new ProjectFileDto
                                   {
                                       Bytes = o.Bytes,
                                  //     FilePath = o.FilePath,
                                       FileExtension = o.FileExtension,
                                       FileName = o.FileName,
                                   //    FileSize = o.FileSize,
                                       Id = o.Id
                                   },
                                   ProjectName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
                               };

            var totalCount = await filteredProjectFiles.CountAsync();

            return new PagedResultDto<GetProjectFileForViewDto>(
                totalCount,
                await projectFiles.ToListAsync()
            );
        }

        public async Task<PagedResultDto<GetProjectFileForViewDto>> MyApproval(GetAllProjectFilesInput input)
        {

            var filteredProjectFiles = _projectFileRepository.GetAll()
                .Include(c => c.ProjectFileWorkflows).ThenInclude(c=>c.UserFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.ContentType.Contains(input.Filter) || e.FileExtension.Contains(input.Filter) || e.FileName.Contains(input.Filter))

                        .WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter), e => e.ContentType == input.FilePathFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileExtensionFilter), e => e.FileExtension == input.FileExtensionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileNameFilter), e => e.FileName == input.FileNameFilter)
            //  .WhereIf(!string.IsNullOrWhiteSpace(input.FileSizeFilter), e => e.FileSize == input.FileSizeFilter)
            //  .WhereIf(!string.IsNullOrWhiteSpace(input.ProjectNameFilter), e => e.ProjectFk != null && e.ProjectFk.Name == input.ProjectNameFilter);
                         .Where(c => c.ProjectFileWorkflows != null && c.ProjectFileWorkflows.Any(c => c.UserId == AbpSession.UserId && c.Status == null && c.ActivateFlow==true));
            var pagedAndFilteredProjectFiles = filteredProjectFiles
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var projectFiles = from o in pagedAndFilteredProjectFiles
                               join o1 in _lookup_projectRepository.GetAll() on o.ProjectId equals o1.Id into j1
                               from s1 in j1.DefaultIfEmpty()
                               join o7 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o7.Id into j7
                               from s7 in j7.DefaultIfEmpty()
                               select new GetProjectFileForViewDto()
                               {
                                   ProjectFile = new ProjectFileDto
                                   {
                                       Bytes = o.Bytes,
                                       FileExtension = o.FileExtension,
                                       FileName = o.DocumentName,
                                       Id = o.Id,
                                       CreationTime=o.CreationTime,
                                       CreatorUserId=o.CreatorUserId
                                   },
                                   ProjectName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                                   FullName = s7 == null || s7.FullName == null ? "" : s7.FullName.ToString(),

                               };

            var totalCount = await filteredProjectFiles.CountAsync();

            return new PagedResultDto<GetProjectFileForViewDto>(
                totalCount,
                await projectFiles.ToListAsync()
            );
        }


        public async Task<PagedResultDto<GetProjectFileForViewDto>> MyApprovalHistory(GetAllProjectFilesInput input)
        {

            var filteredProjectFiles = _projectFileRepository.GetAll()
                        .Include(c=>c.ProjectFileWorkflows).ThenInclude(c => c.UserFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.ContentType.Contains(input.Filter) || e.FileExtension.Contains(input.Filter) || e.FileName.Contains(input.Filter))

                        .WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter), e => e.ContentType == input.FilePathFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileExtensionFilter), e => e.FileExtension == input.FileExtensionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileNameFilter), e => e.FileName == input.FileNameFilter)
            //  .WhereIf(!string.IsNullOrWhiteSpace(input.FileSizeFilter), e => e.FileSize == input.FileSizeFilter)
            //  .WhereIf(!string.IsNullOrWhiteSpace(input.ProjectNameFilter), e => e.ProjectFk != null && e.ProjectFk.Name == input.ProjectNameFilter);
                                      .Where(c => c.ProjectFileWorkflows != null && c.ProjectFileWorkflows.Any(c => c.UserId == AbpSession.UserId && c.Status != null));

            var pagedAndFilteredProjectFiles = filteredProjectFiles
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var projectFiles = from o in pagedAndFilteredProjectFiles

                               join o1 in _lookup_projectRepository.GetAll() on o.ProjectId equals o1.Id into j1
                               from s1 in j1.DefaultIfEmpty()

                               join o7 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o7.Id into j7
                               from s7 in j7.DefaultIfEmpty()

                               //join o8 in _projectFileWorkflowRepository.GetAll() on o.Id equals o8.ProjectFileId into j8
                               //from s8 in j8.DefaultIfEmpty()

                               select new GetProjectFileForViewDto()
                               {
                                   ProjectFile = new ProjectFileDto
                                   {
                                       Bytes = o.Bytes,
                                       FileExtension = o.FileExtension,
                                       FileName = o.DocumentName,
                                       Id = o.Id,
                                       CreationTime = o.CreationTime,
                                       CreatorUserId = o.CreatorUserId,
                                       ResolutionStatus = o.ResolutionStatus
                                   },
                                   ProjectName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                                   ApprovalStatusName = _projectFileWorkflowRepository.GetAll().Where(c => c.ProjectFileId == o.Id && c.UserId==AbpSession.UserId).FirstOrDefault().Status == 1 ? "Approved" : "Rejected",
                                   LastModificationTime = _projectFileWorkflowRepository.GetAll().Where(c => c.ProjectFileId == o.Id && c.UserId == AbpSession.UserId).FirstOrDefault().LastModificationTime,
                                   FullName = s7 == null || s7.FullName == null ? "" : s7.FullName.ToString(),

                               };

            var totalCount = await filteredProjectFiles.CountAsync();

            return new PagedResultDto<GetProjectFileForViewDto>(
                totalCount,
                await projectFiles.ToListAsync()
            );
        }

        public async Task<GetProjectFileForViewDto> GetProjectFileForView(int id)
        {
          

            var projectFile = _projectFileRepository.GetAll()
                .Include(c => c.ProjectFileWorkflows).ThenInclude(c => c.UserFk).Where(c => c.Id == id).FirstOrDefault();

            var output = new GetProjectFileForViewDto { ProjectFile = ObjectMapper.Map<ProjectFileDto>(projectFile), ProjectFiles = ObjectMapper.Map<List<ProjectFileDto>>(_projectFileRepository.GetAll().Where(c => c.DocumentName == projectFile.DocumentName && (c.Id !=projectFile.Id && c.FileName != projectFile.FileName)).ToList()) };
            var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)projectFile.ProjectId);
               output.ProjectName = _lookupProject?.Name?.ToString();
            //if (output.ProjectFile.RecordId != null)
            //{
            //    var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectFile.RecordId);
            //    output.ProjectName = _lookupProject?.Name?.ToString();
            //}
            //else if (output.ProjectFile.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project)
            //{
            //    var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectFile.RecordId);
            //    output.ProjectName = _lookupProject?.Name?.ToString();
            //}
            //else if (output.ProjectFile.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project)
            //{
            //    var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectFile.RecordId);
            //    output.ProjectName = _lookupProject?.Name?.ToString();
            //}
            //else if (output.ProjectFile.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project)
            //{
            //    var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectFile.RecordId);
            //    output.ProjectName = _lookupProject?.Name?.ToString();
            //}
            //else if (output.ProjectFile.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project)
            //{
            //    var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectFile.RecordId);
            //    output.ProjectName = _lookupProject?.Name?.ToString();
            //}
            //else if (output.ProjectFile.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project)
            //{
            //    var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectFile.RecordId);
            //    output.ProjectName = _lookupProject?.Name?.ToString();
            //}
            //else if (output.ProjectFile.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project)
            //{
            //    var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectFile.RecordId);
            //    output.ProjectName = _lookupProject?.Name?.ToString();
            //}
            //else if (output.ProjectFile.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project)
            //{
            //    var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectFile.RecordId);
            //    output.ProjectName = _lookupProject?.Name?.ToString();
            //}
            //else if (output.ProjectFile.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project)
            //{
            //    var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectFile.RecordId);
            //    output.ProjectName = _lookupProject?.Name?.ToString();
            //}
            //else if (output.ProjectFile.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project)
            //{
            //    var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectFile.RecordId);
            //    output.ProjectName = _lookupProject?.Name?.ToString();
            //}

            return output;
        }

        public async Task<List<dynamic>> UserListWithDepartment()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            return await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartment", parameters);


        }
        public int GetProjectFileWorkflowId(int Id)
        {

            return (from pf in _projectFileRepository.GetAll()
                    join pfw in _projectFileWorkflowRepository.GetAll() on pf.Id equals pfw.ProjectFileId
                    where pfw.ProjectFileId == Id && pfw.UserId == AbpSession.UserId
                    select pfw.Id).FirstOrDefault();


        }

        public async Task<List<ProjectFileWorkflowDto>> GetSelectedUser(int? id)
        {
            return ObjectMapper.Map<List<ProjectFileWorkflowDto>>((from p in _projectFileRepository.GetAll()
                    join pa in _projectFileWorkflowRepository.GetAll() on p.Id equals pa.ProjectFileId
                    where p.Id == id
                    select pa).ToList());


        }

        public async Task<GetProjectFileForEditOutput> GetProjectFileForEdit(EntityDto input)
        {
            var projectFile = _projectFileRepository.GetAll()
                         .Include(c => c.ProjectFileWorkflows).ThenInclude(c => c.UserFk).Where(c => c.Id == input.Id).FirstOrDefault();
            var output = new GetProjectFileForEditOutput { ProjectFile = ObjectMapper.Map<CreateProjectFileDto>(projectFile) };
            var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)projectFile.ProjectId);
            output.ProjectName = _lookupProject?.Name?.ToString();
            //if (output.ProjectFile.RecordId != null && output.ProjectFile.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project)
            //{
            //    var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectFile.RecordId);
            //    output.ProjectName = _lookupProject?.Name?.ToString();
            //}
            //else if (output.ProjectFile.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document)
            //{
            //    var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectFile.RecordId);
            //    output.ProjectName = _lookupProject?.Name?.ToString();
            //}
            //else if (output.ProjectFile.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project)
            //{
            //    var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectFile.RecordId);
            //    output.ProjectName = _lookupProject?.Name?.ToString();
            //}
            //else if (output.ProjectFile.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project)
            //{
            //    var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectFile.RecordId);
            //    output.ProjectName = _lookupProject?.Name?.ToString();
            //}
            //else if (output.ProjectFile.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project)
            //{
            //    var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectFile.RecordId);
            //    output.ProjectName = _lookupProject?.Name?.ToString();
            //}
            //else if (output.ProjectFile.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project)
            //{
            //    var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectFile.RecordId);
            //    output.ProjectName = _lookupProject?.Name?.ToString();
            //}
            //else if (output.ProjectFile.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project)
            //{
            //    var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectFile.RecordId);
            //    output.ProjectName = _lookupProject?.Name?.ToString();
            //}
            //else if (output.ProjectFile.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project)
            //{
            //    var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectFile.RecordId);
            //    output.ProjectName = _lookupProject?.Name?.ToString();
            //}
            //else if (output.ProjectFile.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project)
            //{
            //    var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectFile.RecordId);
            //    output.ProjectName = _lookupProject?.Name?.ToString();
            //}
            //else if (output.ProjectFile.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Project)
            //{
            //    var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)output.ProjectFile.RecordId);
            //    output.ProjectName = _lookupProject?.Name?.ToString();
            //}

            return output;
        }

        public async Task Create(CreateProjectFileDto input)
        {
            var projectFile = ObjectMapper.Map<ProjectFile>(input);


            if (AbpSession.TenantId != null)
            {
                projectFile.TenantId = (int?)AbpSession.TenantId;
            }


            await _projectFileRepository.InsertAsync(projectFile);
        }

        public async Task<int> Update(EditProjectFileDto input)
        {
            var projectFile = await _projectFileRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, projectFile);

            // await _projectFileRepository.UpdateAsync(projectFile);
            if (input.Approvers != null && input.IsApproval)
            {
                //  var mailMessage = new StringBuilder();
                //  mailMessage = await _userEmailer.RepalceBody(input.TemplateMRM, AbpSession.TenantId);

                var usermain = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);
                if (input.FlowType == 1)
                {
                    foreach (var itm in input.Approvers)
                    {
                        var checkUser = (from u in _projectFileWorkflowRepository.GetAll()
                                         where u.UserId == itm && u.ProjectFileId==input.Id
                                         select u).FirstOrDefault();
                        if (checkUser == null)
                        {
                            var user = await UserManager.GetUserByIdAsync(itm);

                            //await _userEmailer.(
                            ProjectFileWorkflow Reviewer = new ProjectFileWorkflow();
                            Reviewer.ProjectFileId = input.Id;
                            Reviewer.UserId = itm;
                            Reviewer.CreatorUserId = AbpSession.UserId;
                            Reviewer.ActivateFlow = true;

                            if (AbpSession.TenantId != null)
                            {
                                Reviewer.TenantId = (int?)AbpSession.TenantId;
                            }
                            await _projectFileWorkflowRepository.InsertAsync(Reviewer);
                            await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), projectFile.FileName + " need your approval", NotificationSeverity.Info);

                            MailMessage mail = new MailMessage
                            {
                                Subject = "File that need your approval",
                                Body = "hello",//mailMessage.ToString(),
                                IsBodyHtml = true,
                                To = { user.EmailAddress },
                                From = new MailAddress(usermain.EmailAddress)
                            };
                            await _emailSender.SendAsync(mail);
                            var receiver = new UserIdentifier((int?)AbpSession.TenantId, itm);
                            var sender = new UserIdentifier(AbpSession.TenantId, AbpSession.UserId.Value);

                            var clients = _onlineClientManager.GetAllByUserId(receiver);
                            if (clients.Any())
                            {
                                await _chatCommunicator.UpdateApproverCount(clients, new ApprovalDetails { Message= projectFile.FileName + " need your approval" ,UserId= itm });
                            }
                            else
                            {
                                await _chatCommunicator.UpdateApproverCount(
                       _onlineClientManager.GetAllByUserId(sender),
                       new ApprovalDetails { Message = projectFile.FileName + " need your approval", UserId = itm }
                       );
                                await _chatCommunicator.UpdateApproverCount(
                      _onlineClientManager.GetAllByUserId(receiver),
                      new ApprovalDetails { Message = projectFile.FileName + " need your approval", UserId = itm }
                      );
                            }
                        }
                    }
                }
                else
                {
                    int i = 1;
                    foreach (var itm in input.Approvers)
                    {
                        var checkUser = (from u in _projectFileWorkflowRepository.GetAll()
                                         where u.UserId == itm &&  u.ProjectFileId==input.Id
                                         select u).FirstOrDefault();
                        if (checkUser == null)
                        {
                            if (i == 1)
                            {
                                var user = await UserManager.GetUserByIdAsync(itm);

                                //await _userEmailer.(
                                ProjectFileWorkflow Reviewer = new ProjectFileWorkflow();
                                Reviewer.ProjectFileId = input.Id;
                                Reviewer.UserId = itm;
                                Reviewer.ActivateFlow = true;
                                Reviewer.CreatorUserId = AbpSession.UserId;
                                if (AbpSession.TenantId != null)
                                {
                                    Reviewer.TenantId = (int?)AbpSession.TenantId;
                                }
                                await _projectFileWorkflowRepository.InsertAsync(Reviewer);
                                await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), projectFile.FileName + " need your approval", NotificationSeverity.Info);

                                MailMessage mail = new MailMessage
                                {
                                    Subject = "File that need my approval",
                                    Body = "hello",//mailMessage.ToString(),
                                    IsBodyHtml = true,
                                    To = { user.EmailAddress },
                                    From = new MailAddress(usermain.EmailAddress)
                                };
                                await _emailSender.SendAsync(mail);
                                var receiver = new UserIdentifier((int?)AbpSession.TenantId, itm);
                                var sender = new UserIdentifier(AbpSession.TenantId, AbpSession.UserId.Value);

                                var clients = _onlineClientManager.GetAllByUserId(receiver);
                                if (clients.Any())
                                {
                                    await _chatCommunicator.UpdateApproverCount(clients, new ApprovalDetails { Message = projectFile.FileName + " need your approval", UserId = itm });
                                }
                                else
                                {
                                    await _chatCommunicator.UpdateApproverCount(
                           _onlineClientManager.GetAllByUserId(sender),
new ApprovalDetails { Message = projectFile.FileName + " need your approval", UserId = itm }
);
                                    await _chatCommunicator.UpdateApproverCount(
                          _onlineClientManager.GetAllByUserId(receiver),
new ApprovalDetails { Message = projectFile.FileName + " need your approval", UserId = itm });
                                }
                            }
                            
                        }
                            else
                            {

                                //await _userEmailer.(
                                ProjectFileWorkflow Reviewer = new ProjectFileWorkflow();
                                Reviewer.ProjectFileId = input.Id;
                                Reviewer.UserId = itm;
                                Reviewer.ActivateFlow = false;
                                Reviewer.CreatorUserId = AbpSession.UserId;
                                if (AbpSession.TenantId != null)
                                {
                                    Reviewer.TenantId = (int?)AbpSession.TenantId;
                                }
                                await _projectFileWorkflowRepository.InsertAsync(Reviewer);
                            }
                            i++;
                        }
                    }

                   
                    //await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), projectFile.FileName + " need your approval", NotificationSeverity.Info);

                    //MailMessage mail = new MailMessage
                    //{
                    //    Subject = "File that need my approval",
                    //    Body = "hello",//mailMessage.ToString(),
                    //    IsBodyHtml = true,
                    //    To = { user.EmailAddress },
                    //    From = new MailAddress(usermain.EmailAddress)
                    //};
                    //await _emailSender.SendAsync(mail);



                
            }
            return (int)input.Id;
        }


        public async Task<object> RetentoinUpdate(RetentionProjectFileDto input)
        {
            var projectFile = await _projectFileRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, projectFile);
            return input.Id;
        }

        public async Task<GetProjectFileForViewDto> CurrentFile(int id)
        {
            var projectFile = _projectFileRepository.GetAll()
               .Include(c => c.ProjectFileWorkflows).ThenInclude(c => c.UserFk).Where(c => c.Id == id).FirstOrDefault();
            projectFile.CurrentFile = true;
            projectFile.ActiveFile = true;

            await _projectFileRepository.UpdateAsync(projectFile);

            var ProjectFiles = _projectFileRepository.GetAll().Where(c => c.DocumentName == projectFile.DocumentName && (c.Id != projectFile.Id && c.FileName != projectFile.FileName)).ToList();
            foreach (var itm in ProjectFiles)
            {
                var data = await _projectFileRepository.GetAsync(itm.Id);
               
                    data.ActiveFile = false;
                    data.CurrentFile = false;
                
                await _projectFileRepository.UpdateAsync(data);
            }
            var output = new GetProjectFileForViewDto { ProjectFile = ObjectMapper.Map<ProjectFileDto>(projectFile), ProjectFiles = ObjectMapper.Map<List<ProjectFileDto>>(ProjectFiles)  };
            var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)projectFile.ProjectId);
            output.ProjectName = _lookupProject?.Name?.ToString();

            return output;
        }

        public async Task CurrentFile(CurrentProjectFileDto input)
        {
            var projectFile = await _projectFileRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, projectFile);
        }

        public async Task Delete(EntityDto input)
        {
            var projectFile = await _projectFileRepository.FirstOrDefaultAsync((int)input.Id);
            if (projectFile.ResolutionStatus != 2)
            {
                await _projectFileRepository.DeleteAsync(input.Id);
                await CurrentUnitOfWork.SaveChangesAsync();


                var ProjectFiles = _projectFileRepository.GetAll().Where(c => c.DocumentName == projectFile.DocumentName && (c.Id != projectFile.Id && c.FileName != projectFile.FileName)).FirstOrDefault();
                if (ProjectFiles != null)
                {
                    ProjectFiles.ActiveFile = true;
                    ProjectFiles.CurrentFile = true;

                    await _projectFileRepository.UpdateAsync(ProjectFiles);
                }
            }
        }

        public async Task<FileDto> GetProjectFilesToExcel(GetAllProjectFilesForExcelInput input)
        {

            var filteredProjectFiles = _projectFileRepository.GetAll()
                        //    .Include(e => e.ProjectFk)
                        //  .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.FilePath.Contains(input.Filter) || e.FileExtension.Contains(input.Filter) || e.FileName.Contains(input.Filter) || e.FileSize.Contains(input.Filter))
                        //  .WhereIf(input.MinBytesFilter != null, e => e.Bytes >= input.MinBytesFilter)
                        //  .WhereIf(input.MaxBytesFilter != null, e => e.Bytes <= input.MaxBytesFilter)
                        //  .WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter), e => e.FilePath == input.FilePathFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileExtensionFilter), e => e.FileExtension == input.FileExtensionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileNameFilter), e => e.FileName == input.FileNameFilter);
                      //  .WhereIf(!string.IsNullOrWhiteSpace(input.FileSizeFilter), e => e.FileSize == input.FileSizeFilter)
                      //  .WhereIf(!string.IsNullOrWhiteSpace(input.ProjectNameFilter), e => e.ProjectFk != null && e.ProjectFk.Name == input.ProjectNameFilter);

            var query = (from o in filteredProjectFiles
                         join o1 in _lookup_projectRepository.GetAll() on o.RecordId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         select new GetProjectFileForViewDto()
                         {
                             ProjectFile = new ProjectFileDto
                             {
                                 Bytes = o.Bytes,
                               //  FilePath = o.FilePath,
                                 FileExtension = o.FileExtension,
                                 FileName = o.FileName,
                              //   FileSize = o.FileSize,
                                 Id = o.Id
                             },
                             ProjectName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
                         });


            var projectFileListDtos = await query.ToListAsync();

            return _projectFilesExcelExporter.ExportToFile(projectFileListDtos);
        }


        public async Task<List<ProjectFileProjectLookupTableDto>> GetAllProjectForTableDropdown(int id)
        {
            var parameters1 = new SqlParameter[] {
                new  SqlParameter("@Id", id),
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var space = ObjectMapper.Map<List<ProjectDto>>(await _storeProcedureRepository.GetStoreProcedureService("GetSapceId", parameters1));

           

            var projects = _lookup_projectRepository.GetAll().Where(c=>c.ParentId== space.FirstOrDefault().Id);
            return  projects.Where(c=>c.Type!=4)
                .Select(project => new ProjectFileProjectLookupTableDto
                {
                    Id = project.Id,
                    DisplayName = project == null || project.Name == null ? "" : project.Name.ToString()
                }).ToList();
        }

    }
}