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
using Abp.Runtime.Security;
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
using GRC.WorkManagement.ProjectFileWorkFlowNotification;
using GRC.WorkManagement.Exporting;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PayPalCheckoutSdk.Orders;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using PuppeteerSharp;
using PuppeteerSharp.Media;
// Syncfusion for PDF generation and document conversion
using Syncfusion.Pdf;
using Syncfusion.Pdf.Parsing;
using Syncfusion.HtmlConverter;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocIORenderer;
using Syncfusion.XlsIO;
using Syncfusion.XlsIORenderer;
using Syncfusion.Presentation;
using Syncfusion.PresentationRenderer;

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
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.ContentType.Contains(input.Filter) || e.FileExtension.Contains(input.Filter) || e.FileName.Contains(input.Filter) || e.DocumentName.Contains(input.Filter))

                        .WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter), e => e.ContentType == input.FilePathFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileExtensionFilter), e => e.FileExtension == input.FileExtensionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileNameFilter), e => e.FileName == input.FileNameFilter)
                                      .Where(c => c.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Document
                                                && c.ProjectId != null
                                                && c.ProjectFileWorkflows != null
                                                && c.ProjectFileWorkflows.Any(w => w.UserId == AbpSession.UserId && w.Status != null));

                var pagedAndFilteredProjectFiles = filteredProjectFiles
                    .OrderBy(input.Sorting ?? "id desc")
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
                                           CreationTime = o.CreationTime,
                                           CreatorUserId = o.CreatorUserId
                                       },
                                       ProjectName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                                       ApprovalStatusName = (_projectFileWorkflowRepository.GetAll().Where(c => c.ProjectFileId == o.Id && c.UserId == AbpSession.UserId).OrderByDescending(c => c.ActivateFlow).ThenByDescending(c => c.StageNumber).FirstOrDefault().Status == 1) ? "Approved" : "Rejected",
                                       LastModificationTime = _projectFileWorkflowRepository.GetAll().Where(c => c.ProjectFileId == o.Id && c.UserId == AbpSession.UserId).OrderByDescending(c => c.ActivateFlow).ThenByDescending(c => c.StageNumber).FirstOrDefault().LastModificationTime,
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
                   .Include(e => e.OrganizationUnitFk);
                       //.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Description.Contains(input.Filter) || e.ModuleName.Contains(input.Filter) || e.Signature.Contains(input.Filter) || e.ImplementeeSignature.Contains(input.Filter) || e.AutoCode.Contains(input.Filter) || e.MitigationAction.Contains(input.Filter) || e.CustomerEmails.Contains(input.Filter))
                       //.WhereIf(input.MinChangeSourceFilter != null, e => e.ChangeSource >= input.MinChangeSourceFilter)
                       //.WhereIf(input.MaxChangeSourceFilter != null, e => e.ChangeSource <= input.MaxChangeSourceFilter)
                       //.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                       //.WhereIf(input.MinIsRiskFilter != null, e => e.IsRisk >= input.MinIsRiskFilter)
                       //.WhereIf(input.MaxIsRiskFilter != null, e => e.IsRisk <= input.MaxIsRiskFilter)
                       //.WhereIf(input.MinModuleIdFilter != null, e => e.ModuleId >= input.MinModuleIdFilter)
                       //.WhereIf(input.MaxModuleIdFilter != null, e => e.ModuleId <= input.MaxModuleIdFilter)
                       //.WhereIf(!string.IsNullOrWhiteSpace(input.ModuleNameFilter), e => e.ModuleName == input.ModuleNameFilter)
                       //.WhereIf(input.MinRecordIdFilter != null, e => e.RecordId >= input.MinRecordIdFilter)
                       //.WhereIf(input.MaxRecordIdFilter != null, e => e.RecordId <= input.MaxRecordIdFilter)
                       //.WhereIf(input.MinIsApprovedFilter != null, e => e.IsApproved >= input.MinIsApprovedFilter)
                       //.WhereIf(input.MaxIsApprovedFilter != null, e => e.IsApproved <= input.MaxIsApprovedFilter)
                       //.WhereIf(!string.IsNullOrWhiteSpace(input.SignatureFilter), e => e.Signature == input.SignatureFilter)
                       //.WhereIf(input.MinImplementationDateFilter != null, e => e.ImplementationDate >= input.MinImplementationDateFilter)
                       //.WhereIf(input.MaxImplementationDateFilter != null, e => e.ImplementationDate <= input.MaxImplementationDateFilter)
                       //.WhereIf(!string.IsNullOrWhiteSpace(input.ImplementeeSignatureFilter), e => e.ImplementeeSignature == input.ImplementeeSignatureFilter)
                       //// .WhereIf(!string.IsNullOrWhiteSpace(input.MOCCodeFilter), e => e.MOCCode == input.MOCCodeFilter)
                       //.WhereIf(!string.IsNullOrWhiteSpace(input.MitigationActionFilter), e => e.MitigationAction == input.MitigationActionFilter)
                       //.WhereIf(input.IsCustomerFilter.HasValue && input.IsCustomerFilter > -1, e => (input.IsCustomerFilter == 1 && e.IsCustomer) || (input.IsCustomerFilter == 0 && !e.IsCustomer))
                       //.WhereIf(!string.IsNullOrWhiteSpace(input.CustomerEmailsFilter), e => e.CustomerEmails == input.CustomerEmailsFilter)
                       //.WhereIf(input.IsDocumentModifiedFilter.HasValue && input.IsDocumentModifiedFilter > -1, e => (input.IsDocumentModifiedFilter == 1 && e.IsDocumentModified) || (input.IsDocumentModifiedFilter == 0 && !e.IsDocumentModified))
                       //.WhereIf(input.IsPersonnelTrainedFilter.HasValue && input.IsPersonnelTrainedFilter > -1, e => (input.IsPersonnelTrainedFilter == 1 && e.IsPersonnelTrained) || (input.IsPersonnelTrainedFilter == 0 && !e.IsPersonnelTrained))
                       //.WhereIf(input.IsCustomerNotifiedFilter.HasValue && input.IsCustomerNotifiedFilter > -1, e => (input.IsCustomerNotifiedFilter == 1 && e.IsCustomerNotified) || (input.IsCustomerNotifiedFilter == 0 && !e.IsCustomerNotified))
                       //.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssignedToFk != null && e.AssignedToFk.Name == input.UserNameFilter)
                       //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.ImplementedByFk != null && e.ImplementedByFk.Name == input.UserName2Filter)
                       //.WhereIf(!string.IsNullOrWhiteSpace(input.TypeOfChangeTitleFilter), e => e.TypeOfChangeFk != null && e.TypeOfChangeFk.Title == input.TypeOfChangeTitleFilter)
                       //.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter);

                // Pre-filter: all MOCs where current user is part of the workflow (with ModuleId = MOC)
                // Shows both pending and already acted, so user can see Workflow Status + MOC Status
                var mocsWithPendingWorkflow = filteredManagementOfChanges
                    .Where(o => _projectFileRepository.GetAll()
                        .Any(pf => pf.RecordId == o.Id
                            && pf.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.MOC
                            && _projectFileWorkflowRepository.GetAll()
                                .Any(w => w.ProjectFileId == pf.Id && w.UserId == AbpSession.UserId)));

                var totalCount = await mocsWithPendingWorkflow.CountAsync();

                var pagedAndFilteredManagementOfChanges = mocsWithPendingWorkflow
                    .OrderBy(input.Sorting ?? "id asc")
                    .PageBy(input);

                var managementOfChanges = from o in pagedAndFilteredManagementOfChanges

                                          join o3 in _lookup_typeOfChangeRepository.GetAll() on o.TypeOfChangeId equals o3.Id

                                          join o4 in _projectFileRepository.GetAll().Where(pf => pf.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.MOC) on o.Id equals o4.RecordId

                                          join o6 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o6.Id into j6
                                          from s6 in j6.DefaultIfEmpty()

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
                                              TypeOfChangeTitle = o3.Title.ToString(),
                                              ProjectFileId = o4.Id,
                                              WorkflowApprovalStatus = o4.ResolutionStatus,
                                              CreationTime = o4.CreationTime,
                                              CreatorUserId = o4.CreatorUserId,
                                              FullName = s6 == null ? "" : s6.FullName
                                          };

                return new PagedResultDto<GetManagementOfChangeForViewDto>(
                    totalCount,
                    await managementOfChanges.ToListAsync()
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
                // Check if this document has an associated MOC (Document Change type)
                if (output.ProjectFile.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Document)
                {
                    var _moc = await _managementOfChangeRepository.FirstOrDefaultAsync(c => (c.RecordId == projectFile.Id && c.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Document) || c.DocumentManagementId == projectFile.Id);
                    if (_moc != null)
                        output.MOC = ObjectMapper.Map<ManagementOfChangeDto>(_moc);
                }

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
                // Find active pending step first (for users in multiple stages), then fallback
                return (from pf in _projectFileRepository.GetAll()
                        join pfw in _projectFileWorkflowRepository.GetAll() on pf.Id equals pfw.ProjectFileId
                        where pfw.ProjectFileId == Id && pfw.UserId == AbpSession.UserId
                        orderby pfw.Status == null && pfw.ActivateFlow == true ? 0 : 1,
                                pfw.Status == null ? 0 : 1,
                                pfw.StageNumber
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

            // Send email via background job
            await BackgroundJobManager.EnqueueAsync<ProjectFileWorkFlowNotificationJob, ProjectFileWorkflowNotificationJobArgs>(
                new ProjectFileWorkflowNotificationJobArgs
                {
                    TenantId = AbpSession.TenantId,
                    UserId = user.Id,
                    SenderId = usermain.Id,
                    NotificationType = ProjectFileWorkflowNotificationJobArgs.NeedApproval,
                    ProjectFileWorkFlow = new GetProjectFileWorkflowViewDto
                    {
                        FileName = projectFile.FileName,
                        ProjectFileId = projectFile.Id,
                        TenantId = AbpSession.TenantId,
                        CreationTime = projectFile.CreationTime,
                        Status = projectFileWorkflow.Status
                    }
                });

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

        public async Task UpdateCurrentFile(CurrentProjectFileDto input)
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
                                    Status = itm.Status
                                }
                            });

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
                        // For serial stages: only activate first step (StepOrder == 1)
                        // For parallel stages: activate all steps in stage 1
                        ActivateFlow = (stage.StageNumber == 1 && (stage.IsParallelStage || step.StepOrder == 1)),

                        Status = null  // Pending
                    };

                    await _projectFileWorkflowRepository.InsertAsync(workflow);

                    // Send notification only to activated users
                    if (workflow.ActivateFlow)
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

            // Upload attachment to Azure Blob Storage if present
            if (input.Bytes != null && input.Bytes.Length > 0)
            {
                try
                {
                    var container = await _blobMethods.SetUpContainer();
                    var fileName = $"workflow-attachments/{workflow.ProjectFileId}/{Guid.NewGuid()}{Path.GetExtension(input.FileName)}";
                    var blob = await _blobMethods.UploadFromByteArray(input.Bytes, fileName, input.ContentType ?? "application/octet-stream");
                    workflow.FilePath = blob.Uri.AbsoluteUri;
                    workflow.FileName = input.FileName;
                    workflow.ContentType = input.ContentType;
                    workflow.FileExtension = input.FileExtension;
                }
                catch (Exception ex)
                {
                    Logger.Error("Error uploading workflow attachment to Azure", ex);
                }
            }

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
        /// Get rejected document data for resubmission (pre-populate edit form)
        /// Returns the document data so user can edit and upload new file
        /// </summary>
        public async Task<GetProjectFileForEditOutput> GetRejectedDocumentForResubmit(int rejectedDocumentId)
        {
            var projectFile = await _projectFileRepository.GetAsync(rejectedDocumentId);

            // Verify the document was rejected
            if (projectFile.ResolutionStatus != 3)
            {
                throw new UserFriendlyException(L("OnlyRejectedDocumentsCanBeResubmitted"));
            }

            // Verify the current user is the creator
            if (projectFile.CreatorUserId != AbpSession.UserId)
            {
                throw new UserFriendlyException(L("OnlyDocumentCreatorCanResubmit"));
            }

            // Map to edit output (similar to GetProjectFileForEdit)
            var output = new GetProjectFileForEditOutput
            {
                ProjectFile = ObjectMapper.Map<CreateProjectFileDto>(projectFile)
            };

            // Clear ID so it creates a new record
            output.ProjectFile.Id = null;

            // Set the ParentId to link to rejected document
            output.ProjectFile.ParentId = rejectedDocumentId;

            // Note: ParentId is used to track the resubmission chain

            // Add resubmission note
            output.ProjectFile.Notes = $"[Resubmission of rejected document ID: {rejectedDocumentId}]\n" +
                $"Original rejection reason: {projectFile.Resolution}\n" +
                (output.ProjectFile.Notes ?? "");

            // Reset status fields for new submission
            output.ProjectFile.ResolutionStatus = 1; // Pending
            output.ProjectFile.IsApproved = false;

            return output;
        }

        /// <summary>
        /// Get version history for a document (all linked versions via ParentId)
        /// </summary>
        public async Task<List<ProjectFileVersionDto>> GetDocumentVersionHistory(int projectFileId)
        {
            var versions = new List<ProjectFileVersionDto>();

            // Get the current document
            var currentDoc = await _projectFileRepository.FirstOrDefaultAsync(projectFileId);
            if (currentDoc == null) return versions;

            // Find the root document (oldest version)
            var rootId = projectFileId;
            while (currentDoc.ParentId.HasValue)
            {
                rootId = currentDoc.ParentId.Value;
                currentDoc = await _projectFileRepository.FirstOrDefaultAsync(rootId);
                if (currentDoc == null) break;
            }

            // Get all versions starting from root
            await GetVersionsRecursive(rootId, versions, 1);

            return versions.OrderByDescending(v => v.VersionNumber).ToList();
        }

        private async Task GetVersionsRecursive(int docId, List<ProjectFileVersionDto> versions, int versionNumber)
        {
            var doc = await _projectFileRepository.FirstOrDefaultAsync(docId);
            if (doc == null) return;

            versions.Add(new ProjectFileVersionDto
            {
                Id = doc.Id,
                VersionNumber = versionNumber,
                DocumentName = doc.DocumentName,
                FileName = doc.FileName,
                ResolutionStatus = doc.ResolutionStatus,
                Resolution = doc.Resolution,
                CreationTime = doc.CreationTime,
                CreatorUserId = doc.CreatorUserId
            });

            // Find child versions (documents that have this as ParentId)
            var childVersions = await _projectFileRepository.GetAllListAsync(
                p => p.ParentId == docId
            );

            foreach (var child in childVersions.OrderBy(c => c.CreationTime))
            {
                await GetVersionsRecursive(child.Id, versions, versionNumber + 1);
            }
        }

        /// <summary>
        /// Check if current stage is complete and activate next stage or next step in serial workflow
        /// </summary>
        private async Task CheckAndActivateNextStageAsync(int projectFileId, int currentStageNumber, int lastStatus)
        {
            // Get ALL steps in current stage (not just activated ones)
            var allCurrentStageSteps = await _projectFileWorkflowRepository.GetAllListAsync(
                w => w.ProjectFileId == projectFileId &&
                     w.StageNumber == currentStageNumber
            );

            if (!allCurrentStageSteps.Any())
                return;

            // Check if any step was rejected
            var rejectedStep = allCurrentStageSteps.FirstOrDefault(w => w.Status == 2);
            if (rejectedStep != null)
            {
                await HandleWorkflowRejectionAsync(projectFileId, currentStageNumber, rejectedStep.UserId, rejectedStep.Comment);
                return;
            }

            // Check if this is a serial stage
            bool isSerialStage = allCurrentStageSteps.Any(w => w.IsParallelStep == false);

            if (isSerialStage)
            {
                // For serial stages: find the next unactivated step
                // Status == null or Status == 0 both mean pending
                var nextSerialStep = allCurrentStageSteps
                    .Where(w => !w.ActivateFlow && (!w.Status.HasValue || w.Status == 0))
                    .OrderBy(w => w.StepOrder)
                    .FirstOrDefault();

                if (nextSerialStep != null)
                {
                    // Activate next step in serial sequence
                    nextSerialStep.ActivateFlow = true;
                    await _projectFileWorkflowRepository.UpdateAsync(nextSerialStep);

                    // Send notification to next user
                    var projectFile = await _projectFileRepository.FirstOrDefaultAsync(projectFileId);
                    var approvalDto = ObjectMapper.Map<EditProjectFileDto>(projectFile);
                    await SendWorkflowNotificationAsync(nextSerialStep, projectFileId, approvalDto);
                    return;  // Don't proceed to next stage yet
                }
            }

            // Check if all steps in current stage are complete
            // Status == null or Status == 0 both mean pending (not complete)
            bool allStepsComplete = allCurrentStageSteps.All(w => w.Status.HasValue && w.Status != 0);

            if (!allStepsComplete)
                return;  // Wait for other steps in this stage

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

                // Update MOC status if this is a MOC workflow
                if (projectFile.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.MOC && projectFile.RecordId.HasValue)
                {
                    var moc = await _managementOfChangeRepository.FirstOrDefaultAsync(projectFile.RecordId.Value);
                    if (moc != null)
                    {
                        moc.IsApproved = 2; // Approved
                        await _managementOfChangeRepository.UpdateAsync(moc);
                    }
                }

                // Auto-implement MOC when a Document Change document is approved in DMS
                if (projectFile.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Document)
                {
                    var linkedMoc = await _managementOfChangeRepository.GetAll()
                        .Where(m => ((m.RecordId == projectFile.Id && m.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Document)
                                  || m.DocumentManagementId == projectFile.Id)
                            && m.IsApproved == 2)
                        .FirstOrDefaultAsync();
                    if (linkedMoc != null)
                    {
                        linkedMoc.IsApproved = 4; // Implemented
                        linkedMoc.ImplementationStatus = 3; // Completed
                        linkedMoc.ImplementationClosingDate = DateTime.Now;
                        linkedMoc.ImplementationNotes = (linkedMoc.ImplementationNotes ?? "")
                            + $"\n[Auto] Document approved on {DateTime.Now:yyyy-MM-dd HH:mm}. MOC automatically marked as Implemented.";
                        await _managementOfChangeRepository.UpdateAsync(linkedMoc);
                    }
                }

                // Send completion notification
                await SendWorkflowCompletionNotificationAsync(projectFileId);
                return;
            }

            // Check if next stage is serial or parallel
            bool isNextStageSerial = nextStageSteps.Any(w => w.IsParallelStep == false);

            // Build approval DTO from projectFile for notification
            var approvalDto = ObjectMapper.Map<EditProjectFileDto>(projectFile);

            if (isNextStageSerial)
            {
                // Serial stage: only activate the first step (lowest StepOrder)
                var firstStep = nextStageSteps.OrderBy(s => s.StepOrder).First();
                firstStep.ActivateFlow = true;
                await _projectFileWorkflowRepository.UpdateAsync(firstStep);

                // Send notification to first user only
                await SendWorkflowNotificationAsync(firstStep, projectFileId, approvalDto);
            }
            else
            {
                // Parallel stage: activate all steps
                foreach (var step in nextStageSteps)
                {
                    step.ActivateFlow = true;
                    await _projectFileWorkflowRepository.UpdateAsync(step);

                    // Send notification
                    await SendWorkflowNotificationAsync(step, projectFileId, approvalDto);
                }
            }
        }

        /// <summary>
        /// Handle workflow rejection
        /// </summary>
        private async Task HandleWorkflowRejectionAsync(int projectFileId, int stageNumber, long? rejectorUserId = null, string rejectionComment = null)
        {
            var projectFile = await _projectFileRepository.GetAsync(projectFileId);

            // Get rejector name if available
            string rejectorName = null;
            if (rejectorUserId.HasValue)
            {
                var rejector = await UserManager.GetUserByIdAsync(rejectorUserId.Value);
                rejectorName = rejector?.FullName;
            }

            // Build rejection message with details
            var rejectionDetails = $"Rejected at Stage {stageNumber}";
            if (!string.IsNullOrEmpty(rejectorName))
            {
                rejectionDetails += $" by {rejectorName}";
            }
            if (!string.IsNullOrEmpty(rejectionComment))
            {
                rejectionDetails += $". Reason: {rejectionComment}";
            }

            projectFile.ResolutionStatus = 3; // Rejected
            projectFile.Resolution = rejectionDetails;

            await _projectFileRepository.UpdateAsync(projectFile);

            // Update MOC status if this is a MOC workflow
            if (projectFile.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.MOC && projectFile.RecordId.HasValue)
            {
                var moc = await _managementOfChangeRepository.FirstOrDefaultAsync(projectFile.RecordId.Value);
                if (moc != null)
                {
                    moc.IsApproved = 3; // Rejected
                    await _managementOfChangeRepository.UpdateAsync(moc);
                }
            }

            // Send rejection notification with details
            await SendWorkflowRejectionNotificationAsync(projectFileId, stageNumber, rejectorName, rejectionComment);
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
        /// Send workflow rejection notification with detailed information
        /// </summary>
        private async Task SendWorkflowRejectionNotificationAsync(int projectFileId, int stageNumber, string rejectorName = null, string rejectionComment = null)
        {
            var projectFile = await _projectFileRepository.GetAsync(projectFileId);

            // Build notification message
            var notificationMessage = $"{projectFile.DocumentName} was rejected at Stage {stageNumber}";
            if (!string.IsNullOrEmpty(rejectorName))
            {
                notificationMessage += $" by {rejectorName}";
            }
            if (!string.IsNullOrEmpty(rejectionComment))
            {
                notificationMessage += $". Reason: {rejectionComment}";
            }

            // Notify creator via real-time notification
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
                            Message = notificationMessage,
                            UserId = projectFile.CreatorUserId.Value
                        });
                }

                // Send email notification via background job
                var approvalDto = ObjectMapper.Map<EditProjectFileDto>(projectFile);
                await BackgroundJobManager.EnqueueAsync<DocumentNotificationJob, TaskNotificationJobArgs>(
                    new TaskNotificationJobArgs
                    {
                        TenantId = AbpSession.TenantId,
                        Approval = approvalDto,
                        NotificationType = 4, // Rejection notification type
                        UserId = projectFile.CreatorUserId,
                        SenderId = AbpSession.UserId,
                        RejectionComment = rejectionComment,
                        RejectorName = rejectorName
                    });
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
                join u in _lookup_userRepository.GetAll() on pfw.UserId equals u.Id into userJoin
                from u in userJoin.DefaultIfEmpty()
                join pf in _projectFileRepository.GetAll() on pfw.ProjectFileId equals pf.Id
                where pfw.ProjectFileId == projectFileId
                select new
                {
                    pfw.Id,
                    pfw.UserId,
                    UserName = u != null ? (u.Name + " " + u.Surname) : "Unknown User",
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

        #region Workflow Summary PDF

        /// <summary>
        /// Generates workflow summary PDF
        /// PdfType: 1 = Summary Only, 2 = Document with Summary
        /// </summary>
        public async Task<WorkflowSummaryPdfOutput> GenerateWorkflowSummaryPdf(GenerateWorkflowPdfInput input)
        {
            // Get timezone from database settings
            string timezoneId = await SettingManager.GetSettingValueAsync(Abp.Timing.TimingSettingNames.TimeZone);
            if (string.IsNullOrEmpty(timezoneId))
            {
                timezoneId = "Arab Standard Time"; // Default fallback
            }

            // Get the project file with all related data
            var projectFile = await _projectFileRepository.GetAll()
                .Include(p => p.ProjectFk)
                .FirstOrDefaultAsync(p => p.Id == input.ProjectFileId);

            if (projectFile == null)
                throw new Abp.UI.UserFriendlyException(L("DocumentNotFound"));

            // Get workflow participants
            var workflows = await _projectFileWorkflowRepository.GetAll()
                .Where(w => w.ProjectFileId == input.ProjectFileId)
                .OrderBy(w => w.StageNumber ?? 0)
                .ThenBy(w => w.StepOrder ?? 0)
                .ThenBy(w => w.Id)
                .ToListAsync();

            // Get user details for all workflow participants
            var userIds = workflows.Where(w => w.UserId.HasValue).Select(w => w.UserId.Value).Distinct().ToList();
            var users = await _lookup_userRepository.GetAll()
                .Where(u => userIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u);

            // Get creator details
            User creator = null;
            if (projectFile.CreatorUserId.HasValue)
            {
                creator = await _lookup_userRepository.FirstOrDefaultAsync(projectFile.CreatorUserId.Value);
            }

            // Get department name
            string departmentName = "";
            if (projectFile.OrganizationUnitId.HasValue)
            {
                var dept = await _organizationUnitRepository.FirstOrDefaultAsync(projectFile.OrganizationUnitId.Value);
                departmentName = dept?.DisplayName ?? "";
            }

            // Get document category and type names
            string categoryName = "";
            string typeName = "";
            if (projectFile.DocumentCategoryId.HasValue)
            {
                var category = await _documentCategoryRepository.FirstOrDefaultAsync(projectFile.DocumentCategoryId.Value);
                categoryName = category?.DocumentCategoryName ?? "";
            }
            if (projectFile.DocumentTypeId.HasValue)
            {
                var docType = await _documentTypeRepository.FirstOrDefaultAsync(projectFile.DocumentTypeId.Value);
                typeName = docType?.DocumentTypeName ?? "";
            }

            // Determine approval date with fallback logic
            // 1. Use projectFile.ApprovalDate if available
            // 2. If document is approved (status 2) but ApprovalDate is null, use last workflow action date
            // 3. If document is rejected (status 3), use last workflow action date as rejection date
            DateTime? approvalDate = projectFile.ApprovalDate;
            if (!approvalDate.HasValue && (projectFile.ResolutionStatus == 2 || projectFile.ResolutionStatus == 3))
            {
                // Get the last action date from workflows
                var lastActionDate = workflows
                    .Where(w => w.Status.HasValue)
                    .Select(w => w.AcknowledgedDate ?? w.ReviewedDate ?? w.SignedDate ?? w.LastModificationTime)
                    .Where(d => d.HasValue)
                    .OrderByDescending(d => d)
                    .FirstOrDefault();

                approvalDate = lastActionDate ?? projectFile.LastModificationTime;

                // Fix the database - update the ApprovalDate permanently
                if (approvalDate.HasValue)
                {
                    projectFile.ApprovalDate = approvalDate;
                    await _projectFileRepository.UpdateAsync(projectFile);
                }
            }

            // Build workflow summary data
            var summaryData = new WorkflowSummaryPdfDto
            {
                ProjectFileId = projectFile.Id,
                DocumentName = projectFile.FileName,
                DocumentNumber = projectFile.DocumentNo,
                Version = projectFile.Version,
                StatusCode = projectFile.ResolutionStatus ?? 1,
                Status = GetStatusText(projectFile.ResolutionStatus),
                ApprovalDate = approvalDate,
                CreatedBy = creator != null ? $"{creator.Name} {creator.Surname}" : "",
                CreationTime = projectFile.CreationTime,
                Department = departmentName,
                DocumentCategory = categoryName,
                DocumentType = typeName
            };

            // Separate approval and review workflows
            foreach (var wf in workflows)
            {
                var user = wf.UserId.HasValue && users.ContainsKey(wf.UserId.Value) ? users[wf.UserId.Value] : null;
                var participant = new WorkflowParticipantDto
                {
                    UserId = wf.UserId ?? 0,
                    UserName = user != null ? $"{user.Name} {user.Surname}" : $"User {wf.UserId}",
                    Email = user?.EmailAddress ?? "",
                    StatusCode = wf.Status,
                    Status = GetParticipantStatusText(wf.Status, wf.WorkflowStepType),
                    ActionDate = wf.AcknowledgedDate ?? wf.ReviewedDate ?? wf.SignedDate ?? wf.LastModificationTime,
                    Comment = wf.Comment,
                    HasAttachment = !string.IsNullOrEmpty(wf.FilePath),
                    AttachmentName = wf.FileName ?? wf.FilePath,
                    StageNumber = wf.StageNumber,
                    StageName = wf.StageName,
                    StepOrder = wf.StepOrder
                };

                // WorkflowStepType: 1=Approval, 2=Acknowledgement, 3=Review, 4=ESign
                if (wf.WorkflowStepType == 3)
                {
                    summaryData.ReviewWorkflow.Add(participant);
                }
                else
                {
                    summaryData.ApprovalWorkflow.Add(participant);
                }
            }

            // Generate PDF based on type
            byte[] pdfBytes;
            string fileName;

            // Check if we have a document to include (legacy Bytes, new FilePath, or RecordId pattern)
            bool hasDocument = (projectFile.Bytes != null && projectFile.Bytes.Length > 0) ||
                               !string.IsNullOrEmpty(projectFile.FilePath) ||
                               (projectFile.RecordId != null && !string.IsNullOrEmpty(projectFile.FileName));

            if (input.PdfType == 2 && hasDocument)
            {
                // Option 2: Document with Summary
                pdfBytes = await GenerateDocumentWithSummaryPdf(projectFile, summaryData, timezoneId);
                fileName = $"{projectFile.FileName}_WithWorkflowSummary_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            }
            else
            {
                // Option 1: Summary Only
                pdfBytes = await GenerateSummaryOnlyPdf(summaryData, timezoneId);
                fileName = $"{projectFile.FileName}_WorkflowSummary_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            }

            return new WorkflowSummaryPdfOutput
            {
                PdfBytes = pdfBytes,
                FileName = fileName,
                ContentType = "application/pdf"
            };
        }

        /// <summary>
        /// Generate summary only PDF using HTML template
        /// </summary>
        private async Task<byte[]> GenerateSummaryOnlyPdf(WorkflowSummaryPdfDto data, string timezoneId)
        {
            var html = GenerateWorkflowSummaryHtml(data, timezoneId);
            return await GeneratePdfFromHtml(html);
        }

        /// <summary>
        /// Generate document PDF with workflow summary appended
        /// </summary>
        private async Task<byte[]> GenerateDocumentWithSummaryPdf(ProjectFile projectFile, WorkflowSummaryPdfDto data, string timezoneId)
        {
            // Generate the summary PDF first
            var summaryPdfBytes = await GenerateSummaryOnlyPdf(data, timezoneId);

            // Try to get the original document bytes
            byte[] originalDocBytes = null;

            // SCENARIO 1: Legacy - Check if Bytes field has data directly in database
            if (projectFile.Bytes != null && projectFile.Bytes.Length > 0)
            {
                Logger.Info($"Using legacy Bytes from database - Size: {projectFile.Bytes.Length} bytes");
                originalDocBytes = projectFile.Bytes;
            }
            // SCENARIO 2: New - FilePath exists (encrypted), need to decrypt and download from Azure
            else if (!string.IsNullOrEmpty(projectFile.FilePath))
            {
                try
                {
                    var container = await _blobMethods.SetUpContainer();

                    // Decrypt the FilePath
                    var decryptedPath = SimpleStringCipher.Instance.Decrypt(projectFile.FilePath);
                    Logger.Info($"Downloading from encrypted FilePath - Decrypted: {decryptedPath}");

                    // Download using the decrypted path
                    var result = await _blobMethods.DownloadToByteArray(container, decryptedPath);
                    if (result != null)
                    {
                        originalDocBytes = result.Item1;
                        Logger.Info($"Successfully downloaded from FilePath - Size: {originalDocBytes?.Length ?? 0} bytes");
                    }
                }
                catch (Exception ex)
                {
                    Logger.Error($"Error downloading from FilePath: {ex.Message}", ex);
                }
            }
            // SCENARIO 3: Fallback - Try using RecordId/Id pattern
            else if (projectFile.RecordId != null || !string.IsNullOrEmpty(projectFile.FileName))
            {
                try
                {
                    var container = await _blobMethods.SetUpContainer();
                    var recordId = projectFile.RecordId ?? projectFile.Id;
                    var directory = "DocumentManagement/" + recordId + "/";
                    var fileName = projectFile.FileName + (projectFile.FileExtension ?? "");

                    Logger.Info($"Downloading using RecordId pattern - Directory: {directory}, FileName: {fileName}");

                    originalDocBytes = await _blobMethods.DownloadToByteArray(container, directory, fileName);

                    // If download with RecordId failed, try with document's own Id
                    if ((originalDocBytes == null || originalDocBytes.Length == 0) && projectFile.RecordId != null)
                    {
                        Logger.Info($"Retrying with document's own Id: {projectFile.Id}");
                        var fallbackDirectory = "DocumentManagement/" + projectFile.Id + "/";
                        originalDocBytes = await _blobMethods.DownloadToByteArray(container, fallbackDirectory, fileName);
                    }

                    if (originalDocBytes != null && originalDocBytes.Length > 0)
                    {
                        Logger.Info($"Successfully downloaded using RecordId pattern - Size: {originalDocBytes.Length} bytes");
                    }
                }
                catch (Exception ex)
                {
                    Logger.Error($"Error downloading using RecordId pattern: {ex.Message}", ex);
                }
            }

            if (originalDocBytes == null || originalDocBytes.Length == 0)
            {
                Logger.Warn($"Could not get document bytes - Bytes: {projectFile.Bytes?.Length ?? 0}, FilePath: {projectFile.FilePath}, RecordId: {projectFile.RecordId}, FileName: {projectFile.FileName}");
            }

            // If we have the original document, convert to PDF if needed and merge
            if (originalDocBytes != null && originalDocBytes.Length > 0)
            {
                byte[] originalPdfBytes = null;
                var extension = projectFile.FileExtension?.ToLowerInvariant() ?? "";

                Logger.Info($"Converting document to PDF - Extension: {extension}, Size: {originalDocBytes.Length} bytes");

                try
                {
                    // Convert document to PDF based on extension
                    originalPdfBytes = extension switch
                    {
                        ".pdf" => originalDocBytes, // Already PDF
                        ".doc" => ConvertWordToPdf(originalDocBytes),
                        ".docx" => ConvertWordToPdf(originalDocBytes),
                        ".xls" => ConvertExcelToPdf(originalDocBytes),
                        ".xlsx" => ConvertExcelToPdf(originalDocBytes),
                        ".ppt" => ConvertPowerPointToPdf(originalDocBytes),
                        ".pptx" => ConvertPowerPointToPdf(originalDocBytes),
                        _ => null // Unsupported format
                    };

                    if (originalPdfBytes != null && originalPdfBytes.Length > 0)
                    {
                        Logger.Info($"Document converted successfully - PDF Size: {originalPdfBytes.Length} bytes");
                        var mergedPdf = MergePdfs(originalPdfBytes, summaryPdfBytes);
                        Logger.Info($"PDFs merged successfully - Final Size: {mergedPdf.Length} bytes");
                        return mergedPdf;
                    }
                    else
                    {
                        Logger.Warn($"Document conversion returned empty result for extension: {extension}");
                    }
                }
                catch (Exception ex)
                {
                    Logger.Error($"Error converting document to PDF - Extension: {extension}, Error: {ex.Message}", ex);
                }
            }
            else
            {
                Logger.Warn($"No original document bytes to convert - originalDocBytes is null or empty");
            }

            // If conversion failed or format not supported, return summary only
            return summaryPdfBytes;
        }

        /// <summary>
        /// Convert Word document to PDF using Syncfusion
        /// </summary>
        private byte[] ConvertWordToPdf(byte[] wordBytes)
        {
            using (var inputStream = new MemoryStream(wordBytes))
            using (var outputStream = new MemoryStream())
            {
                // Load the Word document
                using (var wordDocument = new WordDocument(inputStream, Syncfusion.DocIO.FormatType.Automatic))
                {
                    // Create PDF renderer
                    using (var renderer = new DocIORenderer())
                    {
                        // Convert to PDF
                        using (var pdfDocument = renderer.ConvertToPDF(wordDocument))
                        {
                            pdfDocument.Save(outputStream);
                        }
                    }
                }
                return outputStream.ToArray();
            }
        }

        /// <summary>
        /// Convert Excel document to PDF using Syncfusion
        /// </summary>
        private byte[] ConvertExcelToPdf(byte[] excelBytes)
        {
            using (var inputStream = new MemoryStream(excelBytes))
            using (var outputStream = new MemoryStream())
            {
                using (var excelEngine = new ExcelEngine())
                {
                    var application = excelEngine.Excel;
                    application.DefaultVersion = ExcelVersion.Xlsx;

                    // Load the Excel workbook
                    var workbook = application.Workbooks.Open(inputStream);

                    // Configure page setup for each worksheet to fit content to page width
                    foreach (IWorksheet worksheet in workbook.Worksheets)
                    {
                        // Fit all columns on one page (width), let rows flow to multiple pages
                        worksheet.PageSetup.FitToPagesTall = 0; // 0 = auto (as many pages as needed)
                        worksheet.PageSetup.FitToPagesWide = 1; // Fit all columns to 1 page width

                        // Enable fit to page scaling
                        worksheet.PageSetup.IsFitToPage = true;

                        // Set smaller margins for more content space
                        worksheet.PageSetup.LeftMargin = 0.25;
                        worksheet.PageSetup.RightMargin = 0.25;
                        worksheet.PageSetup.TopMargin = 0.5;
                        worksheet.PageSetup.BottomMargin = 0.5;
                    }

                    // Create PDF renderer with converter settings
                    var renderer = new XlsIORenderer();
                    var converterSettings = new XlsIORendererSettings();
                    converterSettings.IsConvertBlankPage = false;

                    // Convert to PDF
                    using (var pdfDocument = renderer.ConvertToPDF(workbook, converterSettings))
                    {
                        pdfDocument.Save(outputStream);
                    }
                }
                return outputStream.ToArray();
            }
        }

        /// <summary>
        /// Convert PowerPoint document to PDF using Syncfusion
        /// </summary>
        private byte[] ConvertPowerPointToPdf(byte[] pptBytes)
        {
            using (var inputStream = new MemoryStream(pptBytes))
            using (var outputStream = new MemoryStream())
            {
                // Load the PowerPoint presentation
                using (var presentation = Syncfusion.Presentation.Presentation.Open(inputStream))
                {
                    // Create PDF renderer
                    using (var pdfDocument = PresentationToPdfConverter.Convert(presentation))
                    {
                        pdfDocument.Save(outputStream);
                    }
                }
                return outputStream.ToArray();
            }
        }

        /// <summary>
        /// Merge two PDFs into one using Syncfusion
        /// </summary>
        private byte[] MergePdfs(byte[] pdf1, byte[] pdf2)
        {
            // Keep streams open until after save - Syncfusion requires streams to remain open
            MemoryStream stream1 = null;
            MemoryStream stream2 = null;
            PdfLoadedDocument document1 = null;
            PdfLoadedDocument document2 = null;

            try
            {
                using (var outputStream = new MemoryStream())
                {
                    using (var finalDocument = new PdfDocument())
                    {
                        // Load first PDF (original document) - keep stream open
                        stream1 = new MemoryStream(pdf1);
                        document1 = new PdfLoadedDocument(stream1);

                        // Import all pages from first PDF
                        PdfDocumentBase.Merge(finalDocument, document1);

                        // Load second PDF (workflow summary) - keep stream open
                        stream2 = new MemoryStream(pdf2);
                        document2 = new PdfLoadedDocument(stream2);

                        // Import all pages from second PDF
                        PdfDocumentBase.Merge(finalDocument, document2);

                        // Save the merged document
                        finalDocument.Save(outputStream);
                    }

                    return outputStream.ToArray();
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"Error merging PDFs: {ex.Message}", ex);
                // If merge fails, return the summary PDF
                return pdf2;
            }
            finally
            {
                // Clean up - dispose in reverse order
                document2?.Close(true);
                document1?.Close(true);
                stream2?.Dispose();
                stream1?.Dispose();
            }
        }

        /// <summary>
        /// Extract blob name from full Azure URL
        /// </summary>
        private string ExtractBlobNameFromUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) return null;
            try
            {
                var uri = new Uri(url);
                // Remove the container name from path (first segment after host)
                var segments = uri.AbsolutePath.Split('/').Where(s => !string.IsNullOrEmpty(s)).ToArray();
                if (segments.Length > 1)
                {
                    return string.Join("/", segments.Skip(1));
                }
                return segments.FirstOrDefault();
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Generate HTML for workflow summary with RTL support for Arabic
        /// </summary>
        private string GenerateWorkflowSummaryHtml(WorkflowSummaryPdfDto data, string timezoneId)
        {
            // Create timezone info from database setting
            TimeZoneInfo targetTimeZone = GetTimeZoneFromId(timezoneId);
            var html = new StringBuilder();

            // Detect if current language is Arabic (RTL)
            var currentCulture = System.Threading.Thread.CurrentThread.CurrentUICulture;
            var isRtl = currentCulture.Name.StartsWith("ar");
            var direction = isRtl ? "rtl" : "ltr";
            var fontFamily = isRtl ? "'Segoe UI', 'Arial', 'Tahoma', sans-serif" : "'Segoe UI', Arial, sans-serif";
            var textAlign = isRtl ? "right" : "left";
            var marginDir = isRtl ? "margin-left" : "margin-right";

            // Localized labels
            var lblCreatedBy = L("CreatedBy");
            var lblCreationDate = L("CreationDate");
            var lblDepartment = L("Department");
            var lblCategory = L("Category");
            var lblDocumentType = L("DocumentType");
            var lblApprovalDate = L("ApprovalDate");
            var lblApprovalWorkflow = L("ApprovalWorkflow");
            var lblReviewWorkflow = L("ReviewWorkflow");
            var lblUser = L("User");
            var lblStatus = L("Status");
            var lblDateTime = L("DateTime");
            var lblComment = L("Comment");
            var lblAttachment = L("Attachment");
            var lblStage = L("Stage");
            var lblPending = L("Pending");
            var lblApproved = L("Approved");
            var lblRejected = L("Rejected");
            var lblConfirmed = L("Confirmed");
            var lblDeclined = L("Declined");
            var lblFileAttached = L("FileAttached");
            var lblGeneratedOn = L("GeneratedOn");
            var lblDocumentManagementSystem = L("DocumentManagementSystem");
            var lblVersion = L("Version");
            var lblDocumentNo = L("DocumentNo");

            html.Append($@"
<!DOCTYPE html>
<html dir='{direction}' lang='{currentCulture.TwoLetterISOLanguageName}'>
<head>
    <meta charset='UTF-8'>
    <style>
        * {{ margin: 0; padding: 0; box-sizing: border-box; }}
        body {{ font-family: {fontFamily}; padding: 30px; background: #fff; color: #333; direction: {direction}; text-align: {textAlign}; }}
        .header {{ display: flex; align-items: center; margin-bottom: 30px; padding-bottom: 20px; border-bottom: 3px solid #2196F3; flex-direction: {(isRtl ? "row-reverse" : "row")}; }}
        .status-icon {{ width: 60px; height: 60px; border-radius: 50%; display: flex; align-items: center; justify-content: center; {marginDir}: 20px; }}
        .status-approved {{ background: #4CAF50; }}
        .status-rejected {{ background: #f44336; }}
        .status-pending {{ background: #FF9800; }}
        .status-icon svg {{ width: 30px; height: 30px; fill: white; }}
        .doc-info h1 {{ font-size: 24px; color: #1a1a1a; margin-bottom: 5px; }}
        .doc-info p {{ color: #666; font-size: 14px; }}
        .doc-meta {{ display: grid; grid-template-columns: repeat(3, 1fr); gap: 15px; margin-bottom: 30px; background: #f8f9fa; padding: 20px; border-radius: 8px; }}
        .meta-item {{ }}
        .meta-label {{ font-size: 11px; color: #888; text-transform: uppercase; letter-spacing: 0.5px; }}
        .meta-value {{ font-size: 14px; color: #333; font-weight: 500; margin-top: 3px; }}
        .section {{ margin-bottom: 25px; }}
        .section-title {{ font-size: 16px; font-weight: 600; color: #1a1a1a; margin-bottom: 15px; padding-bottom: 8px; border-bottom: 2px solid #e0e0e0; display: flex; align-items: center; flex-direction: {(isRtl ? "row-reverse" : "row")}; }}
        .section-title svg {{ width: 20px; height: 20px; {marginDir}: 10px; fill: #2196F3; }}
        .workflow-table {{ width: 100%; border-collapse: collapse; }}
        .workflow-table th {{ background: #f5f5f5; padding: 12px 15px; text-align: {textAlign}; font-size: 12px; font-weight: 600; color: #555; text-transform: uppercase; border-bottom: 2px solid #ddd; }}
        .workflow-table td {{ padding: 12px 15px; border-bottom: 1px solid #eee; font-size: 13px; text-align: {textAlign}; }}
        .workflow-table tr:hover {{ background: #fafafa; }}
        .status-badge {{ display: inline-block; padding: 4px 12px; border-radius: 20px; font-size: 11px; font-weight: 600; text-transform: uppercase; }}
        .badge-approved {{ background: #e8f5e9; color: #2e7d32; }}
        .badge-rejected {{ background: #ffebee; color: #c62828; }}
        .badge-pending {{ background: #fff3e0; color: #ef6c00; }}
        .badge-confirmed {{ background: #e3f2fd; color: #1565c0; }}
        .comment-text {{ color: #666; font-style: italic; max-width: 200px; }}
        .attachment-icon {{ color: #2196F3; font-size: 12px; }}
        .footer {{ margin-top: 30px; padding-top: 20px; border-top: 1px solid #eee; text-align: center; color: #888; font-size: 11px; }}
        .stage-header {{ background: #e3f2fd !important; }}
        .stage-header td {{ font-weight: 600; color: #1565c0; }}
    </style>
</head>
<body>");

            // Header with status icon
            var statusClass = data.StatusCode == 2 ? "status-approved" : (data.StatusCode == 3 ? "status-rejected" : "status-pending");
            var statusIcon = data.StatusCode == 2
                ? "<svg viewBox='0 0 24 24'><path d='M9 16.17L4.83 12l-1.42 1.41L9 19 21 7l-1.41-1.41z'/></svg>"
                : (data.StatusCode == 3
                    ? "<svg viewBox='0 0 24 24'><path d='M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z'/></svg>"
                    : "<svg viewBox='0 0 24 24'><path d='M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm-2 15l-5-5 1.41-1.41L10 14.17l7.59-7.59L19 8l-9 9z'/></svg>");

            // Localized status text
            var localizedStatus = data.StatusCode == 2 ? lblApproved : (data.StatusCode == 3 ? lblRejected : lblPending);

            html.Append($@"
    <div class='header'>
        <div class='status-icon {statusClass}'>{statusIcon}</div>
        <div class='doc-info'>
            <h1>{System.Web.HttpUtility.HtmlEncode(data.DocumentName)}</h1>
            <p>{lblDocumentNo} #{System.Web.HttpUtility.HtmlEncode(data.DocumentNumber ?? "N/A")} | {lblVersion}: {System.Web.HttpUtility.HtmlEncode(data.Version ?? "1.0")} | {lblStatus}: <strong>{localizedStatus}</strong></p>
        </div>
    </div>");

            // Document metadata
            html.Append($@"
    <div class='doc-meta'>
        <div class='meta-item'>
            <div class='meta-label'>{lblCreatedBy}</div>
            <div class='meta-value'>{System.Web.HttpUtility.HtmlEncode(data.CreatedBy)}</div>
        </div>
        <div class='meta-item'>
            <div class='meta-label'>{lblCreationDate}</div>
            <div class='meta-value'>{FormatDateWithTimezone(data.CreationTime, targetTimeZone)}</div>
        </div>
        <div class='meta-item'>
            <div class='meta-label'>{lblDepartment}</div>
            <div class='meta-value'>{System.Web.HttpUtility.HtmlEncode(data.Department ?? "N/A")}</div>
        </div>
        <div class='meta-item'>
            <div class='meta-label'>{lblCategory}</div>
            <div class='meta-value'>{System.Web.HttpUtility.HtmlEncode(data.DocumentCategory ?? "N/A")}</div>
        </div>
        <div class='meta-item'>
            <div class='meta-label'>{lblDocumentType}</div>
            <div class='meta-value'>{System.Web.HttpUtility.HtmlEncode(data.DocumentType ?? "N/A")}</div>
        </div>
        <div class='meta-item'>
            <div class='meta-label'>{lblApprovalDate}</div>
            <div class='meta-value'>{(data.ApprovalDate.HasValue ? FormatDateWithTimezone(data.ApprovalDate.Value, targetTimeZone) : lblPending)}</div>
        </div>
    </div>");

            // Approval Workflow Section
            if (data.ApprovalWorkflow.Any())
            {
                html.Append($@"
    <div class='section'>
        <div class='section-title'>
            <svg viewBox='0 0 24 24'><path d='M12 1L3 5v6c0 5.55 3.84 10.74 9 12 5.16-1.26 9-6.45 9-12V5l-9-4zm-2 16l-4-4 1.41-1.41L10 14.17l6.59-6.59L18 9l-8 8z'/></svg>
            {lblApprovalWorkflow.ToUpper()}
        </div>
        <table class='workflow-table'>
            <thead>
                <tr>
                    <th>{lblUser}</th>
                    <th>{lblStatus}</th>
                    <th>{lblDateTime}</th>
                    <th>{lblComment}</th>
                    <th>{lblAttachment}</th>
                </tr>
            </thead>
            <tbody>");

                int? currentStage = null;
                foreach (var p in data.ApprovalWorkflow)
                {
                    // Add stage header if stage changed
                    if (p.StageNumber.HasValue && p.StageNumber != currentStage)
                    {
                        currentStage = p.StageNumber;
                        html.Append($@"
                <tr class='stage-header'>
                    <td colspan='5'>{lblStage} {p.StageNumber}: {System.Web.HttpUtility.HtmlEncode(p.StageName ?? $"{lblStage} {p.StageNumber}")}</td>
                </tr>");
                    }

                    var badgeClass = p.StatusCode == 1 ? "badge-approved" : (p.StatusCode == 2 ? "badge-rejected" : "badge-pending");
                    var localizedParticipantStatus = p.StatusCode == 1 ? lblApproved : (p.StatusCode == 2 ? lblDeclined : lblPending);
                    html.Append($@"
                <tr>
                    <td>
                        <strong>{System.Web.HttpUtility.HtmlEncode(p.UserName)}</strong><br/>
                        <small style='color:#888'>{System.Web.HttpUtility.HtmlEncode(p.Email)}</small>
                    </td>
                    <td><span class='status-badge {badgeClass}'>{localizedParticipantStatus}</span></td>
                    <td>{(p.ActionDate.HasValue ? FormatDateWithTimezone(p.ActionDate.Value, targetTimeZone) : "-")}</td>
                    <td class='comment-text'>{System.Web.HttpUtility.HtmlEncode(p.Comment ?? "-")}</td>
                    <td>{(p.HasAttachment ? $"<span class='attachment-icon'>📎 {lblFileAttached}</span>" : "-")}</td>
                </tr>");
                }

                html.Append(@"
            </tbody>
        </table>
    </div>");
            }

            // Review Workflow Section
            if (data.ReviewWorkflow.Any())
            {
                html.Append($@"
    <div class='section'>
        <div class='section-title'>
            <svg viewBox='0 0 24 24'><path d='M12 4.5C7 4.5 2.73 7.61 1 12c1.73 4.39 6 7.5 11 7.5s9.27-3.11 11-7.5c-1.73-4.39-6-7.5-11-7.5zM12 17c-2.76 0-5-2.24-5-5s2.24-5 5-5 5 2.24 5 5-2.24 5-5 5zm0-8c-1.66 0-3 1.34-3 3s1.34 3 3 3 3-1.34 3-3-1.34-3-3-3z'/></svg>
            {lblReviewWorkflow.ToUpper()}
        </div>
        <table class='workflow-table'>
            <thead>
                <tr>
                    <th>{lblUser}</th>
                    <th>{lblStatus}</th>
                    <th>{lblDateTime}</th>
                    <th>{lblComment}</th>
                    <th>{lblAttachment}</th>
                </tr>
            </thead>
            <tbody>");

                foreach (var p in data.ReviewWorkflow)
                {
                    var badgeClass = p.StatusCode == 1 ? "badge-confirmed" : (p.StatusCode == 2 ? "badge-rejected" : "badge-pending");
                    var localizedReviewStatus = p.StatusCode == 1 ? lblConfirmed : (p.StatusCode == 2 ? lblDeclined : lblPending);
                    html.Append($@"
                <tr>
                    <td>
                        <strong>{System.Web.HttpUtility.HtmlEncode(p.UserName)}</strong><br/>
                        <small style='color:#888'>{System.Web.HttpUtility.HtmlEncode(p.Email)}</small>
                    </td>
                    <td><span class='status-badge {badgeClass}'>{localizedReviewStatus}</span></td>
                    <td>{(p.ActionDate.HasValue ? FormatDateWithTimezone(p.ActionDate.Value, targetTimeZone) : "-")}</td>
                    <td class='comment-text'>{System.Web.HttpUtility.HtmlEncode(p.Comment ?? "-")}</td>
                    <td>{(p.HasAttachment ? $"<span class='attachment-icon'>📎 {lblFileAttached}</span>" : "-")}</td>
                </tr>");
                }

                html.Append(@"
            </tbody>
        </table>
    </div>");
            }

            // Footer - convert current time to configured timezone
            var footerDateTime = FormatDateWithTimezone(DateTime.UtcNow, targetTimeZone);
            html.Append($@"
    <div class='footer'>
        <p>{lblGeneratedOn} {footerDateTime} | {lblDocumentManagementSystem}</p>
    </div>
</body>
</html>");

            return html.ToString();
        }

        /// <summary>
        /// Convert HTML to PDF using Syncfusion HtmlConverter
        /// </summary>
        private async Task<byte[]> GeneratePdfFromHtml(string htmlContent)
        {
            return await Task.Run(() =>
            {
                try
                {
                    // Initialize the HTML to PDF converter with Blink rendering engine
                    var htmlConverter = new HtmlToPdfConverter(HtmlRenderingEngine.Blink);

                    // Set converter settings
                    var blinkConverterSettings = new BlinkConverterSettings
                    {
                        // Set page margins
                        Margin = new Syncfusion.Pdf.Graphics.PdfMargins
                        {
                            Top = 20,
                            Bottom = 20,
                            Left = 20,
                            Right = 20
                        },
                        // Set page size
                        PdfPageSize = Syncfusion.Pdf.PdfPageSize.A4,
                        // Enable background
                        EnableJavaScript = true,
                        // Set viewport size for proper rendering
                        ViewPortSize = new Syncfusion.Drawing.Size(1024, 0)
                    };

                    htmlConverter.ConverterSettings = blinkConverterSettings;

                    // Convert HTML string to PDF
                    using (var pdfDocument = htmlConverter.Convert(htmlContent, ""))
                    {
                        using (var outputStream = new MemoryStream())
                        {
                            pdfDocument.Save(outputStream);
                            return outputStream.ToArray();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.Error($"Syncfusion HTML to PDF failed: {ex.Message}. Falling back to Puppeteer.");
                    // Fallback to Puppeteer if Syncfusion fails
                    return GeneratePdfFromHtmlWithPuppeteer(htmlContent).Result;
                }
            });
        }

        /// <summary>
        /// Fallback: Convert HTML to PDF using PuppeteerSharp
        /// </summary>
        private async Task<byte[]> GeneratePdfFromHtmlWithPuppeteer(string htmlContent)
        {
            try
            {
                // Download Chromium browser if not already downloaded
                var browserFetcher = new BrowserFetcher();
                await browserFetcher.DownloadAsync();

                // Launch headless browser
                await using var browser = await Puppeteer.LaunchAsync(new LaunchOptions
                {
                    Headless = true,
                    Args = new[] { "--no-sandbox", "--disable-setuid-sandbox" }
                });

                await using var page = await browser.NewPageAsync();

                // Set content
                await page.SetContentAsync(htmlContent);

                // Wait for content to be fully loaded
                await page.WaitForNetworkIdleAsync();

                // Generate PDF
                var pdfOptions = new PdfOptions
                {
                    Format = PaperFormat.A4,
                    PrintBackground = true,
                    Landscape = false,
                    MarginOptions = new MarginOptions
                    {
                        Top = "20px",
                        Bottom = "20px",
                        Left = "20px",
                        Right = "20px"
                    }
                };

                return await page.PdfDataAsync(pdfOptions);
            }
            catch (Exception ex)
            {
                Logger.Error($"Puppeteer HTML to PDF also failed: {ex.Message}");
                throw new UserFriendlyException(L("PdfGenerationFailed"));
            }
        }

        /// <summary>
        /// Get status text from status code
        /// </summary>
        private string GetStatusText(int? status)
        {
            return status switch
            {
                1 => "Pending",
                2 => "Approved",
                3 => "Rejected",
                4 => "Draft",
                5 => "Obsolete",
                _ => "Unknown"
            };
        }

        /// <summary>
        /// Get participant status text based on status code and workflow type
        /// </summary>
        private string GetParticipantStatusText(int? status, int? workflowType)
        {
            if (!status.HasValue) return "PENDING";

            // WorkflowStepType: 1=Approval, 2=Acknowledgement, 3=Review, 4=ESign
            if (workflowType == 3) // Review
            {
                return status switch
                {
                    1 => "CONFIRMED",
                    2 => "DECLINED",
                    _ => "PENDING"
                };
            }

            return status switch
            {
                1 => "APPROVED",
                2 => "DECLINED",
                _ => "PENDING"
            };
        }

        /// <summary>
        /// Get TimeZoneInfo from timezone ID (supports both Windows and Linux IDs)
        /// </summary>
        private TimeZoneInfo GetTimeZoneFromId(string timezoneId)
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(timezoneId);
            }
            catch
            {
                // Try common mappings
                try
                {
                    // Windows to Linux mapping for common timezones
                    var mapping = new Dictionary<string, string>
                    {
                        { "Arab Standard Time", "Asia/Riyadh" },
                        { "Arabian Standard Time", "Asia/Dubai" },
                        { "UTC", "Etc/UTC" }
                    };

                    if (mapping.ContainsKey(timezoneId))
                    {
                        return TimeZoneInfo.FindSystemTimeZoneById(mapping[timezoneId]);
                    }
                }
                catch { }

                // Default fallback to UTC+3 (Saudi Arabia)
                return TimeZoneInfo.CreateCustomTimeZone("AST", TimeSpan.FromHours(3), "Arabian Standard Time", "Arabian Standard Time");
            }
        }

        /// <summary>
        /// Format date converting from UTC to local timezone from database settings
        /// </summary>
        private string FormatDateWithTimezone(DateTime utcDate, TimeZoneInfo targetTimeZone)
        {
            try
            {
                // If the date is already local (Kind = Local or Unspecified), assume it's UTC
                DateTime utcDateTime = utcDate.Kind == DateTimeKind.Utc
                    ? utcDate
                    : DateTime.SpecifyKind(utcDate, DateTimeKind.Utc);

                // Convert to local timezone
                DateTime localDateTime = TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, targetTimeZone);

                // Format with invariant culture for consistent output: "22-Jan-2026 15:30"
                return localDateTime.ToString("dd-MMM-yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            }
            catch
            {
                // Fallback: just format the date as-is with invariant culture
                return utcDate.ToString("dd-MMM-yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            }
        }

        #endregion

        #region ONLYOFFICE / WOPI Integration

        /// <summary>
        /// Get file information for WOPI CheckFileInfo endpoint
        /// </summary>
        public async Task<GRC.Wopi.Dtos.WopiFileInfoDto> GetWopiFileInfoAsync(int fileId)
        {
            var projectFile = await _projectFileRepository.GetAll()
               // .Include(f => f.CreatorUser)
                .FirstOrDefaultAsync(f => f.Id == fileId);

            if (projectFile == null)
            {
                throw new Abp.UI.UserFriendlyException(L("FileNotFound"));
            }

            var currentUserId = AbpSession.UserId;
            var currentUser = currentUserId.HasValue
                ? await _lookup_userRepository.FirstOrDefaultAsync(currentUserId.Value)
                : null;

            var canEdit = await CanUserEditDocumentAsync(fileId, currentUserId);
            var fileSize = projectFile.FileSize ;

            return new GRC.Wopi.Dtos.WopiFileInfoDto
            {
                BaseFileName = projectFile.FileName ?? projectFile.DocumentName ?? "Document",
                Size = fileSize,
                Version = projectFile.LastModificationTime?.Ticks.ToString() ?? projectFile.CreationTime.Ticks.ToString(),
                OwnerId = projectFile.CreatorUserId?.ToString() ?? "0",
                UserId = currentUserId?.ToString() ?? "0",
                UserFriendlyName = currentUser?.FullName ?? currentUser?.UserName ?? "Anonymous",
                UserCanWrite = canEdit,
                ReadOnly = !canEdit,
                UserCanRename = canEdit,
                SupportsUpdate = true,
                SupportsLocks = true,
                SupportsGetLock = true,
                SupportsRename = canEdit,
                SupportsDeleteFile = canEdit,
                LastModifiedTime = (projectFile.LastModificationTime ?? projectFile.CreationTime).ToString("o")
            };
        }

        /// <summary>
        /// Get file content bytes for WOPI GetFile endpoint
        /// </summary>
        public async Task<byte[]> GetWopiFileContentAsync(int fileId)
        {
            var projectFile = await _projectFileRepository.FirstOrDefaultAsync(fileId);

            if (projectFile == null)
            {
                throw new Abp.UI.UserFriendlyException(L("FileNotFound"));
            }

            // Scenario 1: Legacy - File stored as Bytes in database
            if (projectFile.Bytes != null && projectFile.Bytes.Length > 0)
            {
                return projectFile.Bytes;
            }

            // Scenario 2: New - FilePath exists (encrypted), need to decrypt and download from Azure
            if (!string.IsNullOrEmpty(projectFile.FilePath))
            {
                try
                {
                    var container = await _blobMethods.SetUpContainer();
                    var decryptedPath = Abp.Runtime.Security.SimpleStringCipher.Instance.Decrypt(projectFile.FilePath);
                    var result = await _blobMethods.DownloadToByteArray(container, decryptedPath);

                    if (result != null && result.Item1 != null)
                    {
                        return result.Item1;
                    }
                }
                catch (Exception ex)
                {
                    Logger.Error($"Failed to download file from Azure: {ex.Message}", ex);
                }
            }

            // Scenario 3: Try using RecordId pattern (DocumentManagement/{RecordId}/{FileName}{FileExtension})
            if (projectFile.RecordId != null || !string.IsNullOrEmpty(projectFile.FileName))
            {
                try
                {
                    var container = await _blobMethods.SetUpContainer();
                    var recordId = projectFile.RecordId ?? projectFile.Id;
                    var directory = "DocumentManagement/" + recordId + "/";
                    var fileName = projectFile.FileName + (projectFile.FileExtension ?? "");

                    var result = await _blobMethods.DownloadToByteArray(container, directory, fileName);

                    if (result != null && result.Length > 0)
                    {
                        return result;
                    }

                    // Fallback: try with document's own Id if RecordId failed
                    if (projectFile.RecordId != null)
                    {
                        var fallbackDirectory = "DocumentManagement/" + projectFile.Id + "/";
                        result = await _blobMethods.DownloadToByteArray(container, fallbackDirectory, fileName);
                        if (result != null && result.Length > 0)
                        {
                            return result;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.Error($"Failed to download file using RecordId pattern: {ex.Message}", ex);
                }
            }

            throw new Abp.UI.UserFriendlyException(L("FileContentNotFound"));
        }

        /// <summary>
        /// Update file content for WOPI PutFile endpoint
        /// </summary>
        public async Task UpdateWopiFileContentAsync(int fileId, byte[] content)
        {
            var projectFile = await _projectFileRepository.FirstOrDefaultAsync(fileId);

            if (projectFile == null)
            {
                throw new Abp.UI.UserFriendlyException(L("FileNotFound"));
            }

            // Check permissions
            var canEdit = await CanUserEditDocumentAsync(fileId, AbpSession.UserId);
            if (!canEdit)
            {
                throw new Abp.UI.UserFriendlyException(L("YouDontHavePermissionToEditThisFile"));
            }

            try
            {
                // Upload to Azure Blob Storage using correct pattern: DocumentManagement/{RecordId}/{FileName}{FileExtension}
                var container = await _blobMethods.SetUpContainer();
                var recordId = projectFile.RecordId ?? projectFile.Id;
                var blobName = "DocumentManagement/" + recordId + "/" + projectFile.FileName + (projectFile.FileExtension ?? "");

                // Use UploadFromByteArray method (SetUpContainer sets the internal CloudBlobContainer)
                await _blobMethods.UploadFromByteArray(content, blobName, projectFile.ContentType ?? "application/octet-stream");

                // Update file record
                projectFile.FilePath = Abp.Runtime.Security.SimpleStringCipher.Instance.Encrypt(blobName);
                projectFile.FileSize = content.Length;
                projectFile.LastModificationTime = DateTime.UtcNow;
                projectFile.LastModifierUserId = AbpSession.UserId;

                // Clear legacy bytes if any
                projectFile.Bytes = null;

                await _projectFileRepository.UpdateAsync(projectFile);
                await CurrentUnitOfWork.SaveChangesAsync();

                Logger.Info($"File {fileId} updated successfully by user {AbpSession.UserId}");
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to update file content: {ex.Message}", ex);
                throw new Abp.UI.UserFriendlyException(L("FailedToSaveFile"));
            }
        }

        /// <summary>
        /// Handle ONLYOFFICE callback when document is saved
        /// </summary>
        public async Task<GRC.Wopi.Dtos.OnlyOfficeCallbackResponseDto> HandleOnlyOfficeCallbackAsync(int fileId, GRC.Wopi.Dtos.OnlyOfficeCallbackDto callback)
        {
            try
            {
                Logger.Info($"ONLYOFFICE callback for file {fileId}, status: {callback.Status}");

                // Status codes:
                // 0 - no document with the key identifier could be found
                // 1 - document is being edited
                // 2 - document is ready for saving (user closed editor)
                // 3 - document saving error
                // 4 - document is closed with no changes
                // 6 - document is being edited, but the current document state is saved (force save)
                // 7 - error has occurred while force save

                if (callback.Status == 2 || callback.Status == 6)
                {
                    // Document needs to be saved
                    if (!string.IsNullOrEmpty(callback.Url))
                    {
                        using (var httpClient = new System.Net.Http.HttpClient())
                        {
                            var documentBytes = await httpClient.GetByteArrayAsync(callback.Url);
                            await UpdateWopiFileContentAsync(fileId, documentBytes);
                        }
                    }
                }

                return new GRC.Wopi.Dtos.OnlyOfficeCallbackResponseDto { Error = 0 };
            }
            catch (Exception ex)
            {
                Logger.Error($"Error handling ONLYOFFICE callback: {ex.Message}", ex);
                return new GRC.Wopi.Dtos.OnlyOfficeCallbackResponseDto { Error = 1 };
            }
        }

        /// <summary>
        /// Get editor configuration for ONLYOFFICE Document Server
        /// </summary>
        public async Task<GRC.Wopi.Dtos.OnlyOfficeEditorConfigDto> GetOnlyOfficeEditorConfigAsync(int fileId)
        {
            var projectFile = await _projectFileRepository.GetAll()
             //   .Include(f => f.CreatorUser)
                .FirstOrDefaultAsync(f => f.Id == fileId);

            if (projectFile == null)
            {
                throw new Abp.UI.UserFriendlyException(L("FileNotFound"));
            }

            var currentUser = await _lookup_userRepository.FirstOrDefaultAsync(AbpSession.UserId.Value);
            var canEdit = await CanUserEditDocumentAsync(fileId, AbpSession.UserId);
            var documentKey = await GenerateDocumentKeyAsync(fileId);

            // Determine document type based on extension
            var extension = (projectFile.FileExtension ?? Path.GetExtension(projectFile.FileName) ?? "").TrimStart('.').ToLower();
            var (fileType, documentType) = GetOnlyOfficeDocumentType(extension);

            return new GRC.Wopi.Dtos.OnlyOfficeEditorConfigDto
            {
                DocumentId = fileId,
                FileName = projectFile.FileName ?? projectFile.DocumentName ?? "Document",
                FileExtension = extension,
                FileType = fileType,
                DocumentType = documentType,
                DocumentKey = documentKey,
                CanEdit = canEdit,
                UserId = AbpSession.UserId?.ToString() ?? "0",
                UserName = currentUser?.FullName ?? currentUser?.UserName ?? "Anonymous"
            };
        }

        /// <summary>
        /// Generate a unique document key for ONLYOFFICE
        /// The key must change when document content changes
        /// </summary>
        public async Task<string> GenerateDocumentKeyAsync(int fileId)
        {
            var projectFile = await _projectFileRepository.FirstOrDefaultAsync(fileId);
            if (projectFile == null)
            {
                throw new Abp.UI.UserFriendlyException(L("FileNotFound"));
            }

            // Use file ID + last modification time to generate unique key
            var timestamp = projectFile.LastModificationTime ?? projectFile.CreationTime;
            var keySource = $"{fileId}_{timestamp.Ticks}_{projectFile.TenantId}";

            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(keySource));
                return Convert.ToBase64String(hash).Replace("+", "-").Replace("/", "_").Substring(0, 20);
            }
        }

        /// <summary>
        /// Check if current user can edit the document
        /// </summary>
        private async Task<bool> CanUserEditDocumentAsync(int fileId, long? userId)
        {
            if (!userId.HasValue)
            {
                return false;
            }

            var projectFile = await _projectFileRepository.FirstOrDefaultAsync(fileId);
            if (projectFile == null)
            {
                return false;
            }

            // Creator can always edit
            if (projectFile.CreatorUserId == userId)
            {
                return true;
            }

            // Check if document is in draft/pending status (not locked by workflow)
            // ResolutionStatus: 1=Pending, 2=Approved, 3=Rejected, 4=Draft
            if (projectFile.ResolutionStatus == 2) // Approved - read only
            {
                return false;
            }

            // Allow editing for draft/pending documents
            return projectFile.ResolutionStatus == 1 || projectFile.ResolutionStatus == 4;
        }

        /// <summary>
        /// Get ONLYOFFICE document type based on file extension
        /// </summary>
        private (string fileType, string documentType) GetOnlyOfficeDocumentType(string extension)
        {
            switch (extension.ToLower())
            {
                // Word documents
                case "doc":
                case "docx":
                case "docm":
                case "dot":
                case "dotx":
                case "dotm":
                case "odt":
                case "rtf":
                case "txt":
                case "html":
                case "htm":
                case "pdf":
                    return (extension, "word");

                // Excel spreadsheets
                case "xls":
                case "xlsx":
                case "xlsm":
                case "xlsb":
                case "xlt":
                case "xltx":
                case "xltm":
                case "ods":
                case "csv":
                    return (extension, "cell");

                // PowerPoint presentations
                case "pps":
                case "ppsx":
                case "ppsm":
                case "ppt":
                case "pptx":
                case "pptm":
                case "pot":
                case "potx":
                case "potm":
                case "odp":
                    return (extension, "slide");

                default:
                    return (extension, "word");
            }
        }

        #endregion

    }
}