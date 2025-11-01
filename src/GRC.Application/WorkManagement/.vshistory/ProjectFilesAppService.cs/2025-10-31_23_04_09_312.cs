using Abp;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.BackgroundJobs;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.EntityHistory;
using Abp.Events.Bus.Entities;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Abp.Localization;
using Abp.Net.Mail;
using Abp.Notifications;
using Abp.Organizations;
using Abp.RealTime;
using Abp.UI;
using GRC.Authorization;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Authorization.Users.Importing;
using GRC.Chat;
using GRC.Common;
using GRC.DocumentControl;
using GRC.Dto;
using GRC.FileStorage;
using GRC.HSE;
using GRC.MOC;
using GRC.MOC.Dtos;
using GRC.MRM.Dtos;
using GRC.Notifications;
using GRC.StoreProcedure;
using GRC.WorkManagement;
using GRC.WorkManagement.Dtos;
using GRC.WorkManagement.Exporting;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PayPalCheckoutSdk.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Net.Mail;
using System.Threading.Tasks;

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
        private readonly IRepository<GRC.DocumentControl.DocumentManagement> _documentManagementRepository;
        private readonly IChatCommunicator _chatCommunicator;
        private readonly IOnlineClientManager<ChatChannel> _onlineClientManager;
        private readonly IRepository<ManagementOfChange> _managementOfChangeRepository;
        private readonly IRepository<TypeOfChange, int> _lookup_typeOfChangeRepository;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IBlobMethods _blobMethods;
        protected readonly IBackgroundJobManager BackgroundJobManager;
        private readonly IRepository<EntityChange, long> _entityChangeRepository;
        private readonly IRepository<EntityChangeSet, long> _entityChangeSetRepository;
        private readonly IRepository<EntityPropertyChange, long> _entityPropertyChangeRepository;
        private readonly IRepository<ApplicationReminder> _applicationReminderRepository;
        private readonly IRepository<GRC.DocumentControl.DocumentCategory> _documentCategoryRepository;
        private readonly IRepository<GRC.DocumentControl.DocumentType> _documentTypeRepository;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;


        public ProjectFilesAppService(IBackgroundJobManager backgroundJobManager,IBlobMethods blobMethods,IUnitOfWorkManager unitOfWorkManager, IRepository<TypeOfChange, int> lookup_typeOfChangeRepository,IRepository<ManagementOfChange> managementOfChangeRepository,IOnlineClientManager<ChatChannel> onlineClientManager,IChatCommunicator chatCommunicator,IRepository<GRC.DocumentControl.DocumentManagement> documentManagementRepository,IRepository<User, long> lookup_userRepository,UserManager userManager,IAppNotifier appNotifier, IUserEmailer userEmailer, IEmailSender emailSender,IRepository<ProjectFileWorkflow> projectFileWorkflowRepository,IStoreProcedureRepository storeProcedureRepository,IRepository<ProjectFile> projectFileRepository, IProjectFilesExcelExporter projectFilesExcelExporter, IRepository<Project, int> lookup_projectRepository, IRepository<EntityChange, long> entityChangeRepository, IRepository<EntityChangeSet, long> entityChangeSetRepository, IRepository<EntityPropertyChange, long> entityPropertyChangeRepository, IRepository<ApplicationReminder> applicationReminderRepository, IRepository<GRC.DocumentControl.DocumentCategory> documentCategoryRepository, IRepository<GRC.DocumentControl.DocumentType> documentTypeRepository, IRepository<OrganizationUnit, long> organizationUnitRepository)
        {
            BackgroundJobManager = backgroundJobManager;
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
            _managementOfChangeRepository = managementOfChangeRepository;
            _lookup_typeOfChangeRepository = lookup_typeOfChangeRepository;
            _unitOfWorkManager = unitOfWorkManager;
            _blobMethods = blobMethods;
            _entityChangeRepository = entityChangeRepository;
            _entityChangeSetRepository = entityChangeSetRepository;
            _entityPropertyChangeRepository = entityPropertyChangeRepository;
            _applicationReminderRepository = applicationReminderRepository;
            _documentCategoryRepository = documentCategoryRepository;
            _documentTypeRepository = documentTypeRepository;
            _organizationUnitRepository = organizationUnitRepository;
        }

        public async Task<PagedResultDto<GetProjectFileForViewDto>> GetAll(GetAllProjectFilesInput input)
        {
            //using (CurrentUnitOfWork.se(AbpDataFilters.))
            //{
            //    var phones = _projectFileRepository.GetAllList(c=>c.TenantId==2 );
            //}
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
                                   where o.ModuleId == input.ModuleId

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
                .Include(c => c.ProjectFileWorkflows).ThenInclude(c => c.UserFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.ContentType.Contains(input.Filter) || e.FileExtension.Contains(input.Filter) || e.FileName.Contains(input.Filter))

                        .WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter), e => e.ContentType == input.FilePathFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileExtensionFilter), e => e.FileExtension == input.FileExtensionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileNameFilter), e => e.FileName == input.FileNameFilter)
                         //  .WhereIf(!string.IsNullOrWhiteSpace(input.FileSizeFilter), e => e.FileSize == input.FileSizeFilter)
                         //  .WhereIf(!string.IsNullOrWhiteSpace(input.ProjectNameFilter), e => e.ProjectFk != null && e.ProjectFk.Name == input.ProjectNameFilter);
                         .Where(c => c.ProjectId != null && c.ProjectFileWorkflows != null && c.ProjectFileWorkflows.Any(c => c.UserId == AbpSession.UserId && c.Status == null && c.ActivateFlow == true));
                var pagedAndFilteredProjectFiles = filteredProjectFiles
                    .OrderBy(input.Sorting ?? "id asc")
                    .PageBy(input);

                var projectFiles = from o in pagedAndFilteredProjectFiles
                                   join o1 in _lookup_projectRepository.GetAll() on o.ProjectId equals o1.Id into j1
                                   from s1 in j1.DefaultIfEmpty()
                                   join o7 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o7.Id into j7
                                   from s7 in j7.DefaultIfEmpty()
                                   where o.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Document
                                   select new GetProjectFileForViewDto()
                                   {
                                       ProjectFile = new ProjectFileDto
                                       {
                                           Bytes = o.Bytes,
                                           FileExtension = o.FileExtension,
                                           FileName = o.DocumentName,
                                           Id = o.Id,
                                           CreationTime = o.CreationTime,
                                           CreatorUserId = o.CreatorUserId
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
                        .Include(c => c.ProjectFileWorkflows).ThenInclude(c => c.UserFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.ContentType.Contains(input.Filter) || e.FileExtension.Contains(input.Filter) || e.FileName.Contains(input.Filter))

                        .WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter), e => e.ContentType == input.FilePathFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileExtensionFilter), e => e.FileExtension == input.FileExtensionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileNameFilter), e => e.FileName == input.FileNameFilter)
                                      //  .WhereIf(!string.IsNullOrWhiteSpace(input.FileSizeFilter), e => e.FileSize == input.FileSizeFilter)
                                      //  .WhereIf(!string.IsNullOrWhiteSpace(input.ProjectNameFilter), e => e.ProjectFk != null && e.ProjectFk.Name == input.ProjectNameFilter);
                                      .Where(c => c.ProjectId != null && c.ProjectFileWorkflows != null && c.ProjectFileWorkflows.Any(c => c.UserId == AbpSession.UserId && c.Status != null));

                var pagedAndFilteredProjectFiles = filteredProjectFiles
                    .OrderBy(input.Sorting ?? "id asc")
                    .PageBy(input);

                var projectFiles = from o in pagedAndFilteredProjectFiles

                                   join o1 in _lookup_projectRepository.GetAll() on o.ProjectId equals o1.Id into j1
                                   from s1 in j1.DefaultIfEmpty()

                                   join o7 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o7.Id into j7
                                   from s7 in j7.DefaultIfEmpty()

                                   where o.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Document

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
                                       ApprovalStatusName = _projectFileWorkflowRepository.GetAll().Where(c => c.ProjectFileId == o.Id && c.UserId == AbpSession.UserId).FirstOrDefault().Status == 1 ? "Approved" : "Rejected",
                                       LastModificationTime = _projectFileWorkflowRepository.GetAll().Where(c => c.ProjectFileId == o.Id && c.UserId == AbpSession.UserId).FirstOrDefault().LastModificationTime,
                                       FullName = s7 == null || s7.FullName == null ? "" : s7.FullName.ToString(),

                                   };

                var totalCount = await filteredProjectFiles.CountAsync();

                return new PagedResultDto<GetProjectFileForViewDto>(
                    totalCount,
                    await projectFiles.ToListAsync()
                );
            
        }

        public async Task<PagedResultDto<GetManagementOfChangeForViewDto>> MyMOCApproval(GetAllManagementOfChangesInput input)
        {
          
                var filteredManagementOfChanges = _managementOfChangeRepository.GetAll()
                       .Include(e => e.AssignedToFk)
                       .Include(e => e.ImplementedByFk)
                       .Include(e => e.TypeOfChangeFk)
                       .Include(e => e.OrganizationUnitFk)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Description.Contains(input.Filter) || e.ModuleName.Contains(input.Filter) || e.Signature.Contains(input.Filter) || e.ImplementeeSignature.Contains(input.Filter) || e.AutoCode.Contains(input.Filter) || e.MitigationAction.Contains(input.Filter) || e.CustomerEmails.Contains(input.Filter))
                       .WhereIf(input.MinChangeSourceFilter != null, e => e.ChangeSource >= input.MinChangeSourceFilter)
                       .WhereIf(input.MaxChangeSourceFilter != null, e => e.ChangeSource <= input.MaxChangeSourceFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                       .WhereIf(input.MinIsRiskFilter != null, e => e.IsRisk >= input.MinIsRiskFilter)
                       .WhereIf(input.MaxIsRiskFilter != null, e => e.IsRisk <= input.MaxIsRiskFilter)
                       .WhereIf(input.MinModuleIdFilter != null, e => e.ModuleId >= input.MinModuleIdFilter)
                       .WhereIf(input.MaxModuleIdFilter != null, e => e.ModuleId <= input.MaxModuleIdFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.ModuleNameFilter), e => e.ModuleName == input.ModuleNameFilter)
                       .WhereIf(input.MinRecordIdFilter != null, e => e.RecordId >= input.MinRecordIdFilter)
                       .WhereIf(input.MaxRecordIdFilter != null, e => e.RecordId <= input.MaxRecordIdFilter)
                       .WhereIf(input.MinIsApprovedFilter != null, e => e.IsApproved >= input.MinIsApprovedFilter)
                       .WhereIf(input.MaxIsApprovedFilter != null, e => e.IsApproved <= input.MaxIsApprovedFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.SignatureFilter), e => e.Signature == input.SignatureFilter)
                       .WhereIf(input.MinImplementationDateFilter != null, e => e.ImplementationDate >= input.MinImplementationDateFilter)
                       .WhereIf(input.MaxImplementationDateFilter != null, e => e.ImplementationDate <= input.MaxImplementationDateFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.ImplementeeSignatureFilter), e => e.ImplementeeSignature == input.ImplementeeSignatureFilter)
                       // .WhereIf(!string.IsNullOrWhiteSpace(input.MOCCodeFilter), e => e.MOCCode == input.MOCCodeFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.MitigationActionFilter), e => e.MitigationAction == input.MitigationActionFilter)
                       .WhereIf(input.IsCustomerFilter.HasValue && input.IsCustomerFilter > -1, e => (input.IsCustomerFilter == 1 && e.IsCustomer) || (input.IsCustomerFilter == 0 && !e.IsCustomer))
                       .WhereIf(!string.IsNullOrWhiteSpace(input.CustomerEmailsFilter), e => e.CustomerEmails == input.CustomerEmailsFilter)
                       .WhereIf(input.IsDocumentModifiedFilter.HasValue && input.IsDocumentModifiedFilter > -1, e => (input.IsDocumentModifiedFilter == 1 && e.IsDocumentModified) || (input.IsDocumentModifiedFilter == 0 && !e.IsDocumentModified))
                       .WhereIf(input.IsPersonnelTrainedFilter.HasValue && input.IsPersonnelTrainedFilter > -1, e => (input.IsPersonnelTrainedFilter == 1 && e.IsPersonnelTrained) || (input.IsPersonnelTrainedFilter == 0 && !e.IsPersonnelTrained))
                       .WhereIf(input.IsCustomerNotifiedFilter.HasValue && input.IsCustomerNotifiedFilter > -1, e => (input.IsCustomerNotifiedFilter == 1 && e.IsCustomerNotified) || (input.IsCustomerNotifiedFilter == 0 && !e.IsCustomerNotified))
                       .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssignedToFk != null && e.AssignedToFk.Name == input.UserNameFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.ImplementedByFk != null && e.ImplementedByFk.Name == input.UserName2Filter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.TypeOfChangeTitleFilter), e => e.TypeOfChangeFk != null && e.TypeOfChangeFk.Title == input.TypeOfChangeTitleFilter)
                       .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter);

                var pagedAndFilteredManagementOfChanges = filteredManagementOfChanges
                    .OrderBy(input.Sorting ?? "id asc")
                    .PageBy(input);

                var managementOfChanges = from o in pagedAndFilteredManagementOfChanges

                                          join o3 in _lookup_typeOfChangeRepository.GetAll() on o.TypeOfChangeId equals o3.Id

                                          join o4 in _projectFileRepository.GetAll() on o.Id equals o4.RecordId

                                          join o5 in _projectFileWorkflowRepository.GetAll() on o4.Id equals o5.ProjectFileId

                                          where o5.Status == null && o5.UserId == AbpSession.UserId && o4.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.MOC
                                          //let Projectfile = (from pf in _projectFileRepository.GetAll()
                                          //                   where pf.RecordId == o.Id && pf.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.MOC
                                          //           select pf).FirstOrDefault()
                                          let Reviewers = (from pfw in _projectFileWorkflowRepository.GetAll()
                                                           where o.Id == o4.Id
                                                           select pfw.UserId).ToList()

                                          select new GetManagementOfChangeForViewDto()
                                          {
                                              ManagementOfChange = new ManagementOfChangeDto
                                              {

                                                  ChangeSource = o.ChangeSource,
                                                  Description = o.Description,
                                                  IsRisk = o.IsRisk,
                                                  ModuleId = o.ModuleId,
                                                  ModuleName = o.ModuleName,
                                                  RecordId = o.RecordId,
                                                  IsApproved = o.IsApproved,
                                                  Signature = o.Signature,
                                                  ImplementationDate = o.ImplementationDate,
                                                  ImplementeeSignature = o.ImplementeeSignature,
                                                  AutoCode = o.AutoCode,
                                                  MitigationAction = o.MitigationAction,
                                                  IsCustomer = o.IsCustomer,
                                                  CustomerEmails = o.CustomerEmails,
                                                  IsDocumentModified = o.IsDocumentModified,
                                                  IsPersonnelTrained = o.IsPersonnelTrained,
                                                  IsCustomerNotified = o.IsCustomerNotified,
                                                  Id = o.Id,
                                              },
                                              ReviewerIds = Reviewers,
                                              TypeOfChangeTitle = o3.Title.ToString(),
                                              ProjectFileId = o4.Id,
                                              CreationTime = o4.CreationTime,
                                              CreatorUserId = o4.CreatorUserId

                                              //  ProjectFile = ObjectMapper.Map<ProjectFileDto>(Projectfile),
                                          };

                var totalCount = await filteredManagementOfChanges.CountAsync();

                return new PagedResultDto<GetManagementOfChangeForViewDto>(
                    totalCount,
                    await managementOfChanges.Distinct().ToListAsync()
                );
            
        }


        public async Task<GetProjectFileForViewDto> GetProjectFileForView(int id)
        {
           
                var projectFile = _projectFileRepository.GetAll() //|| (c.ActiveFile==false && c.Id == id && c.IsApproved == false && c.ApprovalDate != null)
                    .Include(c => c.ProjectFileWorkflows).ThenInclude(c => c.UserFk).Where(c => (c.ActiveFile == true && c.Id == id) || (c.ActiveFile == true && c.ParentId == id && c.IsApproved == true && c.ApprovalDate != null) || (c.ActiveFile == true && c.ParentId == id && c.IsApproved == false && c.ApprovalDate == null)).FirstOrDefault() ?? _projectFileRepository.GetAll()
                    .Include(c => c.ProjectFileWorkflows).ThenInclude(c => c.UserFk).Where(c => c.Id == id).FirstOrDefault();

                var output = new GetProjectFileForViewDto { ProjectFile = ObjectMapper.Map<ProjectFileDto>(projectFile), ProjectFiles = ObjectMapper.Map<List<ProjectFileDto>>(_projectFileRepository.GetAll().Where(c => c.Id != projectFile.Id && c.RecordId ==  projectFile.RecordId && c.ModuleId == projectFile.ModuleId).Include(c => c.ProjectFileWorkflows).ThenInclude(c => c.UserFk).ToList()) };
                if (output.ProjectFile.ProjectId != null)
                {
                    var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)projectFile.ProjectId);
                    output.ProjectName = _lookupProject?.Name?.ToString();
                }
                //if (output.ProjectFile.RecordId != null /*&& output.ProjectFile.ModuleId== (int?)GRC.Status.ModuleStatusNames.ChatModuleName.MOC*/)
                //{
                //    var _moc = await _managementOfChangeRepository.FirstOrDefaultAsync(c=>c.RecordId==projectFile.RecordId);
                //    if(_moc!=null)
                //    output.MOC = ObjectMapper.Map<ManagementOfChangeDto>(_moc);
                //}

                if (output.ProjectFile.RecordId != null && output.ProjectFile.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.MOC)
                {
                    var _moc = await _managementOfChangeRepository.FirstOrDefaultAsync((int)output.ProjectFile.RecordId);
                    output.AutoCode = _moc?.AutoCode?.ToString();
                }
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
                    Expanded = true,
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
                            Expanded = true,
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

        public async Task CreateOrEdit(CreateOrEditProjectFileDto input)
        {
            if (input.Id == null)
            {
            //    await Create(input);
            }
            else
            {
            //    await Update(input);
            }
        }

        public async Task<GetProjectFileForEditOutput> GetProjectFileForEdit(EntityDto input)
        {
          
                var projectFile = _projectFileRepository.GetAll()
                             .Include(c => c.ProjectFileWorkflows).ThenInclude(c => c.UserFk).Where(c => c.Id == input.Id).FirstOrDefault();
                var output = new GetProjectFileForEditOutput { ProjectFile = ObjectMapper.Map<CreateProjectFileDto>(projectFile) };
                var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)projectFile.ProjectId);
                output.ProjectName = _lookupProject?.Name?.ToString();
            if(output.ProjectFile.Bytes.Length==0)
            {
                var container = await _blobMethods.SetUpContainer();

                output.ProjectFile.Bytes = await _blobMethods.DownloadToByteArray(container, "DocumentManagement/" + projectFile.RecordId + "/", projectFile.FileName + projectFile.FileExtension);

            }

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

            // Load workflow definition if FlowType = 3 (Custom Workflow)
            if (projectFile.FlowType == 3)
            {
                output.WorkflowDefinition = await GetWorkflowDefinition(input.Id);
                output.CanEditWorkflow = await CanEditWorkflow(input.Id);
            }
            else
            {
                output.CanEditWorkflow = true; // Other workflow types can be edited
            }

            return output;
            
        }

        public async Task Create(CreateProjectFileDto input)
        {
             var projectFile = ObjectMapper.Map<ProjectFile>(input);


                if (AbpSession.TenantId != null)
                {
                    projectFile.TenantId = (int?)AbpSession.TenantId;
                }


                var Id = await _projectFileRepository.InsertAndGetIdAsync(projectFile);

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
                                             where u.UserId == itm && u.ProjectFileId == input.Id
                                             select u).FirstOrDefault();
                            if (checkUser == null)
                            {
                                var user = await UserManager.GetUserByIdAsync(itm);

                                //await _userEmailer.(
                                ProjectFileWorkflow Reviewer = new ProjectFileWorkflow();
                                Reviewer.ProjectFileId = Id;
                                Reviewer.UserId = itm;
                                Reviewer.CreatorUserId = AbpSession.UserId;
                                Reviewer.ActivateFlow = true;

                                if (AbpSession.TenantId != null)
                                {
                                    Reviewer.TenantId = (int?)AbpSession.TenantId;
                                }
                                await _projectFileWorkflowRepository.InsertAsync(Reviewer);
                            //    await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), projectFile.FileName + " need your approval", NotificationSeverity.Info);

                                //MailMessage mail = new MailMessage
                                //{
                                //    Subject = "File that need your approval",
                                //    Body = "hello",//mailMessage.ToString(),
                                //    IsBodyHtml = true,
                                //    To = { user.EmailAddress },
                                //    From = new MailAddress(usermain.EmailAddress)
                                //};
                                //await _emailSender.SendAsync(mail);
                                var receiver = new UserIdentifier((int?)AbpSession.TenantId, itm);
                                var sender = new UserIdentifier(AbpSession.TenantId, AbpSession.UserId.Value);
                            await BackgroundJobManager.EnqueueAsync<DocumentNotificationJob, TaskNotificationJobArgs>(new TaskNotificationJobArgs
                            {
                                TenantId = (int?)AbpSession.TenantId,
                                DocumentApproval = input,
                                NotificationType=2,
                                UserId = itm,
                                SenderId = AbpSession.UserId
                            });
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
                                             where u.UserId == itm && u.ProjectFileId == input.Id
                                             select u).FirstOrDefault();
                            if (checkUser == null)
                            {
                                if (i == 1)
                                {
                                    var user = await UserManager.GetUserByIdAsync(itm);

                                    //await _userEmailer.(
                                    ProjectFileWorkflow Reviewer = new ProjectFileWorkflow();
                                    Reviewer.ProjectFileId = Id;
                                    Reviewer.UserId = itm;
                                    Reviewer.ActivateFlow = true;
                                    Reviewer.CreatorUserId = AbpSession.UserId;
                                    if (AbpSession.TenantId != null)
                                    {
                                        Reviewer.TenantId = (int?)AbpSession.TenantId;
                                    }
                                    await _projectFileWorkflowRepository.InsertAsync(Reviewer);
                                //    await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), projectFile.FileName + " need your approval", NotificationSeverity.Info);

                                await BackgroundJobManager.EnqueueAsync<DocumentNotificationJob, TaskNotificationJobArgs>(new TaskNotificationJobArgs
                                {
                                    TenantId = (int?)AbpSession.TenantId,
                                    DocumentApproval = input,
                                    NotificationType = 2,
                                    UserId = itm,
                                    SenderId = AbpSession.UserId
                                });
                                //MailMessage mail = new MailMessage
                                //{
                                //    Subject = "File that need my approval",
                                //    Body = "hello",//mailMessage.ToString(),
                                //    IsBodyHtml = true,
                                //    To = { user.EmailAddress },
                                //    From = new MailAddress(usermain.EmailAddress)
                                //};
                                //await _emailSender.SendAsync(mail);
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
                                else
                                {

                                    //await _userEmailer.(
                                    ProjectFileWorkflow Reviewer = new ProjectFileWorkflow();
                                    Reviewer.ProjectFileId = Id;
                                    Reviewer.UserId = itm;
                                    Reviewer.ActivateFlow = false;
                                    Reviewer.CreatorUserId = AbpSession.UserId;
                                    if (AbpSession.TenantId != null)
                                    {
                                        Reviewer.TenantId = (int?)AbpSession.TenantId;
                                    }
                                    await _projectFileWorkflowRepository.InsertAsync(Reviewer);
                                }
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
            

        }

        public async Task<int> Update(EditProjectFileDto input)
        {
           
                var projectFile = await _projectFileRepository.FirstOrDefaultAsync((int)input.Id);
                if (input.ResolutionStatus == 4)
                {
                    input.ResolutionStatus = 1;
                }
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
                                             where u.UserId == itm && u.ProjectFileId == input.Id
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

                            await BackgroundJobManager.EnqueueAsync<DocumentNotificationJob, TaskNotificationJobArgs>(new TaskNotificationJobArgs
                            {
                                TenantId = (int?)AbpSession.TenantId,
                                Approval = input,
                                NotificationType = 2,
                                UserId = itm,
                                SenderId = AbpSession.UserId
                            });
                            //await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), projectFile.FileName + " need your approval", NotificationSeverity.Info);

                            //MailMessage mail = new MailMessage
                            //{
                            //    Subject = "File that need your approval",
                            //    Body = "hello",//mailMessage.ToString(),
                            //    IsBodyHtml = true,
                            //    To = { user.EmailAddress },
                            //    From = new MailAddress(usermain.EmailAddress)
                            //};
                            //await _emailSender.SendAsync(mail);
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
                          new ApprovalDetails { Message = projectFile.FileName + " need your approval", UserId = itm }
                          );
                                }
                            }
                        }
                    }
                    else if (input.FlowType == 2)  // Serial workflow
                    {
                        int i = 1;
                    var allApprovers = _projectFileWorkflowRepository.GetAll().Where(u => u.ProjectFileId == input.Id).ToList();
                        foreach (var itm in input.Approvers)
                        {
                            var checkUser = (from u in _projectFileWorkflowRepository.GetAll()
                                             where u.UserId == itm && u.ProjectFileId == input.Id
                                             select u).FirstOrDefault();
                            if (checkUser == null)
                            {
                                if (i == 1 && allApprovers.Count == 0)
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
                                await BackgroundJobManager.EnqueueAsync<DocumentNotificationJob, TaskNotificationJobArgs>(new TaskNotificationJobArgs
                                {
                                    TenantId = (int?)AbpSession.TenantId,
                                    Approval = input,
                                    NotificationType = 2,
                                    UserId = itm,
                                    SenderId = AbpSession.UserId
                                });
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
                            }

                            i++;
                        }
                    }
                    else if (input.FlowType == 3)  // Custom workflow
                    {
                        // Delete existing workflow steps if any (for update scenarios)
                        var existingWorkflows = await _projectFileWorkflowRepository.GetAllListAsync(
                            w => w.ProjectFileId == input.Id
                        );
                        foreach (var workflow in existingWorkflows)
                        {
                            await _projectFileWorkflowRepository.DeleteAsync(workflow);
                        }

                        // Create custom workflow from definition
                        if (input.WorkflowDefinition != null)
                        {
                            await CreateCustomWorkflow(new CreateCustomWorkflowInput
                            {
                                ProjectFileId = input.Id.Value,
                                Definition = input.WorkflowDefinition
                            });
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


        public async Task  Review(EntityDto input)
        {

            var projectFileWorkflow = await _projectFileWorkflowRepository.FirstOrDefaultAsync((int)input.Id);
          
            var usermain = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);
            var user = await UserManager.GetUserByIdAsync(projectFileWorkflow.UserId.Value);
             projectFileWorkflow.Status = null;
            await _projectFileWorkflowRepository.UpdateAsync(projectFileWorkflow);
            var projectFile = await _projectFileRepository.FirstOrDefaultAsync((int)projectFileWorkflow.ProjectFileId);

          //  await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), projectFile.FileName + " need your approval", NotificationSeverity.Info);
            await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), new LocalizableString("{0}needyourapproval", GRCConsts.LocalizationSourceName), new Dictionary<string, object> { { "0", projectFile.FileName } }, Abp.Notifications.NotificationSeverity.Info);

            MailMessage mail = new MailMessage
                            {
                                Subject = "File that need your approval",
                                Body = "hello",//mailMessage.ToString(),
                                IsBodyHtml = true,
                                To = { user.EmailAddress },
                                From = new MailAddress(usermain.EmailAddress)
                            };
                            await _emailSender.SendAsync(mail);
                            var receiver = new UserIdentifier((int?)AbpSession.TenantId, user.Id);
                            var sender = new UserIdentifier(AbpSession.TenantId, AbpSession.UserId.Value);

                            var clients = _onlineClientManager.GetAllByUserId(receiver);
                            if (clients.Any())
                            {
                                await _chatCommunicator.UpdateApproverCount(clients, new ApprovalDetails { Message = projectFile.FileName + " need your approval", UserId = user.Id });
                            }
                            else
                            {
                                await _chatCommunicator.UpdateApproverCount(
                       _onlineClientManager.GetAllByUserId(sender),
                       new ApprovalDetails { Message = projectFile.FileName + " need your approval", UserId = user.Id }
                       );
                                await _chatCommunicator.UpdateApproverCount(
                      _onlineClientManager.GetAllByUserId(receiver),
                      new ApprovalDetails { Message = projectFile.FileName + " need your approval", UserId = user.Id }
                      );
                            }
              

        }

        public async Task<string> GetUri()
        {
            var container = await _blobMethods.SetUpContainer();
            var tenant = await TenantManager.FindByIdAsync((int)AbpSession.TenantId);

            var URI = await _blobMethods.GetUri(tenant.TenancyName.ToLower(), container);
            return URI;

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
                projectFile.ActiveFile = true;

                await _projectFileRepository.UpdateAsync(projectFile);

            var ProjectFiles = _projectFileRepository.GetAll().Where(c => c.Id != projectFile.Id && c.RecordId == projectFile.RecordId && c.ModuleId == projectFile.ModuleId).Include(c => c.ProjectFileWorkflows).ThenInclude(c => c.UserFk).ToList();
                foreach (var itm in ProjectFiles)
                {
                    var data = await _projectFileRepository.GetAsync(itm.Id);

                    data.ActiveFile = false;

                    await _projectFileRepository.UpdateAsync(data);
                }
                var output = new GetProjectFileForViewDto { ProjectFile = ObjectMapper.Map<ProjectFileDto>(projectFile), ProjectFiles = ObjectMapper.Map<List<ProjectFileDto>>(ProjectFiles) };
                var _lookupProject = await _lookup_projectRepository.FirstOrDefaultAsync((int)projectFile.ProjectId);
                output.ProjectName = _lookupProject?.Name?.ToString();

                return output;
            
        }

        public async Task CurrentFile(CurrentProjectFileDto input)
        {
           

                var projectFile = await _projectFileRepository.FirstOrDefaultAsync((int)input.Id);
                ObjectMapper.Map(input, projectFile);
            
        }

        public async Task<ProjectFileDto> LoadFileQuiz(int Id)
        {


            var projectFile = ObjectMapper.Map<ProjectFileDto>(await _projectFileRepository.FirstOrDefaultAsync(Id));
            return projectFile;

        }

        public async Task SaveFileQuiz(int Id,string quiz)
        {


            var projectFile = await _projectFileRepository.FirstOrDefaultAsync((int)Id);
            projectFile.Quiz = quiz;
          await  _projectFileRepository.UpdateAsync(projectFile);

        }



        public async Task Delete(EntityDto input)
        {

            var container = await _blobMethods.SetUpContainer();

            var projectFile = await _projectFileRepository.FirstOrDefaultAsync((int)input.Id);
            if (projectFile.ResolutionStatus != 2)
                {
                await _blobMethods.DeleteBlob(container, "DocumentManagement/" + projectFile.RecordId + "/", projectFile.FileName + projectFile.FileExtension);

                await _projectFileWorkflowRepository.DeleteAsync(c => c.ProjectFileId == input.Id);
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

        public async Task<bool> DeleteWorkflow(EntityDto input)
        {
         
                var projectFile = _projectFileRepository.GetAll()
                  .Include(c => c.ProjectFileWorkflows).ThenInclude(c => c.UserFk).Where(c => c.Id == input.Id).FirstOrDefault();
                if (projectFile.ProjectFileWorkflows.All(c => c.Status == null))
                {
                    await _projectFileWorkflowRepository.DeleteAsync(c => c.ProjectFileId == input.Id);
                    projectFile.Resolution = null;
                    projectFile.ResolutionStatus = 4;
                    projectFile.IsApproval = false;
                    projectFile.FlowType = null;
                    projectFile.MoveAfter = false;
                    projectFile.MoveAfterId = null;
                    projectFile.MoveAfterName = null;
                    await _projectFileRepository.UpdateAsync(projectFile);
                    var usermain = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);

                foreach (var itm in projectFile.ProjectFileWorkflows)
                {
                    if (itm.Status == null && itm.ActivateFlow == true)
                    {
                        var user = await UserManager.GetUserByIdAsync((long)itm.UserId);

                    //    await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), projectFile.FileName + "is removed from your approvals", NotificationSeverity.Info);
                        await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), new LocalizableString("{0}isremovedfromyourapprovals", GRCConsts.LocalizationSourceName), new Dictionary<string, object> { { "0", projectFile.FileName } }, Abp.Notifications.NotificationSeverity.Info);

                        MailMessage mail = new MailMessage
                        {
                            Subject = "You are removed from your approval",
                            Body = "hello",//mailMessage.ToString(),
                            IsBodyHtml = true,
                            To = { user.EmailAddress },
                            From = new MailAddress(usermain.EmailAddress)
                        };
                        await _emailSender.SendAsync(mail);
                        var receiver = new UserIdentifier((int?)AbpSession.TenantId, (int)itm.UserId);
                        var sender = new UserIdentifier(AbpSession.TenantId, AbpSession.UserId.Value);

                        var clients = _onlineClientManager.GetAllByUserId(receiver);
                        if (clients.Any())
                        {
                            await _chatCommunicator.UpdateApproverCount(clients, new ApprovalDetails { Message = projectFile.FileName + " is removed from your approval", UserId = (int)itm.UserId });
                        }
                        else
                        {
                            await _chatCommunicator.UpdateApproverCount(
                   _onlineClientManager.GetAllByUserId(sender),
                   new ApprovalDetails { Message = projectFile.FileName + " is removed from your approvals", UserId = (int)itm.UserId }
                   );
                            await _chatCommunicator.UpdateApproverCount(
                  _onlineClientManager.GetAllByUserId(receiver),
                  new ApprovalDetails { Message = projectFile.FileName + " is removed from your approvals", UserId = (int)itm.UserId }
                  );
                        }
                    }
                }

                    return true;
                }
                else
                {
                    return false;
                }
            
        }


        //public async Task<FileDto> GetProjectFilesToExcel(GetAllProjectFilesForExcelInput input)
        //{

        //    var filteredProjectFiles = _projectFileRepository.GetAll()
        //                //    .Include(e => e.ProjectFk)
        //                //  .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.FilePath.Contains(input.Filter) || e.FileExtension.Contains(input.Filter) || e.FileName.Contains(input.Filter) || e.FileSize.Contains(input.Filter))
        //                //  .WhereIf(input.MinBytesFilter != null, e => e.Bytes >= input.MinBytesFilter)
        //                //  .WhereIf(input.MaxBytesFilter != null, e => e.Bytes <= input.MaxBytesFilter)
        //                //  .WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter), e => e.FilePath == input.FilePathFilter)
        //                .WhereIf(!string.IsNullOrWhiteSpace(input.FileExtensionFilter), e => e.FileExtension == input.FileExtensionFilter)
        //                .WhereIf(!string.IsNullOrWhiteSpace(input.FileNameFilter), e => e.FileName == input.FileNameFilter);
        //              //  .WhereIf(!string.IsNullOrWhiteSpace(input.FileSizeFilter), e => e.FileSize == input.FileSizeFilter)
        //              //  .WhereIf(!string.IsNullOrWhiteSpace(input.ProjectNameFilter), e => e.ProjectFk != null && e.ProjectFk.Name == input.ProjectNameFilter);

        //    var query = (from o in filteredProjectFiles
        //                 join o1 in _lookup_projectRepository.GetAll() on o.RecordId equals o1.Id into j1
        //                 from s1 in j1.DefaultIfEmpty()

        //                 select new GetProjectFileForViewDto()
        //                 {
        //                     ProjectFile = new ProjectFileDto
        //                     {
        //                         Bytes = o.Bytes,
        //                       //  FilePath = o.FilePath,
        //                         FileExtension = o.FileExtension,
        //                         FileName = o.FileName,
        //                      //   FileSize = o.FileSize,
        //                         Id = o.Id
        //                     },
        //                     ProjectName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
        //                 });


        //    var projectFileListDtos = await query.ToListAsync();

        //    return _projectFilesExcelExporter.ExportToFile(projectFileListDtos);
        //}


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

        #region Custom Workflow Methods (FlowType = 3)

        /// <summary>
        /// Create Custom Workflow from WorkflowDefinition (FlowType = 3)
        /// Maintains backward compatibility with existing Serial (FlowType=2) and Parallel (FlowType=1) workflows
        /// </summary>
        public async Task CreateCustomWorkflow(CreateCustomWorkflowInput input)
        {
            if (input == null || input.Definition == null || input.Definition.Stages == null || !input.Definition.Stages.Any())
            {
                throw new UserFriendlyException(L("PleaseDefineAtLeastOneWorkflowStage"));
            }

            var projectFileId = input.ProjectFileId;
            var definition = input.Definition;

            foreach (var stage in definition.Stages.OrderBy(s => s.StageNumber))
            {
                foreach (var step in stage.Steps.OrderBy(s => s.StepOrder))
                {
                    var workflow = new ProjectFileWorkflow
                    {
                        ProjectFileId = projectFileId,
                        UserId = step.UserId,
                        CreatorUserId = AbpSession.UserId,
                        TenantId = AbpSession.TenantId,

                        // Custom Workflow Fields
                        StageNumber = stage.StageNumber,
                        StageName = stage.StageName,
                        StepOrder = step.StepOrder,
                        IsParallelStep = stage.IsParallelStage,
                        WorkflowStepType = definition.WorkflowType,

                        // Only activate Stage 1 initially
                        ActivateFlow = (stage.StageNumber == 1),

                        Status = null  // Pending
                    };

                    await _projectFileWorkflowRepository.InsertAsync(workflow);

                    // Send notification only to Stage 1 users
                    if (stage.StageNumber == 1)
                    {
                        // Get the project file to create approval DTO for notification
                        var projectFile = await _projectFileRepository.FirstOrDefaultAsync(projectFileId);
                        var approvalDto = ObjectMapper.Map<EditProjectFileDto>(projectFile);
                        await SendWorkflowNotificationAsync(workflow, projectFileId, approvalDto);
                    }
                }
            }
        }

        /// <summary>
        /// Process Custom Workflow Step (Approve/Reject)
        /// </summary>
        public async Task ProcessCustomWorkflowStep(ProcessCustomWorkflowStepInput input)
        {
            var workflow = await _projectFileWorkflowRepository.GetAsync(input.WorkflowId);

            if (workflow.UserId != AbpSession.UserId)
            {
                throw new UserFriendlyException(L("YouAreNotAuthorizedToPerformThisAction"));
            }

            if (!workflow.ActivateFlow)
            {
                throw new UserFriendlyException(L("ThisWorkflowStepIsNotActiveYet"));
            }

            // Update current step
            workflow.Status = input.Status;  // 1=Approved, 2=Rejected
            workflow.Comment = input.Comments;

            await _projectFileWorkflowRepository.UpdateAsync(workflow);

            // Check if stage is complete and activate next
            await CheckAndActivateNextStageAsync(workflow.ProjectFileId.Value, workflow.StageNumber.Value, input.Status);
        }

        /// <summary>
        /// Acknowledge Document (for Acknowledgement workflow type)
        /// </summary>
        public async Task AcknowledgeDocument(AcknowledgeDocumentInput input)
        {
            var workflow = await _projectFileWorkflowRepository.GetAsync(input.WorkflowId);

            if (workflow.UserId != AbpSession.UserId)
            {
                throw new UserFriendlyException(L("YouAreNotAuthorizedToAcknowledge"));
            }

            workflow.IsAcknowledged = true;
            workflow.AcknowledgedDate = DateTime.Now;
            workflow.Status = 1; // Completed

            await _projectFileWorkflowRepository.UpdateAsync(workflow);

            // Activate next stage if this was custom workflow
            if (workflow.StageNumber.HasValue)
            {
                await CheckAndActivateNextStageAsync(workflow.ProjectFileId.Value, workflow.StageNumber.Value, 1);
            }
        }

        /// <summary>
        /// Review Document (for Review workflow type)
        /// </summary>
        public async Task ReviewDocument(ReviewDocumentInput input)
        {
            var workflow = await _projectFileWorkflowRepository.GetAsync(input.WorkflowId);

            if (workflow.UserId != AbpSession.UserId)
            {
                throw new UserFriendlyException(L("YouAreNotAuthorizedToReview"));
            }

            workflow.IsReviewed = true;
            workflow.ReviewedDate = DateTime.Now;
            workflow.Comment = input.Comments;
            workflow.Status = 1; // Completed

            await _projectFileWorkflowRepository.UpdateAsync(workflow);

            if (workflow.StageNumber.HasValue)
            {
                await CheckAndActivateNextStageAsync(workflow.ProjectFileId.Value, workflow.StageNumber.Value, 1);
            }
        }

        /// <summary>
        /// Sign Document (for eSign workflow type)
        /// </summary>
        public async Task SignDocument(SignDocumentInput input)
        {
            var workflow = await _projectFileWorkflowRepository.GetAsync(input.WorkflowId);

            if (workflow.UserId != AbpSession.UserId)
            {
                throw new UserFriendlyException(L("YouAreNotAuthorizedToSign"));
            }

            workflow.IsSigned = true;
            workflow.SignedDate = DateTime.Now;
            workflow.SignatureData = input.SignatureData; // Base64 signature
            workflow.Status = 1; // Completed

            await _projectFileWorkflowRepository.UpdateAsync(workflow);

            if (workflow.StageNumber.HasValue)
            {
                await CheckAndActivateNextStageAsync(workflow.ProjectFileId.Value, workflow.StageNumber.Value, 1);
            }
        }

        /// <summary>
        /// Check if current stage is complete and activate next stage
        /// </summary>
        private async Task CheckAndActivateNextStageAsync(int projectFileId, int currentStageNumber, int lastStatus)
        {
            var currentStageSteps = await _projectFileWorkflowRepository.GetAllListAsync(
                w => w.ProjectFileId == projectFileId &&
                     w.StageNumber == currentStageNumber &&
                     w.ActivateFlow == true
            );

            // Check if all steps in current stage are complete
            bool allStepsComplete = currentStageSteps.All(w => w.Status.HasValue);

            if (!allStepsComplete)
                return;  // Wait for other steps in this stage

            // Check if any step was rejected
            bool anyRejected = currentStageSteps.Any(w => w.Status == 2);

            if (anyRejected)
            {
                await HandleWorkflowRejectionAsync(projectFileId, currentStageNumber);
                return;
            }

            // All approved - activate next stage
            await ActivateNextStageAsync(projectFileId, currentStageNumber);
        }

        /// <summary>
        /// Activate next stage in custom workflow
        /// </summary>
        private async Task ActivateNextStageAsync(int projectFileId, int currentStageNumber)
        {
            var projectFile = await _projectFileRepository.GetAsync(projectFileId);

            // Get all workflow steps for next stage
            var nextStageSteps = await _projectFileWorkflowRepository.GetAllListAsync(
                w => w.ProjectFileId == projectFileId &&
                     w.StageNumber == currentStageNumber + 1
            );

            if (nextStageSteps.Count == 0)
            {
                // No more stages - workflow complete
                projectFile.ResolutionStatus = 2; // Approved
                projectFile.ApprovalDate = DateTime.Now;
                await _projectFileRepository.UpdateAsync(projectFile);

                // Send completion notification
                await SendWorkflowCompletionNotificationAsync(projectFileId);
                return;
            }

            // Activate next stage steps
            foreach (var step in nextStageSteps)
            {
                step.ActivateFlow = true;
                await _projectFileWorkflowRepository.UpdateAsync(step);

                // Build approval DTO from projectFile for notification
                var approvalDto = ObjectMapper.Map<EditProjectFileDto>(projectFile);

                // Send notification
                await SendWorkflowNotificationAsync(step, projectFileId, approvalDto);
            }
        }

        /// <summary>
        /// Handle workflow rejection
        /// </summary>
        private async Task HandleWorkflowRejectionAsync(int projectFileId, int stageNumber)
        {
            var projectFile = await _projectFileRepository.GetAsync(projectFileId);

            projectFile.ResolutionStatus = 3; // Rejected
            projectFile.Resolution = $"Rejected at Stage {stageNumber}";

            await _projectFileRepository.UpdateAsync(projectFile);

            // Send rejection notification
            await SendWorkflowRejectionNotificationAsync(projectFileId, stageNumber);
        }

        /// <summary>
        /// Send workflow notification to user
        /// </summary>
        private async Task SendWorkflowNotificationAsync(ProjectFileWorkflow workflow, int projectFileId, EditProjectFileDto approvalDto = null)
        {
            var projectFile = await _projectFileRepository.GetAsync(projectFileId);
            var user = await UserManager.GetUserByIdAsync(workflow.UserId.Value);

            // Send background job notification
            await BackgroundJobManager.EnqueueAsync<DocumentNotificationJob, TaskNotificationJobArgs>(
                new TaskNotificationJobArgs
                {
                    TenantId = AbpSession.TenantId,
                    Approval = approvalDto,  // Add approval DTO for custom workflows
                    NotificationType = 2,
                    UserId = workflow.UserId.Value,
                    SenderId = AbpSession.UserId
                });

            // Send real-time notification
            var receiver = new UserIdentifier(AbpSession.TenantId, workflow.UserId.Value);
            var clients = _onlineClientManager.GetAllByUserId(receiver);

            if (clients.Any())
            {
                await _chatCommunicator.UpdateApproverCount(
                    clients,
                    new ApprovalDetails
                    {
                        Message = projectFile.DocumentName + " needs your approval",
                        UserId = workflow.UserId.Value
                    });
            }
        }

        /// <summary>
        /// Send workflow completion notification
        /// </summary>
        private async Task SendWorkflowCompletionNotificationAsync(int projectFileId)
        {
            var projectFile = await _projectFileRepository.GetAsync(projectFileId);

            // Notify creator
            if (projectFile.CreatorUserId.HasValue)
            {
                var receiver = new UserIdentifier(AbpSession.TenantId, projectFile.CreatorUserId.Value);
                var clients = _onlineClientManager.GetAllByUserId(receiver);

                if (clients.Any())
                {
                    await _chatCommunicator.UpdateApproverCount(
                        clients,
                        new ApprovalDetails
                        {
                            Message = projectFile.DocumentName + " has been approved",
                            UserId = projectFile.CreatorUserId.Value
                        });
                }
            }
        }

        /// <summary>
        /// Send workflow rejection notification
        /// </summary>
        private async Task SendWorkflowRejectionNotificationAsync(int projectFileId, int stageNumber)
        {
            var projectFile = await _projectFileRepository.GetAsync(projectFileId);

            // Notify creator
            if (projectFile.CreatorUserId.HasValue)
            {
                var receiver = new UserIdentifier(AbpSession.TenantId, projectFile.CreatorUserId.Value);
                var clients = _onlineClientManager.GetAllByUserId(receiver);

                if (clients.Any())
                {
                    await _chatCommunicator.UpdateApproverCount(
                        clients,
                        new ApprovalDetails
                        {
                            Message = projectFile.DocumentName + $" was rejected at Stage {stageNumber}",
                            UserId = projectFile.CreatorUserId.Value
                        });
                }
            }
        }

        /// <summary>
        /// Reconstruct WorkflowDefinition from database records for display in edit mode
        /// Uses LINQ query to avoid loading unnecessary navigation properties
        /// </summary>
        public async Task<WorkflowDefinitionDto> GetWorkflowDefinition(int projectFileId)
        {
            // Query with explicit joins to get only needed data (no navigation properties)
            var workflows = await (
                from pfw in _projectFileWorkflowRepository.GetAll()
                join u in _lookup_userRepository.GetAll() on pfw.UserId equals u.Id
                join pf in _projectFileRepository.GetAll() on pfw.ProjectFileId equals pf.Id
                where pfw.ProjectFileId == projectFileId
                select new
                {
                    pfw.Id,
                    pfw.UserId,
                    UserName = u.Name + " " + u.Surname,
                    pfw.StageNumber,
                    pfw.StageName,
                    pfw.StepOrder,
                    pfw.IsParallelStep,
                    pfw.WorkflowStepType,
                    pfw.Status,
                    FlowType = pf.FlowType  // FlowType is from ProjectFile, not ProjectFileWorkflow
                }
            ).ToListAsync();

            if (!workflows.Any())
            {
                return null;
            }

            var firstWorkflow = workflows.First();

            // Determine FlowType
            int flowType;
            if (firstWorkflow.StageNumber.HasValue)
            {
                flowType = 3; // Custom workflow (has stages)
            }
            else if (firstWorkflow.FlowType == 1)
            {
                flowType = 1; // Parallel
            }
            else if (firstWorkflow.FlowType == 2)
            {
                flowType = 2; // Serial
            }
            else
            {
                flowType = firstWorkflow.FlowType ?? 1; // Default to Parallel
            }

            var definition = new WorkflowDefinitionDto
            {
                FlowType = flowType,
                WorkflowType = firstWorkflow.WorkflowStepType ?? 1, // Default to Approval
                Stages = new List<WorkflowStageDto>()
            };

            if (flowType == 3)
            {
                // Custom workflow - group by stages
                var stageGroups = workflows
                    .Where(w => w.StageNumber.HasValue)
                    .GroupBy(w => w.StageNumber.Value)
                    .OrderBy(g => g.Key);

                foreach (var stageGroup in stageGroups)
                {
                    var firstInStage = stageGroup.First();
                    var stage = new WorkflowStageDto
                    {
                        StageNumber = stageGroup.Key,
                        StageName = firstInStage.StageName ?? $"Stage {stageGroup.Key}",
                        IsParallelStage = firstInStage.IsParallelStep,
                        Steps = new List<WorkflowStepDto>()
                    };

                    foreach (var workflow in stageGroup.OrderBy(w => w.StepOrder))
                    {
                        stage.Steps.Add(new WorkflowStepDto
                        {
                            UserId = workflow.UserId ?? 0,
                            UserName = workflow.UserName,
                            StepOrder = workflow.StepOrder ?? 0,
                            Status = workflow.Status
                        });
                    }

                    definition.Stages.Add(stage);
                }
            }
            else
            {
                // Parallel (FlowType 1) or Serial (FlowType 2) - single stage with all users
                var stage = new WorkflowStageDto
                {
                    StageNumber = 1,
                    StageName = flowType == 1 ? "Parallel Approval" : "Serial Approval",
                    IsParallelStage = flowType == 1, // Parallel if FlowType 1
                    Steps = new List<WorkflowStepDto>()
                };

                foreach (var workflow in workflows.OrderBy(w => w.StepOrder ?? w.Id))
                {
                    stage.Steps.Add(new WorkflowStepDto
                    {
                        UserId = workflow.UserId ?? 0,
                        UserName = workflow.UserName,
                        StepOrder = workflow.StepOrder ?? 0,
                        Status = workflow.Status
                    });
                }

                definition.Stages.Add(stage);
            }

            return definition;
        }

        /// <summary>
        /// Check if workflow can be edited (only if no actions taken yet)
        /// </summary>
        public async Task<bool> CanEditWorkflow(int projectFileId)
        {
            // Query only the Status field to check if any actions taken
            var hasActions = await _projectFileWorkflowRepository.GetAll()
                .Where(w => w.ProjectFileId == projectFileId && w.Status.HasValue)
                .AnyAsync();

            // Can edit if no actions have been taken yet
            return !hasActions;
        }

        #endregion

        #region ViewProjectFileModal Methods

        /// <summary>
        /// Update editable fields from ViewProjectFileModal
        /// Only updates Notes, Version, and DueDate
        /// </summary>
        public async Task UpdateViewModalData(UpdateViewModalDataInput input)
        {
            var projectFile = await _projectFileRepository.GetAsync(input.Id);

            // Only update editable fields
            projectFile.Notes = input.Notes;
            projectFile.Version = input.Version;
            projectFile.DueDate = input.DueDate;

            await _projectFileRepository.UpdateAsync(projectFile);
        }

        /// <summary>
        /// Get complete activity history for a ProjectFile
        /// Combines: Entity Changes, Workflow Actions, and Reminders
        /// Uses ASP.NET Zero's built-in audit logging system
        /// </summary>
        public async Task<List<ActivityHistoryDto>> GetProjectFileActivityHistory(int projectFileId)
        {
            var activities = new List<ActivityHistoryDto>();

            // 1. Entity Changes (Created, Updated, Deleted) from ABP Audit System
            var entityChanges = await (
                from ec in _entityChangeRepository.GetAll()
                join ecs in _entityChangeSetRepository.GetAll() on ec.EntityChangeSetId equals ecs.Id
                join u in _lookup_userRepository.GetAll() on ecs.UserId equals u.Id
                where ec.EntityTypeFullName == "GRC.WorkManagement.ProjectFile"
                      && ec.EntityId == projectFileId.ToString()
                select new
                {
                    ActivityDate = ec.ChangeTime,
                    UserId = ecs.UserId,
                    UserName = u.Name + " " + u.Surname,
                    ChangeType = ec.ChangeType,
                    EntityChangeId = ec.Id
                }
            ).ToListAsync();

            // Process entity changes
            foreach (var change in entityChanges)
            {
                // Get property changes for this entity change
                var propertyChanges = await _entityPropertyChangeRepository.GetAll()
                    .Where(epc => epc.EntityChangeId == change.EntityChangeId)
                    .ToListAsync();

                // Whitelist: Only show business-relevant fields that users care about
                var relevantFields = new[]
                {
                    // Document identification
                    "DocumentName", "DocumentNo", "Title", "Description", "Notes",

                    // Document metadata
                    "Version", "DueDate", "EffectiveDate", "ExpiryDate",

                    // Status and workflow
                    "ResolutionStatus", "FlowType", "WorkflowType",

                    // Document classification
                    "DocumentCategoryId", "DocumentTypeId",

                    // User tracking (keep these as user requested)
                    "CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime",

                    // Department/Location
                    "DepartmentId", "LocationId"
                };

                var relevantChanges = propertyChanges
                    .Where(pc => relevantFields.Contains(pc.PropertyName))
                    .ToList();

                // Format property changes with async lookups
                var formattedChanges = new List<string>();
                foreach (var pc in relevantChanges)
                {
                    var propertyDisplayName = FormatPropertyName(pc.PropertyName);
                    var originalValue = await FormatPropertyValueAsync(pc.PropertyName, pc.OriginalValue);
                    var newValue = await FormatPropertyValueAsync(pc.PropertyName, pc.NewValue);
                    formattedChanges.Add($"{propertyDisplayName}: {originalValue} → {newValue}");
                }

                var details = formattedChanges.Any()
                    ? string.Join(", ", formattedChanges)
                    : null;

                string activityType, icon, colorClass, description;

                switch (change.ChangeType)
                {
                    case EntityChangeType.Created:
                        activityType = "DocumentCreated";
                        icon = "fa-file-upload";
                        colorClass = "success";
                        description = L("DocumentCreated");
                        break;
                    case EntityChangeType.Updated:
                        activityType = "DocumentUpdated";
                        icon = "fa-edit";
                        colorClass = "info";
                        description = L("DocumentUpdated");
                        break;
                    case EntityChangeType.Deleted:
                        activityType = "DocumentDeleted";
                        icon = "fa-trash";
                        colorClass = "danger";
                        description = L("DocumentDeleted");
                        break;
                    default:
                        activityType = "DocumentChanged";
                        icon = "fa-sync";
                        colorClass = "secondary";
                        description = "Document changed";
                        break;
                }

                activities.Add(new ActivityHistoryDto
                {
                    Id = change.EntityChangeId,
                    ActivityDate = change.ActivityDate,
                    UserId = change.UserId,
                    UserName = change.UserName,
                    ActivityType = activityType,
                    Icon = icon,
                    ColorClass = colorClass,
                    Description = description,
                    Details = details
                });
            }

            // 2. Workflow Actions - Include ALL workflow changes (assigned, approved, rejected, etc.)
            var workflowActions = await (
                from pfw in _projectFileWorkflowRepository.GetAll()
                join u in _lookup_userRepository.GetAll() on pfw.UserId equals u.Id
                where pfw.ProjectFileId == projectFileId
                select new
                {
                    CreationTime = pfw.CreationTime,
                    LastModificationTime = pfw.LastModificationTime,
                    UserId = pfw.UserId,
                    UserName = u.Name + " " + u.Surname,
                    Status = pfw.Status,
                    Comment = pfw.Comment,
                    StageNumber = pfw.StageNumber,
                    StageName = pfw.StageName,
                    WorkflowStepType = pfw.WorkflowStepType,
                    IsAcknowledged = pfw.IsAcknowledged,
                    IsReviewed = pfw.IsReviewed,
                    IsSigned = pfw.IsSigned,
                    ActivateFlow = pfw.ActivateFlow,
                    WorkflowId = pfw.Id
                }
            ).ToListAsync();

            // Process workflow actions
            foreach (var action in workflowActions)
            {
                // 1. Workflow Assignment (when user was added to workflow)
                if (action.CreationTime != null)
                {
                    var workflowTypeText = action.WorkflowStepType switch
                    {
                        1 => "Approval",
                        2 => "Acknowledgement",
                        3 => "Review",
                        4 => "eSign",
                        5 => "DocuSign",
                        6 => "eID",
                        _ => "Workflow"
                    };

                    var assignmentDescription = action.StageName != null
                        ? $"Assigned to {workflowTypeText} workflow - {action.StageName}"
                        : $"Assigned to {workflowTypeText} workflow";

                    activities.Add(new ActivityHistoryDto
                    {
                        Id = action.WorkflowId,
                        ActivityDate = action.CreationTime,
                        UserId = action.UserId,
                        UserName = action.UserName,
                        ActivityType = "WorkflowAssigned",
                        Icon = "fa-user-plus",
                        ColorClass = "secondary",
                        Description = assignmentDescription,
                        Details = action.ActivateFlow == true ? "Active" : "Pending activation",
                        StageNumber = action.StageNumber,
                        StageName = action.StageName,
                        WorkflowStatus = action.Status
                    });
                }

                // 2. Workflow Action (when user took action - approve/reject/acknowledge/review/sign)
                if (action.Status.HasValue || action.IsAcknowledged == true || action.IsReviewed == true || action.IsSigned == true)
                {
                    string activityType, icon, colorClass, description;

                    if (action.WorkflowStepType == 2 && action.IsAcknowledged == true) // Acknowledgement
                    {
                        activityType = "DocumentAcknowledged";
                        icon = "fa-check-circle";
                        colorClass = "info";
                        description = L("DocumentAcknowledged");
                    }
                    else if (action.WorkflowStepType == 3 && action.IsReviewed == true) // Review
                    {
                        activityType = "DocumentReviewed";
                        icon = "fa-eye";
                        colorClass = "info";
                        description = L("DocumentReviewed");
                    }
                    else if (action.WorkflowStepType == 4 && action.IsSigned == true) // eSign
                    {
                        activityType = "DocumentSigned";
                        icon = "fa-signature";
                        colorClass = "success";
                        description = L("DocumentSigned");
                    }
                    else if (action.Status == 1) // Approved
                    {
                        activityType = "WorkflowApproved";
                        icon = "fa-check";
                        colorClass = "success";
                        description = action.StageName != null
                            ? string.Format(L("ApprovedStage"), action.StageName)
                            : L("DocumentApproved");
                    }
                    else if (action.Status == 2) // Rejected
                    {
                        activityType = "WorkflowRejected";
                        icon = "fa-times";
                        colorClass = "danger";
                        description = action.StageName != null
                            ? string.Format(L("RejectedStage"), action.StageName)
                            : L("DocumentRejected");
                    }
                    else
                    {
                        continue; // Skip if no recognizable action
                    }

                    activities.Add(new ActivityHistoryDto
                    {
                        Id = action.WorkflowId,
                        ActivityDate = action.LastModificationTime ?? action.CreationTime,
                        UserId = action.UserId,
                        UserName = action.UserName,
                        ActivityType = activityType,
                        Icon = icon,
                        ColorClass = colorClass,
                        Description = description,
                        Details = action.Comment,
                        StageNumber = action.StageNumber,
                        StageName = action.StageName,
                        WorkflowStatus = action.Status
                    });
                }
            }

            // 3. Reminders (Added)
            var reminders = await (
                from ar in _applicationReminderRepository.GetAll()
                join u in _lookup_userRepository.GetAll() on ar.CreatorUserId equals u.Id
                where ar.RecordId == projectFileId
                      && ar.ModuleId == 6  // Document module
                      && !ar.IsDeleted
                select new
                {
                    ActivityDate = ar.CreationTime,
                    UserId = ar.CreatorUserId,
                    UserName = u.Name + " " + u.Surname,
                    Message = ar.Message,
                    ReminderDate = ar.ReminderDate,
                    ReminderId = ar.Id
                }
            ).ToListAsync();

            // Process reminders
            foreach (var reminder in reminders)
            {
                activities.Add(new ActivityHistoryDto
                {
                    Id = reminder.ReminderId,
                    ActivityDate = reminder.ActivityDate,
                    UserId = reminder.UserId,
                    UserName = reminder.UserName,
                    ActivityType = "ReminderAdded",
                    Icon = "fa-bell",
                    ColorClass = "warning",
                    Description = L("ReminderAdded"),
                    Details = $"{reminder.Message} (Due: {reminder.ReminderDate:MMM dd, yyyy})"
                });
            }

            // Sort by date descending (newest first)
            return activities.OrderByDescending(a => a.ActivityDate).ToList();
        }

        /// <summary>
        /// Format property name for display (e.g., "DocumentCategoryId" → "Document Category")
        /// </summary>
        private string FormatPropertyName(string propertyName)
        {
            // Remove "Id" suffix for lookup fields
            if (propertyName.EndsWith("Id"))
            {
                propertyName = propertyName.Substring(0, propertyName.Length - 2);
            }

            // Add spaces before capital letters (PascalCase → Pascal Case)
            return System.Text.RegularExpressions.Regex.Replace(propertyName, "([A-Z])", " $1").Trim();
        }

        /// <summary>
        /// Format property values for display in Activity History Details
        /// Converts IDs to names, formats status codes, handles async lookups
        /// </summary>
        private async Task<string> FormatPropertyValueAsync(string propertyName, string value)
        {
            if (string.IsNullOrEmpty(value))
                return "(Empty)";

            // Format FlowType: 1 → Parallel, 2 → Serial, 3 → Custom
            if (propertyName == "FlowType")
            {
                return value switch
                {
                    "1" => "Parallel",
                    "2" => "Serial",
                    "3" => "Custom",
                    _ => value
                };
            }

            // Format ResolutionStatus: 1 → Pending, 2 → Approved, 3 → Rejected, 4 → Draft, 5 → Obsolete
            if (propertyName == "ResolutionStatus")
            {
                return value switch
                {
                    "1" => "Pending",
                    "2" => "Approved",
                    "3" => "Rejected",
                    "4" => "Draft",
                    "5" => "Obsolete",
                    _ => value
                };
            }

            // Lookup user names for UserId fields
            if (propertyName == "CreatorUserId" || propertyName == "LastModifierUserId")
            {
                if (long.TryParse(value, out var userId))
                {
                    var user = await _lookup_userRepository.FirstOrDefaultAsync(userId);
                    return user != null ? $"{user.Name} {user.Surname}".Trim() : "(Unknown User)";
                }
                return "(Invalid ID)";
            }

            // Lookup DocumentCategory name
            if (propertyName == "DocumentCategoryId")
            {
                if (int.TryParse(value, out var categoryId))
                {
                    var category = await _documentCategoryRepository.FirstOrDefaultAsync(categoryId);
                    return category != null ? category.DocumentCategoryName : "(Unknown Category)";
                }
                return "(Invalid ID)";
            }

            // Lookup DocumentType name
            if (propertyName == "DocumentTypeId")
            {
                if (int.TryParse(value, out var typeId))
                {
                    var docType = await _documentTypeRepository.FirstOrDefaultAsync(typeId);
                    return docType != null ? docType.DocumentTypeName : "(Unknown Type)";
                }
                return "(Invalid ID)";
            }

            // Lookup Department/OrganizationUnit name
            if (propertyName == "DepartmentId")
            {
                if (long.TryParse(value, out var deptId))
                {
                    var dept = await _organizationUnitRepository.FirstOrDefaultAsync(deptId);
                    return dept != null ? dept.DisplayName : "(Unknown Department)";
                }
                return "(Invalid ID)";
            }

            // For dates, format them nicely
            if (propertyName.Contains("Date") || propertyName.Contains("Time"))
            {
                if (DateTime.TryParse(value, out var dateValue))
                {
                    return dateValue.ToString("MMM dd, yyyy HH:mm");
                }
            }

            // Return original value for non-lookup fields
            return value;
        }

        #endregion

    }
}