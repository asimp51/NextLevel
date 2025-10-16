using GRC.DocumentControl;
using Abp.Organizations;
using GRC.Authorization.Users;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.DocumentControl.Exporting;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using GRC.MultiTenancy;
using System.IO;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using GRC.StoreProcedure;
using Abp.Authorization.Users;
using GRC.Authorization.Roles;
using GRC.MRM;
using GRC.Authorization.Users.Dto;
using GRC.WorkManagement.Dtos;
using GRC.WorkManagement;
using GRC.MOC;
using GRC.MOC.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using Abp.Domain.Uow;
using Abp.Net.Mail;
using GRC.Notifications;
using GRC.LookUps.Dtos;
using GRC.LookUps;
using Abp.Timing;
using Microsoft.WindowsAzure.Storage.Blob;
using System.Collections;
using GRC.FileStorage;
using System.Net.Http.Headers;
using static Abp.Zero.Configuration.AbpZeroSettingNames;
using GRC.MRM.Dtos;
using Newtonsoft.Json;
using Org.BouncyCastle.Utilities;
using PayPalCheckoutSdk.Orders;
using NPOI.HPSF;
using NPOI.SS.Formula.Functions;

namespace GRC.DocumentControl
{
    [AbpAuthorize(AppPermissions.Pages_DocumentManagements)]
    public class DocumentManagementsAppService : GRCAppServiceBase, IDocumentManagementsAppService
    {
        private readonly IRepository<DocumentManagement> _documentManagementRepository;
        private readonly IDocumentManagementsExcelExporter _documentManagementsExcelExporter;
        private readonly IRepository<DisposalMethod, int> _lookup_disposalMethodRepository;
        private readonly IRepository<DocumentType, int> _lookup_documentTypeRepository;
        private readonly IRepository<DocumentCategory, int> _lookup_documentCategoryRepository;
        private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly TenantManager _tenantManager;
        private readonly IHostEnvironment _env;
        private readonly IBlobMethods _blobMethods;

        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IRepository<DocumentViewRight> _documentViewRightRepository;
        private readonly IRepository<DocumentChangeRight> _documentChangeRightRepository;
        private readonly IRepository<DocumentManagementReviewer> _documentManagementReviewerRepository;
        private readonly IStoreProcedureRepository _storeProcedureRepository;
        private readonly IRepository<UserRole, long> _userRoleRepository;
        private readonly IRepository<Role> _roleRepository;
        private readonly IRepository<Todolist> _todolistRepository;
        private readonly IRepository<ProjectFileWorkflow> _projectFileWorkflowRepository;
        private readonly IRepository<ProjectFile> _projectFileRepository;
        private readonly IRepository<Project, int> _lookup_projectRepository;
        private readonly IRepository<ManagementOfChange> _managementOfChangeRepository;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IRepository<ProjectAssignee> _projectAssigneeRepository;
        private readonly IEmailSender _emailSender;
        private readonly IUserEmailer _userEmailer;
        private readonly IAppNotifier _appNotifier;
        private readonly UserManager _userManager;
        private readonly IRepository<MRM.TaskStatus> _taskStatusRepository;
        private readonly IRepository<TaskPriority> _taskPriorityRepository;
        private readonly IRepository<Weekday> _weekdayRepository;
        private readonly IRepository<TodoAssignee> _todoAssigneeRepository;

        public DocumentManagementsAppService(IRepository<TodoAssignee> todoAssigneeRepository, IBlobMethods blobMethods, IRepository<Weekday> weekdayRepository, IRepository<ProjectAssignee> projectAssigneeRepository, IRepository<TaskPriority> taskPriorityRepository, IRepository<MRM.TaskStatus> taskStatusRepository, IUnitOfWorkManager unitOfWorkManager, IRepository<ManagementOfChange> managementOfChangeRepository, IRepository<Project, int> lookup_projectRepository, IRepository<ProjectFile> projectFileRepository, IRepository<ProjectFileWorkflow> projectFileWorkflowRepository, IRepository<Todolist> todolistRepository, IRepository<Role> roleRepository, IRepository<UserRole, long> userRoleRepository, IStoreProcedureRepository storeProcedureRepository, IRepository<DocumentManagementReviewer> documentManagementReviewerRepository, IRepository<DocumentChangeRight> documentChangeRightRepository, IRepository<DocumentViewRight> documentViewRightRepository, IHttpContextAccessor httpContextAccessor, TenantManager tenantManager, IHostEnvironment env, IRepository<DocumentManagement> documentManagementRepository, IDocumentManagementsExcelExporter documentManagementsExcelExporter, IRepository<DisposalMethod, int> lookup_disposalMethodRepository, IRepository<DocumentType, int> lookup_documentTypeRepository, IRepository<DocumentCategory, int> lookup_documentCategoryRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<User, long> lookup_userRepository)
        {
            _todoAssigneeRepository = todoAssigneeRepository;
            _blobMethods = blobMethods;
            _weekdayRepository = weekdayRepository;
            _taskStatusRepository = taskStatusRepository;
            _taskPriorityRepository = taskPriorityRepository;
            _projectAssigneeRepository = projectAssigneeRepository;
            _documentManagementRepository = documentManagementRepository;
            _documentManagementsExcelExporter = documentManagementsExcelExporter;
            _lookup_disposalMethodRepository = lookup_disposalMethodRepository;
            _lookup_documentTypeRepository = lookup_documentTypeRepository;
            _lookup_documentCategoryRepository = lookup_documentCategoryRepository;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;
            _lookup_userRepository = lookup_userRepository;
            _lookup_projectRepository = lookup_projectRepository;
            _documentChangeRightRepository = documentChangeRightRepository;
            _documentViewRightRepository = documentViewRightRepository;
            _documentManagementReviewerRepository = documentManagementReviewerRepository;
            _env = env;
            _tenantManager = tenantManager;
            _httpContextAccessor = httpContextAccessor;
            _storeProcedureRepository = storeProcedureRepository;
            _userRoleRepository = userRoleRepository;
            _roleRepository = roleRepository;
            _todolistRepository = todolistRepository;
            _projectFileWorkflowRepository = projectFileWorkflowRepository;
            _projectFileRepository = projectFileRepository;
            _managementOfChangeRepository = managementOfChangeRepository;
            _unitOfWorkManager = unitOfWorkManager;

        }

        public async Task<PagedResultDto<GetDocumentManagementForViewDto>> GetAll(GetAllDocumentManagementsInput input)
        {
            if (await UserManager.IsInRoleAsync(await UserManager.FindByIdAsync(AbpSession.UserId.ToString()), "Admin"))
            {
                var filteredDocumentManagements = _projectFileRepository.GetAll()
        //  .Include(e => e.DisposalMethodFk)
        //  .Include(e => e.DocumentTypeFk)
        //  .Include(e => e.DocumentCategoryFk)
        //  .Include(e => e.OrganizationUnitFk)
        //  .Include(e => e.ProjectFileWorkflows)
        // .Include(e=>e.DocumentManagementReviewers)
        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.DocumentName.Contains(input.Filter) || e.DocumentNo.Contains(input.Filter))
        .WhereIf(!string.IsNullOrWhiteSpace(input.DocumentNameFilter), e => e.DocumentName == input.DocumentNameFilter)
        .WhereIf(input.DocumentTypeDocumentTypeNameFilter != null, e => e.DocumentTypeId == input.DocumentTypeDocumentTypeNameFilter)
        .WhereIf(input.DocumentCategoryDocumentCategoryNameFilter != null, e => e.DocumentCategoryId == input.DocumentCategoryDocumentCategoryNameFilter)
        .WhereIf(!string.IsNullOrWhiteSpace(input.organizationUnitDisplayName), e => e.OrganizationUnitFk.DisplayName.Contains(input.organizationUnitDisplayName))
         .WhereIf(input.OrganizationUnitDisplayNameFilter != null, e => e.OrganizationUnitId == input.OrganizationUnitDisplayNameFilter)

        .Where(c => (c.IsApproved == false && c.ResolutionStatus != 2 && c.ActiveFile == true && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document) || (c.CreatorUserId == AbpSession.UserId && c.ResolutionStatus != 2 && c.ActiveFile == true && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document || (c.ProjectFileWorkflows != null && c.ResolutionStatus != 2 && c.ActiveFile == true && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document && c.ProjectFileWorkflows.Any(c => c.UserId == AbpSession.UserId))));


                var pagedAndFilteredDocumentManagements = filteredDocumentManagements
                    .OrderBy(input.Sorting ?? "id asc")
                    .PageBy(input);

                var documentManagements = from o in pagedAndFilteredDocumentManagements
                                          join o1 in _lookup_disposalMethodRepository.GetAll() on o.DisposalMethodId equals o1.Id into j1
                                          from s1 in j1.DefaultIfEmpty()

                                          join o2 in _lookup_documentTypeRepository.GetAll() on o.DocumentTypeId equals o2.Id into j2
                                          from s2 in j2.DefaultIfEmpty()


                                          join o3 in _lookup_documentCategoryRepository.GetAll() on o.DocumentCategoryId equals o3.Id into j3
                                          from s3 in j3.DefaultIfEmpty()

                                          join o4 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o4.Id into j4
                                          from s4 in j4.DefaultIfEmpty()



                                          join o7 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o7.Id into j7
                                          from s7 in j7.DefaultIfEmpty()

                                          join o8 in _lookup_projectRepository.GetAll() on o.ProjectId equals o8.Id into j8
                                          from s8 in j8.DefaultIfEmpty()


                                          let Reviewer = (from pfw in _projectFileWorkflowRepository.GetAll()
                                                          join o51 in _lookup_userRepository.GetAll() on pfw.UserId equals o51.Id
                                                          where o.Id == pfw.ProjectFileId
                                                          select o51).ToList()

                                          let Reviewers = (from pfw in _projectFileWorkflowRepository.GetAll()
                                                           where o.Id == pfw.ProjectFileId
                                                           select pfw.UserId).ToList()


                                          select new GetDocumentManagementForViewDto()
                                          {
                                              DocumentManagement = new DocumentManagementDto
                                              {
                                                  CreatorUserId = o.CreatorUserId,
                                                  CreationTime = o.CreationTime,
                                                  DocumentName = o.DocumentName,
                                                  DocumentCategoryId = o.DocumentCategoryId,
                                                  DocumentTypeId = o.DocumentTypeId,
                                                  DocumentVersion = o.Version,
                                                  DocumentCode = o.DocumentCode,
                                                  DocumentNo = o.DocumentNo,
                                                  Id = o.Id,
                                                  IsApproved = o.IsApproved,
                                                  EffectiveDate = o.DueDate,
                                                  ResolutionStatus = o.ResolutionStatus,
                                              },
                                              DisposalMethodDisposalMethodName = s1 == null || s1.DisposalMethodName == null ? "" : s1.DisposalMethodName.ToString(),
                                              DocumentTypeDocumentTypeName = s2 == null || s2.DocumentTypeName == null ? "" : s2.DocumentTypeName.ToString(),
                                              DocumentCategoryDocumentCategoryName = s3 == null || s3.DocumentCategoryName == null ? "" : s3.DocumentCategoryName.ToString(),
                                              OrganizationUnitDisplayName = s4 == null || s4.DisplayName == null ? "" : s4.DisplayName.ToString(),


                                              UserName3 = s7 == null || s7.FullName == null ? "" : s7.FullName.ToString(),
                                              DocumentReviewersName = string.Join(",", Reviewers),
                                              ReviewerIds = Reviewers,
                                              Reviewers = ObjectMapper.Map<List<UserListDto>>(Reviewer),
                                          };

                var totalCount = await filteredDocumentManagements.CountAsync();

                return new PagedResultDto<GetDocumentManagementForViewDto>(
                    totalCount,
                    await documentManagements.ToListAsync()
                );

            }
            else
            {
                var claims = _httpContextAccessor.HttpContext.User.Claims;

                // Extract claims for Application_OrganizationUnits (array of numbers)
                var organizationUnitsClaims = claims
                    .Where(c => c.Type == "Application_OrganizationUnits")
                    .Select(c => JsonConvert.DeserializeObject<IEnumerable<long>>(c.Value))
                    .SelectMany(c => c);
                var parentOrganizationUnitsClaims = claims
                    .Where(c => c.Type == "Application_ParentOrganizationUnits")
                    .Select(c => JsonConvert.DeserializeObject<IEnumerable<long>>(c.Value))
                    .SelectMany(c => c);
                organizationUnitsClaims.Concat(parentOrganizationUnitsClaims).ToList();
                var parentOrganizationUnitClaims = claims
                   .Where(c => c.Type == "Application_UserParentOrganizationUnit")
                   .Select(c => Convert.ToInt64(c.Value));
                organizationUnitsClaims.Concat(parentOrganizationUnitClaims).ToList();


                // Extract claim for Application_OrganizationUnit (single number)
                var singleUnitClaims = claims
                    .Where(c => c.Type == "Application_OrganizationUnit")
                    .Select(c => Convert.ToInt64(c.Value));

                // Combine both lists
                var organizationUnitIds = organizationUnitsClaims.Concat(singleUnitClaims).ToList();
                //      using (_unitOfWorkManager.Current.EnableFilter("MayHaveOrganizationUnit"))
                //      {
                var filteredDocumentManagements = _projectFileRepository.GetAll()
                         //                 .Include(e => e.DisposalMethodFk)
                         //               .Include(e => e.DocumentTypeFk)
                         //             .Include(e => e.DocumentCategoryFk)
                         //           .Include(e => e.OrganizationUnitFk)
                         //         .Include(e => e.ProjectFileWorkflows)
                         // .Include(e=>e.DocumentManagementReviewers)
                         .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.DocumentName.Contains(input.Filter) || e.DocumentNo.Contains(input.Filter))
                         .WhereIf(!string.IsNullOrWhiteSpace(input.DocumentNameFilter), e => e.DocumentName == input.DocumentNameFilter)
                         .WhereIf(input.DocumentTypeDocumentTypeNameFilter != null, e => e.DocumentTypeId == input.DocumentTypeDocumentTypeNameFilter)
                         .WhereIf(input.DocumentCategoryDocumentCategoryNameFilter != null, e => e.DocumentCategoryId == input.DocumentCategoryDocumentCategoryNameFilter)
                         .WhereIf(input.OrganizationUnitDisplayNameFilter != null, e => e.OrganizationUnitId == input.OrganizationUnitDisplayNameFilter)
                         .WhereIf(!string.IsNullOrWhiteSpace(input.organizationUnitDisplayName), e => e.OrganizationUnitFk.DisplayName.Contains(input.organizationUnitDisplayName))
                         .Where(c => organizationUnitIds.Contains((long)c.OrganizationUnitId))
                         .Where(c => (c.IsApproved == false && c.ResolutionStatus != 2 && c.ActiveFile == true && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document && organizationUnitIds.Contains((long)c.OrganizationUnitId)) || (c.CreatorUserId == AbpSession.UserId && c.ResolutionStatus != 2 && c.ActiveFile == true && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document && organizationUnitIds.Contains((long)c.OrganizationUnitId)) || (c.ProjectFileWorkflows != null && c.ResolutionStatus != 2 && c.ActiveFile == true && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document && organizationUnitIds.Contains((long)c.OrganizationUnitId) && c.ProjectFileWorkflows.Any(c => c.UserId == AbpSession.UserId)));


                var pagedAndFilteredDocumentManagements = filteredDocumentManagements
                    .OrderBy(input.Sorting ?? "id asc")
                    .PageBy(input);

                var documentManagements = from o in pagedAndFilteredDocumentManagements
                                          join o1 in _lookup_disposalMethodRepository.GetAll() on o.DisposalMethodId equals o1.Id into j1
                                          from s1 in j1.DefaultIfEmpty()

                                          join o2 in _lookup_documentTypeRepository.GetAll() on o.DocumentTypeId equals o2.Id into j2
                                          from s2 in j2.DefaultIfEmpty()


                                          join o3 in _lookup_documentCategoryRepository.GetAll() on o.DocumentCategoryId equals o3.Id into j3
                                          from s3 in j3.DefaultIfEmpty()

                                          join o4 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o4.Id into j4
                                          from s4 in j4.DefaultIfEmpty()



                                          join o7 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o7.Id into j7
                                          from s7 in j7.DefaultIfEmpty()

                                          join o8 in _lookup_projectRepository.GetAll() on o.ProjectId equals o8.Id into j8
                                          from s8 in j8.DefaultIfEmpty()


                                          let Reviewer = (from pfw in _projectFileWorkflowRepository.GetAll()
                                                          join o51 in _lookup_userRepository.GetAll() on pfw.UserId equals o51.Id
                                                          where o.Id == pfw.ProjectFileId
                                                          select o51).ToList()

                                          let Reviewers = (from pfw in _projectFileWorkflowRepository.GetAll()
                                                           where o.Id == pfw.ProjectFileId
                                                           select pfw.UserId).ToList()


                                          select new GetDocumentManagementForViewDto()
                                          {
                                              DocumentManagement = new DocumentManagementDto
                                              {
                                                  CreatorUserId = o.CreatorUserId,
                                                  CreationTime = o.CreationTime,
                                                  DocumentName = o.DocumentName,
                                                  DocumentCategoryId = o.DocumentCategoryId,
                                                  DocumentTypeId = o.DocumentTypeId,
                                                  DocumentVersion = o.Version,
                                                  DocumentCode = o.DocumentCode,
                                                  DocumentNo = o.DocumentNo,
                                                  Id = o.Id,
                                                  IsApproved = o.IsApproved,
                                                  EffectiveDate = o.DueDate,
                                                  ResolutionStatus = o.ResolutionStatus,
                                              },
                                              DisposalMethodDisposalMethodName = s1 == null || s1.DisposalMethodName == null ? "" : s1.DisposalMethodName.ToString(),
                                              DocumentTypeDocumentTypeName = s2 == null || s2.DocumentTypeName == null ? "" : s2.DocumentTypeName.ToString(),
                                              DocumentCategoryDocumentCategoryName = s3 == null || s3.DocumentCategoryName == null ? "" : s3.DocumentCategoryName.ToString(),
                                              OrganizationUnitDisplayName = s4 == null || s4.DisplayName == null ? "" : s4.DisplayName.ToString(),


                                              UserName3 = s7 == null || s7.FullName == null ? "" : s7.FullName.ToString(),
                                              DocumentReviewersName = string.Join(",", Reviewers),
                                              ReviewerIds = Reviewers,
                                              Reviewers = ObjectMapper.Map<List<UserListDto>>(Reviewer),
                                          };

                var totalCount = await filteredDocumentManagements.CountAsync();

                return new PagedResultDto<GetDocumentManagementForViewDto>(
                    totalCount,
                    await documentManagements.ToListAsync()
                );



            }


        }



        public async Task<PagedResultDto<GetDocumentManagementForViewDto>> GetAllMasterDoc(GetAllDocumentManagementsInput input)
        {
            if (await UserManager.IsInRoleAsync(await UserManager.FindByIdAsync(AbpSession.UserId.ToString()), "Admin"))
            {
                var filteredDocumentManagements = _projectFileRepository.GetAll()

        //  .Include(e => e.DisposalMethodFk)
        //  .Include(e => e.DocumentTypeFk)
        //   .Include(e => e.DocumentCategoryFk)
        //   .Include(e => e.OrganizationUnitFk)
        //   .Include(e => e.ProjectFileWorkflows)
        // .Include(e=>e.DocumentManagementReviewers)
        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.DocumentName.Contains(input.Filter) || e.DocumentNo.Contains(input.Filter))
           .WhereIf(!string.IsNullOrWhiteSpace(input.DocumentNameFilter), e => e.DocumentName == input.DocumentNameFilter)
           .WhereIf(input.DocumentTypeDocumentTypeNameFilter != null, e => e.DocumentTypeId == input.DocumentTypeDocumentTypeNameFilter)
           .WhereIf(input.DocumentCategoryDocumentCategoryNameFilter != null, e => e.DocumentCategoryId == input.DocumentCategoryDocumentCategoryNameFilter)
           .WhereIf(input.OrganizationUnitDisplayNameFilter != null, e => e.OrganizationUnitId == input.OrganizationUnitDisplayNameFilter)
                  .WhereIf(!string.IsNullOrWhiteSpace(input.organizationUnitDisplayName), e => e.OrganizationUnitFk.DisplayName.Contains(input.organizationUnitDisplayName))
                  .Where(c => c.IsApproved == true && c.ResolutionStatus == 2 && c.CurrentFile == true && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document);
                // Handle sorting for userName3 (CreatorUserId)
                IQueryable<ProjectFile> orderedQuery;
                if (!string.IsNullOrWhiteSpace(input.Sorting))
                {
                    if (input.Sorting.ToLower().Contains("username3"))
                    {
                        // Sort by CreatorUserId directly from ProjectFile entity
                        if (input.Sorting.ToLower().Contains("desc"))
                            orderedQuery = filteredDocumentManagements.OrderByDescending(e => e.CreatorUserId);
                        else
                            orderedQuery = filteredDocumentManagements.OrderBy(e => e.CreatorUserId);
                    }
                    else
                    {
                        orderedQuery = filteredDocumentManagements.OrderBy(input.Sorting);
                    }
                }
                else
                {
                    orderedQuery = filteredDocumentManagements.OrderBy("id asc");
                }

                var pagedAndFilteredDocumentManagements = orderedQuery.PageBy(input);

                //var pagedAndFilteredDocumentManagements = filteredDocumentManagements
                //    .OrderBy(input.Sorting ?? "id asc")
                //    .PageBy(input);

                var documentManagements = from o in pagedAndFilteredDocumentManagements
                                          join o1 in _lookup_disposalMethodRepository.GetAll() on o.DisposalMethodId equals o1.Id into j1
                                          from s1 in j1.DefaultIfEmpty()

                                          join o2 in _lookup_documentTypeRepository.GetAll() on o.DocumentTypeId equals o2.Id into j2
                                          from s2 in j2.DefaultIfEmpty()


                                          join o3 in _lookup_documentCategoryRepository.GetAll() on o.DocumentCategoryId equals o3.Id into j3
                                          from s3 in j3.DefaultIfEmpty()

                                          join o4 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o4.Id into j4
                                          from s4 in j4.DefaultIfEmpty()

                                          join o7 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o7.Id into j7
                                          from s7 in j7.DefaultIfEmpty()

                                          join o8 in _lookup_projectRepository.GetAll() on o.ProjectId equals o8.Id into j8
                                          from s8 in j8.DefaultIfEmpty()

                                          join o9 in _managementOfChangeRepository.GetAll() on new { RecordId = o.ProjectId, ModuleId = (int?)9 } equals new { RecordId = (int?)o9.RecordId, ModuleId = o9.ModuleId } into j9
                                          from s9 in j9.DefaultIfEmpty()


                                          let Reviewer = (from pfw in _projectFileWorkflowRepository.GetAll()
                                                          join o51 in _lookup_userRepository.GetAll() on pfw.UserId equals o51.Id
                                                          where o.Id == pfw.ProjectFileId
                                                          select o51).ToList()

                                          let Reviewers = (from pfw in _projectFileWorkflowRepository.GetAll()
                                                           where o.Id == pfw.ProjectFileId
                                                           select pfw.UserId).ToList()
                                          let Circles = (from td in _todolistRepository.GetAll()
                                                         where o.Id == td.MasterRecordId && td.ModuleId == 6
                                                         select td.AssignedTo).ToList()
                                          //let MOC = (from moc in _managementOfChangeRepository.GetAll()
                                          //           where o.RecordId == moc.Id && o.ModuleId == 13
                                          //           select moc).ToList()

                                          select new GetDocumentManagementForViewDto()
                                          {
                                              DocumentManagement = new DocumentManagementDto
                                              {
                                                  CreatorUserId = o.CreatorUserId,
                                                  CreationTime = o.CreationTime,
                                                  DocumentName = o.DocumentName,
                                                  DocumentCategoryId = o.DocumentCategoryId,
                                                  DocumentTypeId = o.DocumentTypeId,
                                                  DocumentVersion = o.Version,
                                                  DocumentCode = o.DocumentCode,
                                                  DocumentNo = o.DocumentNo,
                                                  Progress = o.Progress,
                                                  Id = o.Id,
                                                  IsApproved = o.IsApproved,
                                                  EffectiveDate = o.DueDate,
                                                  RecordId = o.RecordId,
                                                  ParentId = o.ParentId,
                                                  ModuleId = o.ModuleId,
                                                  ResolutionStatus = o.ResolutionStatus,
                                                  DepartmentId = o.OrganizationUnitId,
                                                  DueDate = o.DueDate
                                              },
                                              DisposalMethodDisposalMethodName = s1 == null || s1.DisposalMethodName == null ? "" : s1.DisposalMethodName.ToString(),
                                              DocumentTypeDocumentTypeName = s2 == null || s2.DocumentTypeName == null ? "" : s2.DocumentTypeName.ToString(),
                                              DocumentCategoryDocumentCategoryName = s3 == null || s3.DocumentCategoryName == null ? "" : s3.DocumentCategoryName.ToString(),
                                              OrganizationUnitDisplayName = s4 == null || s4.DisplayName == null ? "" : s4.DisplayName.ToString(),


                                              UserName3 = s7 == null || s7.FullName == null ? "" : s7.FullName.ToString(),
                                              DocumentReviewersName = string.Join(",", Reviewers),
                                              ReviewerIds = Reviewers,
                                              DocumentCirclesName = string.Join(",", Circles),
                                              Reviewers = ObjectMapper.Map<List<UserListDto>>(Reviewer),
                                              ManagementOfChange = ObjectMapper.Map<ManagementOfChangeDto>(s9)

                                          };

                var totalCount = await filteredDocumentManagements.CountAsync();

                return new PagedResultDto<GetDocumentManagementForViewDto>(
                    totalCount,
                    await documentManagements.ToListAsync()
                );

            }
            else
            {
                var claims = _httpContextAccessor.HttpContext.User.Claims;

                // Extract claims for Application_OrganizationUnits (array of numbers)
                var organizationUnitsClaims = claims
                    .Where(c => c.Type == "Application_OrganizationUnits")
                    .Select(c => JsonConvert.DeserializeObject<IEnumerable<long>>(c.Value))
                    .SelectMany(c => c);

                // Extract claim for Application_OrganizationUnit (single number)
                var singleUnitClaims = claims
                    .Where(c => c.Type == "Application_OrganizationUnit")
                    .Select(c => Convert.ToInt64(c.Value));

                // Combine both lists
                var organizationUnitIds = organizationUnitsClaims.Concat(singleUnitClaims).ToList();
                //using (_unitOfWorkManager.Current.EnableFilter("MayHaveOrganizationUnit"))
                //{
                var filteredDocumentManagements = _projectFileRepository.GetAll()
        //    .Include(e => e.DisposalMethodFk)
        //    .Include(e => e.DocumentTypeFk)
        //    .Include(e => e.DocumentCategoryFk)
        //    .Include(e => e.OrganizationUnitFk)
        //    .Include(e => e.ProjectFileWorkflows)
        // .Include(e=>e.DocumentManagementReviewers)
        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.DocumentName.Contains(input.Filter) || e.DocumentNo.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DocumentNameFilter), e => e.DocumentName == input.DocumentNameFilter)
                        .WhereIf(input.DocumentTypeDocumentTypeNameFilter != null, e => e.DocumentTypeId == input.DocumentTypeDocumentTypeNameFilter)
                        .WhereIf(input.DocumentCategoryDocumentCategoryNameFilter != null, e => e.DocumentCategoryId == input.DocumentCategoryDocumentCategoryNameFilter)
                        .WhereIf(input.OrganizationUnitDisplayNameFilter != null, e => e.OrganizationUnitId == input.OrganizationUnitDisplayNameFilter)
                            .WhereIf(!string.IsNullOrWhiteSpace(input.organizationUnitDisplayName), e => e.OrganizationUnitFk.DisplayName.Contains(input.organizationUnitDisplayName))

                        .Where(c => c.IsApproved == true && c.ResolutionStatus == 2 && c.CurrentFile == true && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document && organizationUnitIds.Contains((long)c.OrganizationUnitId) || (c.CreatorUserId == AbpSession.UserId && c.ResolutionStatus == 2 && c.CurrentFile == true) || (c.ProjectFileWorkflows != null && c.ResolutionStatus == 2 && c.CurrentFile == true && c.ProjectFileWorkflows.All(c => c.UserId != null)));


                var pagedAndFilteredDocumentManagements = filteredDocumentManagements
                    .OrderBy(input.Sorting ?? "id asc")
                    .PageBy(input);

                var documentManagements = from o in pagedAndFilteredDocumentManagements
                                          join o1 in _lookup_disposalMethodRepository.GetAll() on o.DisposalMethodId equals o1.Id into j1
                                          from s1 in j1.DefaultIfEmpty()

                                          join o2 in _lookup_documentTypeRepository.GetAll() on o.DocumentTypeId equals o2.Id into j2
                                          from s2 in j2.DefaultIfEmpty()


                                          join o3 in _lookup_documentCategoryRepository.GetAll() on o.DocumentCategoryId equals o3.Id into j3
                                          from s3 in j3.DefaultIfEmpty()

                                          join o4 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o4.Id into j4
                                          from s4 in j4.DefaultIfEmpty()



                                          join o7 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o7.Id into j7
                                          from s7 in j7.DefaultIfEmpty()

                                          join o8 in _lookup_projectRepository.GetAll() on o.ProjectId equals o8.Id into j8
                                          from s8 in j8.DefaultIfEmpty()

                                          join o9 in _managementOfChangeRepository.GetAll() on new { RecordId = o.ProjectId, ModuleId = (int?)9 } equals new { RecordId = (int?)o9.RecordId, ModuleId = o9.ModuleId } into j9
                                          from s9 in j9.DefaultIfEmpty()


                                          let Reviewer = (from pfw in _projectFileWorkflowRepository.GetAll()
                                                          join o51 in _lookup_userRepository.GetAll() on pfw.UserId equals o51.Id
                                                          where o.Id == pfw.ProjectFileId
                                                          select o51).ToList()

                                          let Reviewers = (from pfw in _projectFileWorkflowRepository.GetAll()
                                                           where o.Id == pfw.ProjectFileId
                                                           select pfw.UserId).ToList()
                                          let Circles = (from td in _todolistRepository.GetAll()
                                                         where o.Id == td.MasterRecordId && td.ModuleId == 6
                                                         select td.AssignedTo).ToList()
                                          //let MOC = (from moc in _managementOfChangeRepository.GetAll()
                                          //           where o.RecordId == moc.Id && o.ModuleId == 13
                                          //           select moc).ToList()

                                          select new GetDocumentManagementForViewDto()
                                          {
                                              DocumentManagement = new DocumentManagementDto
                                              {
                                                  CreatorUserId = o.CreatorUserId,
                                                  CreationTime = o.CreationTime,
                                                  DocumentName = o.DocumentName,
                                                  DocumentCategoryId = o.DocumentCategoryId,
                                                  DocumentTypeId = o.DocumentTypeId,
                                                  DocumentVersion = o.Version,
                                                  DocumentCode = o.DocumentCode,
                                                  DocumentNo = o.DocumentNo,
                                                  Progress = o.Progress,
                                                  Id = o.Id,
                                                  IsApproved = o.IsApproved,
                                                  EffectiveDate = o.DueDate,
                                                  RecordId = o.RecordId,
                                                  ParentId = o.ParentId,
                                                  ModuleId = o.ModuleId,
                                                  ResolutionStatus = o.ResolutionStatus,
                                                  DepartmentId = o.OrganizationUnitId

                                              },
                                              DisposalMethodDisposalMethodName = s1 == null || s1.DisposalMethodName == null ? "" : s1.DisposalMethodName.ToString(),
                                              DocumentTypeDocumentTypeName = s2 == null || s2.DocumentTypeName == null ? "" : s2.DocumentTypeName.ToString(),
                                              DocumentCategoryDocumentCategoryName = s3 == null || s3.DocumentCategoryName == null ? "" : s3.DocumentCategoryName.ToString(),
                                              OrganizationUnitDisplayName = s4 == null || s4.DisplayName == null ? "" : s4.DisplayName.ToString(),


                                              UserName3 = s7 == null || s7.FullName == null ? "" : s7.FullName.ToString(),
                                              DocumentReviewersName = string.Join(",", Reviewers),
                                              ReviewerIds = Reviewers,
                                              DocumentCirclesName = string.Join(",", Circles),
                                              Reviewers = ObjectMapper.Map<List<UserListDto>>(Reviewer),
                                              ManagementOfChange = ObjectMapper.Map<ManagementOfChangeDto>(s9)

                                          };

                var totalCount = await filteredDocumentManagements.CountAsync();

                return new PagedResultDto<GetDocumentManagementForViewDto>(
                    totalCount,
                    await documentManagements.ToListAsync()
                );
                //   }


            }



        }

        public async Task<GetDocumentManagementForViewDto> GetDocumentManagementForView(int id)
        {
            var documentManagement = await _documentManagementRepository.GetAsync(id);

            var output = new GetDocumentManagementForViewDto { DocumentManagement = ObjectMapper.Map<DocumentManagementDto>(documentManagement) };

            if (output.DocumentManagement.DisposalMethodId != null)
            {
                var _lookupDisposalMethod = await _lookup_disposalMethodRepository.FirstOrDefaultAsync((int)output.DocumentManagement.DisposalMethodId);
                output.DisposalMethodDisposalMethodName = _lookupDisposalMethod?.DisposalMethodName?.ToString();
            }

            if (output.DocumentManagement.DocumentTypeId != null)
            {
                var _lookupDocumentType = await _lookup_documentTypeRepository.FirstOrDefaultAsync((int)output.DocumentManagement.DocumentTypeId);
                output.DocumentTypeDocumentTypeName = _lookupDocumentType?.DocumentTypeName?.ToString();
            }

            if (output.DocumentManagement.DocumentCategoryId != null)
            {
                var _lookupDocumentCategory = await _lookup_documentCategoryRepository.FirstOrDefaultAsync((int)output.DocumentManagement.DocumentCategoryId);
                output.DocumentCategoryDocumentCategoryName = _lookupDocumentCategory?.DocumentCategoryName?.ToString();
            }

            if (output.DocumentManagement.DepartmentId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.DocumentManagement.DepartmentId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

            if (output.DocumentManagement.Author != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.DocumentManagement.Author);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            if (output.DocumentManagement.Approver != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.DocumentManagement.Approver);
                output.UserName2 = _lookupUser?.Name?.ToString();
            }

            return output;
        }



        [AbpAuthorize(AppPermissions.Pages_DocumentManagements_Edit)]
        public async Task<GetDocumentManagementForEditOutput> GetDocumentManagementForEdit(EntityDto input)
        {
            var documentManagement = await _documentManagementRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetDocumentManagementForEditOutput { DocumentManagement = ObjectMapper.Map<CreateOrEditDocumentManagementDto>(documentManagement) };

            if (output.DocumentManagement.DisposalMethodId != null)
            {
                var _lookupDisposalMethod = await _lookup_disposalMethodRepository.FirstOrDefaultAsync((int)output.DocumentManagement.DisposalMethodId);
                output.DisposalMethodDisposalMethodName = _lookupDisposalMethod?.DisposalMethodName?.ToString();
            }

            if (output.DocumentManagement.DocumentTypeId != null)
            {
                var _lookupDocumentType = await _lookup_documentTypeRepository.FirstOrDefaultAsync((int)output.DocumentManagement.DocumentTypeId);
                output.DocumentTypeDocumentTypeName = _lookupDocumentType?.DocumentTypeName?.ToString();
            }

            if (output.DocumentManagement.DocumentCategoryId != null)
            {
                var _lookupDocumentCategory = await _lookup_documentCategoryRepository.FirstOrDefaultAsync((int)output.DocumentManagement.DocumentCategoryId);
                output.DocumentCategoryDocumentCategoryName = _lookupDocumentCategory?.DocumentCategoryName?.ToString();
            }

            if (output.DocumentManagement.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.DocumentManagement.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

            if (output.DocumentManagement.Author != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.DocumentManagement.Author);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            if (output.DocumentManagement.Approver != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.DocumentManagement.Approver);
                output.UserName2 = _lookupUser?.Name?.ToString();
            }

            return output;
        }

        public async Task<object> CreateOrEdit(CreateOrEditDocumentManagementDto input)
        {
            if (input.Id == null)
            {


                return await Create(input);

            }
            else
            {
                await Update(input);
                return input.Id;
            }
        }


        public async Task<List<FileData>> GetOrganizationFolders()
        {
            var claims = _httpContextAccessor.HttpContext.User.Claims;

            // Extract claims for Application_OrganizationUnits (array of numbers)
            var organizationUnitsClaims = claims
                .Where(c => c.Type == "Application_OrganizationUnits")
                .Select(c => JsonConvert.DeserializeObject<IEnumerable<long>>(c.Value))
                .SelectMany(c => c);

            // Extract claim for Application_OrganizationUnit (single number)
            var singleUnitClaims = claims
                .Where(c => c.Type == "Application_OrganizationUnit")
                .Select(c => Convert.ToInt64(c.Value));

            // Combine both lists
            var organizationUnitIds = organizationUnitsClaims.Concat(singleUnitClaims).ToList();
            string Ids = string.Join(",", organizationUnitIds.Select(i => i.ToString()));
            var parameters = new SqlParameter[] {
                                new  SqlParameter("@Id",Ids),

                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var permission = new FolderPermission
            {
                copy = false,
                download = false,
                write = false,
                writeContents = false,
                read = true,
                upload = false,
                message = ""
            };

            var data = ObjectMapper.Map<List<FileData>>(await _storeProcedureRepository.GetStoreProcedureService("GetOrganizationUnitsFolders", parameters));
            var groupedData = data.GroupBy(c => new { c.name, c.id, c.parentId, c.dateCreated, c.dateModified }).ToList();
            List<FileData> result = new List<FileData>();
            result.Add(new FileData
            {
                dateCreated = DateTime.Now,
                dateModified = DateTime.Parse("2024-01-08T18:16:38.4384894+05:30"),
                filterPath = "",
                hasChild = true,
                id = "0",
                isFile = false,
                name = "File Explorer",
                parentId = "",
                type = "folder",
            });
            foreach (var group in groupedData)
            {
                if (group.Key.parentId == null)
                {
                    var parentNode = new FileData
                    {
                        id = group.Key.id,
                        parentId = "0",
                        name = group.Key.name,
                        filterPath = "\\",
                        isFile = false,
                        type = "folder",
                        hasChild = true,
                        dateCreated = group.Key.dateCreated,
                        dateModified = group.Key.dateModified,
                    };
                    result.Add(parentNode);
                }
                if (group.Key.parentId != null)
                {
                    foreach (var itm in group)
                    {
                        if (result.Where(c => c.id == itm.id).Count() == 0)
                        {
                            var childNode = new FileData
                            {
                                id = itm.id,
                                parentId = itm.parentId,
                                name = itm.name,
                                filterPath = "\\" + itm.Hierarchy + "\\",
                                isFile = false,
                                type = "folder",
                                hasChild = true,
                                dateCreated = itm.dateCreated,
                                dateModified = itm.dateModified,
                            };
                            result.Add(childNode);
                        }
                        if (itm.filename != null)
                        {

                            var childNode1 = new FileData
                            {
                                fileid = itm.fileid,
                                id = itm.fileid + " " + itm.id,
                                parentId = itm.id,
                                name = itm.filename,
                                filterPath = "\\" + itm.Hierarchy + "\\",
                                isFile = true,
                                type = Path.GetExtension(itm.filename),
                                hasChild = false,
                                dateCreated = itm.filecreation,
                                dateModified = itm.filemodification,
                            };
                            result.Add(childNode1);
                        }
                    }
                }


            }

            return result;
        }

        public async Task UpdateApprover(CreateOrEditDocumentManagementDto input)
        {
            var documentManagement = await _documentManagementRepository.FirstOrDefaultAsync((int)input.Id);
            var tenant = _tenantManager.GetByIdAsync(AbpSession.TenantId.Value).Result.TenancyName;
            var getDocumentManagementForEditOutput = await GetDocumentManagementForEdit(new EntityDto { Id = (int)input.Id });


            var Destdir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant + "\\Document Management\\Approved Documents", getDocumentManagementForEditOutput.OrganizationUnitDisplayName, getDocumentManagementForEditOutput.DocumentTypeDocumentTypeName);
            var Sourcedir = Path.Combine(_env.ContentRootPath + documentManagement.FilePath.Replace("/", "\\"), documentManagement.FileName);

            if (!Directory.Exists(Destdir))
            {
                Directory.CreateDirectory(Destdir);
            }
            Destdir = Path.Combine(Destdir, documentManagement.FileName);
            Destdir = Destdir.Replace("/", @"\");
            Sourcedir = Sourcedir.Replace("/", @"\");

            //if (!File.Exists(filePath))
            //{
            //    // This statement ensures that the file is created,
            //    // but the handle is not kept.
            //    using (FileStream fs = File.Create(filePath)) { }
            //}

            //  File.Create(Destdir);
            //new FileStream(filePath, FileMode.);

            if (File.Exists(Destdir))
            {
                string Destdir1 = Destdir.Replace(documentManagement.FileName, Path.GetFileNameWithoutExtension(documentManagement.FileName) + "V_" + documentManagement.DocumentVersion + Path.GetExtension(documentManagement.FileName));
                File.Copy(Destdir1, Destdir, true);
                File.Delete(Destdir);
            }
            File.Move(Sourcedir, Destdir, true);

            documentManagement.IsApproved = true;
            documentManagement.ApprovalDate = DateTime.Now;
            documentManagement.EffectiveDate = input.EffectiveDate;
            documentManagement.NextReviewDate = input.NextReviewDate;

            documentManagement.FilePath = "/wwwroot/Clients/" + tenant + "/Document Management/Approved Documents/" + getDocumentManagementForEditOutput.OrganizationUnitDisplayName + "/" + getDocumentManagementForEditOutput.DocumentTypeDocumentTypeName;

            await _documentManagementRepository.UpdateAsync(documentManagement);

            //string path = @"d:\temp\MySample.txt";
            //string path2 = @"d:\temp2\MySample.txt";
            //try
            //{
            //    if (!File.Exists(path))
            //    {
            //        // This statement ensures that the file is created,  
            //        // but the handle is not kept.  
            //        using (FileStream fs = File.Create(path)) { }
            //    }
            //    // Ensure that the target does not exist.  
            //    if (File.Exists(path2))
            //        File.Delete(path2);
            //    // Move the file.  
            //    File.Move(path, path2);
            //    Console.WriteLine("{0} was moved to {1}.", path, path2);

            //    // See if the original exists now.  
            //    if (File.Exists(path))
            //    {
            //        Console.WriteLine("The original file still exists, which is unexpected.");
            //    }
            //    else
            //    {
            //        Console.WriteLine("The original file no longer exists, which is expected.");
            //    }
            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine("The process failed: {0}", e.ToString());
            //}

        }

        private string GetUniqueFileName(string fileName)
        {
            fileName = Path.GetFileName(fileName);
            return Path.GetFileNameWithoutExtension(fileName)
                   + "_"
                   + Guid.NewGuid().ToString().Substring(0, 4)
                   + Path.GetExtension(fileName);
        }
        [AbpAuthorize(AppPermissions.Pages_DocumentManagements_Create)]
        protected virtual async Task<int> Create(CreateOrEditDocumentManagementDto input)
        {
            int id = 0;
            var documentManagement = ObjectMapper.Map<DocumentManagement>(input);

            if (AbpSession.TenantId != null)
            {
                documentManagement.TenantId = (int?)AbpSession.TenantId;
            }
            try
            {
                id = await _documentManagementRepository.InsertAndGetIdAsync(documentManagement);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return id;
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
        public async Task<List<GetProjectForViewDto>> GetProjectChilds(int Id, int action, int? direction)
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

                               ProjectFiles = ObjectMapper.Map<List<ProjectFileDto>>(from p in _projectFileRepository.GetAll()
                                                                                     where p.ProjectId == Id &&
                                                                                     p.ActiveFile == true
                                                                                     select new ProjectFileDto
                                                                                     {
                                                                                         Id = p.Id,
                                                                                         Bytes = p.Bytes,
                                                                                         ContentType = p.ContentType,
                                                                                         CreationTime = p.CreationTime,
                                                                                         CreatorUserId = p.CreatorUserId,
                                                                                         DocumentNo = p.DocumentNo,
                                                                                         FileExtension = p.FileExtension,
                                                                                         FileName = p.FileName,
                                                                                         FileSize = p.FileSize,
                                                                                         LastModificationTime = p.LastModificationTime,
                                                                                         ResolutionStatus = p.ResolutionStatus,
                                                                                         DocumentName = p.DocumentName,
                                                                                         ProjectFiles = ObjectMapper.Map<List<ProjectFileDto>>(_projectFileRepository.GetAll().Where(c => c.DocumentName == p.DocumentName && c.ProjectId == Id).ToList())
                                                                                     }).ToList()
                               //	 from p in _projectFileRepository.GetAll() select new { p.FileName, p.FileSize, ChildQuantity = _projectFileRepository.GetAll().Where(c => c.ParentId == p.Id).Count() };


                           };
                return data.ToList();

            }

            else if (action == 2)

            {


                List<ProjectDto> projects;

                if (direction == 1)
                {
                    var Pf = await _lookup_projectRepository.FirstOrDefaultAsync((int)Id);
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

                var data = from o in _lookup_projectRepository.GetAll()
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

        public async Task<List<UserListDto>> GetProjectUsers(int id)
        {
            return ObjectMapper.Map<List<UserListDto>>((from p in _lookup_projectRepository.GetAll()
                                                        join pa in _projectAssigneeRepository.GetAll() on p.Id equals pa.ProjectId
                                                        join u in _lookup_userRepository.GetAll() on pa.UserId equals u.Id
                                                        where p.Id == id
                                                        select u).ToList());


        }


        public async Task<GetProjectForEditOutput> GetProjectForEdit(EntityDto input)
        {
            var project = await _lookup_projectRepository.FirstOrDefaultAsync(e => e.Id == input.Id);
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
            else if (project.Type == (int)GRC.Status.ModuleStatusNames.ProjectType.Project)
            {
                WeekDay = ObjectMapper.Map<WeekdayDto[]>(await _weekdayRepository.GetAll().Where(e => e.ProjectId == input.Id).ToArrayAsync());

            }
            var output = new GetProjectForEditOutput { Project = ObjectMapper.Map<CreateOrEditProjectDto>(project), WorkingDays = WeekDay };

            return output;
        }

        public async Task<IEnumerable<SelectListItem>> UserListWithDepartment(int? Id, int? type)
        {
            if ((Id.HasValue && type != 4 && type != 1) || (type == 5 || type == 3 || type == 2))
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

        }


        [AbpAuthorize(AppPermissions.Pages_DocumentManagements_Edit)]
        protected virtual async Task Update(CreateOrEditDocumentManagementDto input)
        {
            var documentManagement = await _documentManagementRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, documentManagement);
            foreach (var itm in input.MemberedReviewer)
            {
                DocumentManagementReviewer Reviewer = new DocumentManagementReviewer();
                Reviewer.DocumentManagementId = input.Id.Value;
                Reviewer.ReviewerId = itm;
                if (AbpSession.TenantId != null)
                {
                    Reviewer.TenantId = (int?)AbpSession.TenantId;
                }
                await _documentManagementReviewerRepository.InsertAsync(Reviewer);
            }
            foreach (var itm in input.MemberedEditor)
            {
                DocumentChangeRight Changer = new DocumentChangeRight();
                Changer.DocumentManagementId = input.Id.Value;
                Changer.UserId = itm;
                if (AbpSession.TenantId != null)
                {
                    Changer.TenantId = (int?)AbpSession.TenantId;
                }
                await _documentChangeRightRepository.InsertAsync(Changer);
            }
            foreach (var itm in input.MemberedViewer)
            {
                DocumentViewRight Viewer = new DocumentViewRight();
                Viewer.DocumentManagementId = input.Id.Value;
                Viewer.UserId = itm;
                if (AbpSession.TenantId != null)
                {
                    Viewer.TenantId = (int?)AbpSession.TenantId;
                }
                await _documentViewRightRepository.InsertAsync(Viewer);
            }
        }

        [AbpAuthorize(AppPermissions.Pages_DocumentManagements_Delete)]
        public async Task Delete(EntityDto input)
        {
            var pf = await _projectFileRepository.FirstOrDefaultAsync(input.Id);

            await _projectFileWorkflowRepository.DeleteAsync(c => c.ProjectFileId == input.Id);
            await _projectFileRepository.DeleteAsync(input.Id);

        }

        public async Task<FileDto> GetDocumentManagementsToExcel(GetAllDocumentManagementsForExcelInput input)
        {

            var filteredDocumentManagements = _documentManagementRepository.GetAll()
                        .Include(e => e.DisposalMethodFk)
                        .Include(e => e.DocumentTypeFk)
                        .Include(e => e.DocumentCategoryFk)
                        .Include(e => e.OrganizationUnitFk)
                        .Include(e => e.AuthorFk)
                        .Include(e => e.ApproverFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.DocumentName.Contains(input.Filter) || e.DocumentFreeStyle.Contains(input.Filter) || e.FilePath.Contains(input.Filter) || e.RecordLocation.Contains(input.Filter) || e.FolderPath.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DocumentNameFilter), e => e.DocumentName == input.DocumentNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DocumentFreeStyleFilter), e => e.DocumentFreeStyle == input.DocumentFreeStyleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter), e => e.FilePath == input.FilePathFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.RecordLocationFilter), e => e.RecordLocation == input.RecordLocationFilter)
                        .WhereIf(input.MinRetentionFilter != null, e => e.Retention >= input.MinRetentionFilter)
                        .WhereIf(input.MaxRetentionFilter != null, e => e.Retention <= input.MaxRetentionFilter)
                        .WhereIf(input.MinMediaTypeIdFilter != null, e => e.MediaTypeId >= input.MinMediaTypeIdFilter)
                        .WhereIf(input.MaxMediaTypeIdFilter != null, e => e.MediaTypeId <= input.MaxMediaTypeIdFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DisposalMethodDisposalMethodNameFilter), e => e.DisposalMethodFk != null && e.DisposalMethodFk.DisposalMethodName == input.DisposalMethodDisposalMethodNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DocumentTypeDocumentTypeNameFilter), e => e.DocumentTypeFk != null && e.DocumentTypeFk.DocumentTypeName == input.DocumentTypeDocumentTypeNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DocumentCategoryDocumentCategoryNameFilter), e => e.DocumentCategoryFk != null && e.DocumentCategoryFk.DocumentCategoryName == input.DocumentCategoryDocumentCategoryNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AuthorFk != null && e.AuthorFk.Name == input.UserNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.ApproverFk != null && e.ApproverFk.Name == input.UserName2Filter);

            var query = (from o in filteredDocumentManagements
                         join o1 in _lookup_disposalMethodRepository.GetAll() on o.DisposalMethodId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         join o2 in _lookup_documentTypeRepository.GetAll() on o.DocumentTypeId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()

                         join o3 in _lookup_documentCategoryRepository.GetAll() on o.DocumentCategoryId equals o3.Id into j3
                         from s3 in j3.DefaultIfEmpty()

                         join o4 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o4.Id into j4
                         from s4 in j4.DefaultIfEmpty()

                         join o5 in _lookup_userRepository.GetAll() on o.Author equals o5.Id into j5
                         from s5 in j5.DefaultIfEmpty()

                         join o6 in _lookup_userRepository.GetAll() on o.Approver equals o6.Id into j6
                         from s6 in j6.DefaultIfEmpty()

                         select new GetDocumentManagementForViewDto()
                         {
                             DocumentManagement = new DocumentManagementDto
                             {
                                 DocumentName = o.DocumentName,
                                 DocumentFreeStyle = o.DocumentFreeStyle,
                                 FilePath = o.FilePath,
                                 RecordLocation = o.RecordLocation,
                                 Retention = o.Retention,
                                 MediaTypeId = o.MediaTypeId,
                                 Id = o.Id
                             },
                             DisposalMethodDisposalMethodName = s1 == null || s1.DisposalMethodName == null ? "" : s1.DisposalMethodName.ToString(),
                             DocumentTypeDocumentTypeName = s2 == null || s2.DocumentTypeName == null ? "" : s2.DocumentTypeName.ToString(),
                             DocumentCategoryDocumentCategoryName = s3 == null || s3.DocumentCategoryName == null ? "" : s3.DocumentCategoryName.ToString(),
                             OrganizationUnitDisplayName = s4 == null || s4.DisplayName == null ? "" : s4.DisplayName.ToString(),
                             UserName = s5 == null || s5.Name == null ? "" : s5.Name.ToString(),
                             UserName2 = s6 == null || s6.Name == null ? "" : s6.Name.ToString()
                         });


            var documentManagementListDtos = await query.ToListAsync();

            return _documentManagementsExcelExporter.ExportToFile(documentManagementListDtos);
        }

        public async Task<int> GetProjectId(int? Id)
        {

            return await (from o in _lookup_organizationUnitRepository.GetAll()
                          join p in _lookup_projectRepository.GetAll() on o.Id equals p.OrganizationUnitId
                          where o.Id == Id
                          select p.Id).FirstOrDefaultAsync();


        }

        public async Task<List<int>> GetProjectsWithIds(List<long> Ids)
        {

            return await (from o in _lookup_organizationUnitRepository.GetAll()
                          join p in _lookup_projectRepository.GetAll() on o.Id equals p.OrganizationUnitId
                          where Ids.Contains(o.Id)
                          select p.Id).ToListAsync();


        }
        [AbpAuthorize(AppPermissions.Pages_DocumentManagements)]
        public async Task<List<DocumentManagementDisposalMethodLookupTableDto>> GetAllDisposalMethodForTableDropdown()
        {
            return await _lookup_disposalMethodRepository.GetAll()
                .Select(disposalMethod => new DocumentManagementDisposalMethodLookupTableDto
                {
                    Id = disposalMethod.Id,
                    DisplayName = disposalMethod == null || disposalMethod.DisposalMethodName == null ? "" : disposalMethod.DisposalMethodName.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_DocumentManagements)]
        public async Task<List<DocumentManagementDocumentTypeLookupTableDto>> GetAllDocumentTypeForTableDropdown()
        {
            return await _lookup_documentTypeRepository.GetAll()
                .Select(documentType => new DocumentManagementDocumentTypeLookupTableDto
                {
                    Id = documentType.Id,
                    DisplayName = documentType == null || documentType.DocumentTypeName == null ? "" : documentType.DocumentTypeName.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_DocumentManagements)]
        public async Task<List<DocumentManagementDocumentCategoryLookupTableDto>> GetAllDocumentCategoryForTableDropdown()
        {
            return await _lookup_documentCategoryRepository.GetAll()
                .Select(documentCategory => new DocumentManagementDocumentCategoryLookupTableDto
                {
                    Id = documentCategory.Id,
                    DisplayName = documentCategory == null || documentCategory.DocumentCategoryName == null ? "" : documentCategory.DocumentCategoryName.ToString()
                }).ToListAsync();
        }

        public async Task<IEnumerable<SelectListItem>> GetAllOrganizationUnitForTableDropdown()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllDepartmentByCompany", parameters);


            var selectListGroups = data
            .Where(c => c.ParentId == null)
            .Select(i => new
            {
                Code = i.Code,
                Group = new SelectListGroup { Name = i.DisplayName }
            })
            .ToDictionary(x => x.Code, x => x.Group);

            // Create the SelectListItems with appropriate groups  
            var selectListItems = data
            .Where(user => user.ParentId != null) // Exclude parent items from the dropdown  
            .Select(user => new SelectListItem
            {
                Value = user.Id.ToString(),
                Text = user.DisplayName,
                Group = selectListGroups.FirstOrDefault(g => user.Code.StartsWith(g.Key)).Value
            })
            .ToList();

            return selectListItems;
        }

        [AbpAuthorize(AppPermissions.Pages_DocumentManagements)]
        public async Task<List<DocumentManagementUserLookupTableDto>> GetAllUserForTableDropdown()
        {

            return await _lookup_userRepository.GetAll()
              .Select(user => new DocumentManagementUserLookupTableDto
              {
                  Id = user.Id,
                  DisplayName = user == null || user.FullName == null ? "" : user.FullName.ToString()
              }).ToListAsync();


        }


        public async Task<ListResultDto<ProjectDto>> GetProjects(EntityDto input)
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@Id", input.Id),
               new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)

            };
            var projects = ObjectMapper.Map<List<ProjectDto>>(await _storeProcedureRepository.GetStoreProcedureService("GetProjects", parameters));

            return new ListResultDto<ProjectDto>(
                projects.Select(ou =>
                {
                    var projectDto = ObjectMapper.Map<ProjectDto>(ou);
                    return projectDto;
                }).ToList());
        }

        public async Task<List<DocumentManagementUserLookupTableDto>> GetAllUserForDM(int Id)
        {

            return (from u in await _lookup_userRepository.GetAllListAsync()
                    join oc in await _todolistRepository.GetAllListAsync(c => c.MasterRecordId == Id && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document) on u.Id equals oc.AssignedTo into ps2
                    from sub in ps2.DefaultIfEmpty()
                    where u.Id != (sub == null ? 0 : sub.AssignedTo)
                    select new DocumentManagementUserLookupTableDto
                    {
                        Id = u.Id,
                        DisplayName = u.FullName
                    }).ToList();



        }

        public async Task<List<DocumentManagementUserLookupTableDto>> GetSelectedUserForDM(int Id)
        {

            return (from u in _lookup_userRepository.GetAll()
                    join ta in _todoAssigneeRepository.GetAll() on u.Id equals ta.UserId into userAssignees
                    from ua in userAssignees.DefaultIfEmpty()
                    join oc in _todolistRepository.GetAll() on ua.TodolistId equals oc.Id into todoAssignees
                    from sub in todoAssignees.DefaultIfEmpty()
                    where u.Id == (ua == null ? 0 : ua.UserId)
                          && sub.MasterRecordId == Id
                          && sub.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document
                    select new DocumentManagementUserLookupTableDto
                    {
                        Id = u.Id,
                        DisplayName = u.FullName,
                        Status = sub.Status,
                        Date = sub.CreationTime
                    }).ToList();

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


            }
            return result;
        }

        [AbpAuthorize(AppPermissions.Pages_DocumentManagements)]
        public async Task<List<DocumentManagementUserLookupTableDto>> GetAllDocumentControllerForTableDropdown()
        {

            return await (from u in _lookup_userRepository.GetAll()
                          join ur in _userRoleRepository.GetAll() on u.Id equals ur.UserId
                          join r in _roleRepository.GetAll() on ur.RoleId equals r.Id
                          where (r.Name == StaticRoleNames.Tenants.DocumentController)
                          select new DocumentManagementUserLookupTableDto
                          {
                              Id = u.Id,
                              DisplayName = u == null || u.FullName == null ? "" : u.FullName.ToString()
                          }).ToListAsync();


        }

        public async Task<dynamic> DMTypeByDepartmentChart()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("DMTypeByDepartmentChart", parameters);

            return data;

        }

        public async Task<dynamic> DMCategoryByDepartmentChart()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("DMCategoryByDepartmentChart", parameters);

            return data;

        }


        public async Task<dynamic> ByDocCategoryCount()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("ByDocCategoryCount", parameters);

            return data;

        }


        public async Task<dynamic> DocImplementationProgress()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("DocImplementationProgress", parameters);

            return data;

        }


        public async Task<dynamic> ByDocTypeCount()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("ByDocTypeCount", parameters);

            return data;

        }

        public async Task<List<GetDocumentManagementForViewDto>> GetObjectiveType(int? Id)
        {
            
                var filteredDocumentManagements = _projectFileRepository.GetAll()
                                                   .Where(c => (c.IsApproved == true && c.ResolutionStatus == 2 && c.ActiveFile == true && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Document));
                if (Id.HasValue && Id.Value > 0)
                {
                    filteredDocumentManagements = filteredDocumentManagements
                        .Where(x => x.DocumentTypeId == Id.Value);
                }
                var documentManagements = from o in filteredDocumentManagements
                                          join o1 in _lookup_disposalMethodRepository.GetAll() on o.DisposalMethodId equals o1.Id into j1
                                          from s1 in j1.DefaultIfEmpty()

                                          join o2 in _lookup_documentTypeRepository.GetAll() on o.DocumentTypeId equals o2.Id into j2
                                          from s2 in j2.DefaultIfEmpty()


                                          join o3 in _lookup_documentCategoryRepository.GetAll() on o.DocumentCategoryId equals o3.Id into j3
                                          from s3 in j3.DefaultIfEmpty()

                                          join o4 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o4.Id into j4
                                          from s4 in j4.DefaultIfEmpty()



                                          join o7 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o7.Id into j7
                                          from s7 in j7.DefaultIfEmpty()

                                          join o8 in _lookup_projectRepository.GetAll() on o.ProjectId equals o8.Id into j8
                                          from s8 in j8.DefaultIfEmpty()


                                          let Reviewer = (from pfw in _projectFileWorkflowRepository.GetAll()
                                                          join o51 in _lookup_userRepository.GetAll() on pfw.UserId equals o51.Id
                                                          where o.Id == pfw.ProjectFileId
                                                          select o51).ToList()

                                          let Reviewers = (from pfw in _projectFileWorkflowRepository.GetAll()
                                                           where o.Id == pfw.ProjectFileId
                                                           select pfw.UserId).ToList()


                                          select new GetDocumentManagementForViewDto()
                                          {
                                              DocumentManagement = new DocumentManagementDto
                                              {
                                                  CreatorUserId = o.CreatorUserId,
                                                  CreationTime = o.CreationTime,
                                                  DocumentName = o.DocumentName,
                                                  DocumentCategoryId = o.DocumentCategoryId,
                                                  DocumentTypeId = o.DocumentTypeId,
                                                  DocumentVersion = o.Version,
                                                  DocumentCode = o.DocumentCode,
                                                  DocumentNo = o.DocumentNo,
                                                  Id = o.Id,
                                                  IsApproved = o.IsApproved,
                                                  EffectiveDate = o.DueDate,
                                                  ResolutionStatus = o.ResolutionStatus,
                                              },
                                              DisposalMethodDisposalMethodName = s1 == null || s1.DisposalMethodName == null ? "" : s1.DisposalMethodName.ToString(),
                                              DocumentTypeDocumentTypeName = s2 == null || s2.DocumentTypeName == null ? "" : s2.DocumentTypeName.ToString(),
                                              DocumentCategoryDocumentCategoryName = s3 == null || s3.DocumentCategoryName == null ? "" : s3.DocumentCategoryName.ToString(),
                                              OrganizationUnitDisplayName = s4 == null || s4.DisplayName == null ? "" : s4.DisplayName.ToString(),


                                              UserName3 = s7 == null || s7.FullName == null ? "" : s7.FullName.ToString(),
                                              DocumentReviewersName = string.Join(",", Reviewers),
                                              ReviewerIds = Reviewers,
                                              Reviewers = ObjectMapper.Map<List<UserListDto>>(Reviewer),
                                          };

                var totalCount = await filteredDocumentManagements.CountAsync();
                return await documentManagements.ToListAsync();

            }

        

    }

   
}