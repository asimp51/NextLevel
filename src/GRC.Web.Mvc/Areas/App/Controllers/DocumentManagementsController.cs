using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Authorization.Users;
using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Extensions;
using Abp.IO.Extensions;
using Abp.Linq;
using Abp.Organizations;
using Abp.Runtime.Security;
using Abp.Runtime.Session;
using Abp.UI;
using Azure;
using OpenAI;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Blobs.Specialized;
using DevExpress.DashboardWeb;
using DevExpress.XtraReports.Parameters;
using DevExpress.XtraReports.UI;
using DinkToPdf;
using DinkToPdf.Contracts;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Office2010.Excel;
using GRC.Authorization;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Configuration;
using GRC.DocumentControl;
using GRC.DocumentControl.Dtos;
using GRC.FileStorage;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.MultiTenancy;
using GRC.ObjectiveManagement.Dtos;
using GRC.Status;
using GRC.TrainingManagement.Dtos;
using GRC.Web.Areas.App.Models.DocumentManagements;
using GRC.Web.Areas.App.Models.ProjectFiles;
using GRC.Web.Areas.App.Models.Projects;
using GRC.Web.Areas.App.PredefinedReports;
using GRC.Web.Controllers;
using GRC.WorkManagement;
using GRC.WorkManagement.Dtos;
using MariGold.OpenXHTML;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.WindowsAzure.Storage.Blob;
using Newtonsoft.Json;
using NPOI.POIFS.FileSystem;
using OpenAI.Chat;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.EJ2.Diagrams;
using Syncfusion.EJ2.DocumentEditor;
using Syncfusion.EJ2.FileManager.Base;
using Syncfusion.EJ2.FileManager.PhysicalFileProvider;
using Syncfusion.EJ2.PdfViewer;
using Syncfusion.EJ2.Spreadsheet;
using Syncfusion.XlsIO;
using System;
using System.ClientModel;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using static DevExpress.Xpo.Helpers.AssociatedCollectionCriteriaHelper;
using static DevExpress.Xpo.Helpers.CannotLoadObjectsHelper;
using static GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.AuditStats.AuditStatsViewComponent;
using static IdentityServer4.Models.IdentityResources;
using static SkiaSharp.HarfBuzz.SKShaper;
using WDocument = Syncfusion.DocIO.DLS.WordDocument;
using WFormatType = Syncfusion.DocIO.FormatType;


namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_DocumentManagements)]
    public class DocumentManagementsController : GRCControllerBase
    {
        
        private readonly IAbpSession _abpSession;
        private readonly IRepository<Project, int> _lookup_projectRepository;
        private readonly IRepository<DocumentCategory, int> _lookup_documentCategoryRepository;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IRepository<DocumentType, int> _lookup_documentTypeRepository;
        private readonly IRepository<DisposalMethod, int> _lookup_disposalMethodRepository;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IDocumentManagementsAppService _documentManagementsAppService;
        private readonly IRepository<DocumentFlowLine> _documentFlowLineRepository;
        private readonly IRepository<MediaType> _mediaTypeRepository;
        private readonly IRepository<DocumentManagementReviewer> _documentManagementReviewerRepository;
        private readonly IRepository<DocumentViewRight> _documentViewRightRepository;
        private readonly IRepository<DocumentChangeRight> _documentChangeRightRepository;
        private readonly UserManager _userManager;
        private readonly TenantManager _tenantManager;
        private readonly IHostEnvironment _env;
        private readonly IRepository<Todolist> _todolistRepository;
        private readonly IRepository<ProjectFile> _projectFileRepository;
        private readonly IProjectsAppService _projectsAppService;
        private IConverter _converter;
        private readonly IProjectFilesAppService _projectFilesAppService;
        private readonly IRepository<ProjectFileWorkflow> _projectFileWorkflowRepository;
        private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;
        private readonly IRepository<Project> _projectRepository;
        private readonly IConfigurationRoot _appConfiguration;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IAbpSession _session;
        private readonly IRepository<UserOrganizationUnit, long> _userOrganizationUnitRepository;
        private readonly PhysicalFileProvider _operation;
        private readonly IBlobMethods _blobMethods;
        private readonly IIocResolver _iocResolver;
        List<FileManagerDirectoryContent> directoryContentItems = new List<FileManagerDirectoryContent>();
        BlobContainerClient container;
        AccessDetails AccessDetails = new AccessDetails();
        private string rootName = string.Empty;
        private string accessMessage = string.Empty;
        string pathValue;
        string blobPath;
        string filesPath;
        long size;
        static string rootPath;
        string currentFolderName = "";
        string previousFolderName = "";
        string initialFolderName = "";
        List<string> existFiles = new List<string>();
        List<string> missingFiles = new List<string>();
        bool isFolderAvailable = false;
        List<FileManagerDirectoryContent> copiedFiles = new List<FileManagerDirectoryContent>();
        DateTime lastUpdated = DateTime.MinValue;
        DateTime prevUpdated = DateTime.MinValue;
       

        public DocumentManagementsController(IAbpSession abpSession, IRepository<Project, int> lookup_projectRepository, IRepository<User, long> lookup_userRepository, IRepository<DocumentCategory, int> lookup_documentCategoryRepository, IRepository<DocumentType, int> lookup_documentTypeRepository, IRepository<DisposalMethod, int> lookup_disposalMethodRepository, IUnitOfWorkManager unitOfWorkManager, IIocResolver iocResolver,IBlobMethods blobMethods,IRepository<UserOrganizationUnit, long> userOrganizationUnitRepository,IAppConfigurationAccessor configurationAccessor, IAbpSession session, IHttpContextAccessor contextAccessor, IRepository<Project> projectRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<ProjectFileWorkflow> projectFileWorkflowRepository, IProjectFilesAppService projectFilesAppService, IConverter converter, IProjectsAppService projectsAppService, IRepository<ProjectFile> projectFileRepository, IRepository<Todolist> todolistRepository, TenantManager tenantManager, UserManager userManager, IHostEnvironment env, IRepository<DocumentChangeRight> documentChangeRightRepository, IRepository<DocumentViewRight> documentViewRightRepository, IRepository<DocumentManagementReviewer> documentManagementReviewerRepository, IRepository<MediaType> mediaTypeRepository, IRepository<DocumentFlowLine> documentFlowLineRepository, IDocumentManagementsAppService documentManagementsAppService)
        {
            _abpSession = abpSession;
            _lookup_projectRepository = lookup_projectRepository;
            _lookup_documentCategoryRepository = lookup_documentCategoryRepository;
            _lookup_userRepository = lookup_userRepository;
            _lookup_documentTypeRepository = lookup_documentTypeRepository;
            _lookup_disposalMethodRepository = lookup_disposalMethodRepository;
            _unitOfWorkManager = unitOfWorkManager;
            _iocResolver = iocResolver;
            _blobMethods = blobMethods;
            _userOrganizationUnitRepository = userOrganizationUnitRepository;
            _projectRepository = projectRepository;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;
            _documentManagementsAppService = documentManagementsAppService;
            _projectFileRepository = projectFileRepository;
            _documentFlowLineRepository = documentFlowLineRepository;
            _mediaTypeRepository = mediaTypeRepository;
            _documentManagementReviewerRepository = documentManagementReviewerRepository;
            _documentViewRightRepository = documentViewRightRepository;
            _documentChangeRightRepository = documentChangeRightRepository;
            _env = env;
            _userManager = userManager;
            _tenantManager = tenantManager;
            _todolistRepository = todolistRepository;
            _projectsAppService = projectsAppService;
            _converter = converter;
            _projectFilesAppService = projectFilesAppService;
            _projectFileWorkflowRepository = projectFileWorkflowRepository;
            _appConfiguration = configurationAccessor.Configuration;
            _contextAccessor = contextAccessor;
            _session = session;
            _operation = new PhysicalFileProvider();

        }
        public IAsyncQueryableExecuter AsyncQueryableExecuter
        {
            get;
            set;
        }
        public async Task<ActionResult> Index()
        {
            var model = new DocumentManagementsViewModel
            {
                FilterText = "",
                DocumentManagementDocumentTypeList = await _documentManagementsAppService.GetAllDocumentTypeForTableDropdown(),
                DocumentManagementDocumentCategoryList = await _documentManagementsAppService.GetAllDocumentCategoryForTableDropdown(),
                DocumentManagementOrganizationUnitList = await _documentManagementsAppService.GetAllOrganizationUnitForTableDropdown(),
                DocumentManagementUserList = await _documentManagementsAppService.GetAllUserForTableDropdown(),
            };

            return View(model);
        }


        public async Task<ActionResult> Dashboard()
        {
            HttpContext.Session.SetString("PageName", "Document");
            string workingModeString = Request.Query["mode"];
            var workingMode = !string.IsNullOrEmpty(workingModeString) && workingModeString == "designer" ? WorkingMode.Designer : WorkingMode.Viewer;
            var dataSourceStorage = new CustomDataSourceStorage(_contextAccessor, _session);
            // Reinitialize or update your data source here  
            DashboardConfigurator.Default.SetDataSourceStorage(dataSourceStorage);
            return View(workingMode);
        }
        public ActionResult Setup()
        {

            var model = new DocumentManagementsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }
        //[HttpPost]
        //public async Task<PartialViewResult> CreateProcess(List<DocumentProcessDto> obj)
        //{
        //    List<DocumentProcessDto> TaskItem = new List<DocumentProcessDto>();

        //    if (obj != null)
        //    {


        //        foreach (var items in obj)
        //        {
        //            var Process = new DocumentProcessDto();
        //            Process.Id = items.Id;
        //            Process.ProcessName = items.ProcessName;
        //            foreach (var item in items.DocumentActivities)
        //            {
        //                ////////////////////// AjaxBased ///////////////////////////////
        //                var Username = _userManager.FindByIdAsync(AbpSession.GetUserId().ToString()).Result.FullName;
        //                var AssignedTo = _userManager.FindByIdAsync(AbpSession.UserId.ToString()).Result.FullName;

        //                string tenant = "Think ISO";

        //                if (AbpSession.TenantId != null)
        //                {
        //                    tenant = _tenantManager.GetByIdAsync(AbpSession.GetTenantId()).Result.TenancyName;
        //                }

        //                string filePath = string.Empty;
        //                string DirPath = "/Clients/" + tenant + "/" + Username + "/Files";
        //                string DirPathWithFileName = string.Empty;
        //                string fileName = string.Empty;
        //                string fileExt = string.Empty;

        //                if (Request.Form.Files.Count > 0 )
        //                {
        //                    var file = Request.Form.Files.First();
        //                    var uniqueFileName = GetUniqueFileName(file.FileName);
        //                    DirPathWithFileName = Path.Combine(DirPath, uniqueFileName);
        //                    var dir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant + "\\" + Username, "Files");
        //                    if (!Directory.Exists(dir))
        //                    {
        //                        Directory.CreateDirectory(dir);
        //                    }
        //                    filePath = Path.Combine(dir, uniqueFileName);
        //                    fileName = Path.GetFileName(file.FileName);
        //                    fileExt = Path.GetExtension(file.FileName);
        //                    await file.CopyToAsync(new FileStream(filePath, FileMode.Create));
        //                    //  SaveImagePathToDb(input.Description, filePath);

        //                    var Activity = new DocumentActivityDto();
        //                    Activity.Id = item.Id;
        //                    Activity.Activity = item.Activity;
        //                    Activity.Records = item.Records;
        //                    Activity.ResponsibilityName = item.ResponsibilityName;
        //                    Activity.Controls = item.Controls;
        //                    Activity.FilePath = DirPathWithFileName == "" ? items.FilePath : DirPathWithFileName;
        //                    Task.IsFile = DirPathWithFileName == "" ? 0 : 0;
        //                    Task.FileExt = fileExt == "" ? items.FileExt : fileExt;
        //                    Task.FileName = fileName == "" ? items.FileName : fileName;
        //                    Task.Progress = items.Progress;
        //                    TaskItem.Add(Task);
        //                }
        //            }
        //                ///////////////////   Non AjaxBased      /////////////////
        //                //var uniqueFileName = GetUniqueFileName(items.FileUpload.FileName);
        //                //var dir = Path.Combine(_env.ContentRootPath, "Images");
        //                //if (!Directory.Exists(dir))
        //                //{
        //                //    Directory.CreateDirectory(dir);
        //                //}
        //                //var filePath = Path.Combine(dir, uniqueFileName);
        //                //await items.FileUpload.CopyToAsync(new FileStream(filePath, FileMode.Create));




        //            var Task = new CreateOrEditAgendaTaskDto();
        //            Task.Id = items.Id;
        //            Task.MasterRecordId = items.MasterRecordId;
        //            Task.ModuleId = items.ModuleId;
        //            Task.TaskTitle = items.TaskTitle;
        //            Task.TaskDetail = items.TaskDetail;
        //            Task.TargetDate = items.TargetDate;
        //            Task.TargetDateString = items.TargetDate.ToString("dd/MM/yyyy");
        //            Task.AssignedTo = items.AssignedTo;
        //            Task.AssignedToName = AssignedTo;
        //            Task.TaskPriority = items.TaskPriority;
        //            Task.TaskStatus = items.TaskStatus;
        //            Task.TaskPriorityName = items.TaskPriority == 1 ? "Low" : items.TaskPriority == 2 ? "Medium" : "High";
        //            Task.TaskStatusName = items.TaskStatus == 1 ? "New" : items.TaskStatus == 2 ? "In Progress" : "Done";
        //            Task.FilePath = DirPathWithFileName == "" ? items.FilePath : DirPathWithFileName;
        //            Task.IsFile = DirPathWithFileName == "" ? 0 : 0;
        //            Task.FileExt = fileExt == "" ? items.FileExt : fileExt;
        //            Task.FileName = fileName == "" ? items.FileName : fileName;
        //            Task.Progress = items.Progress;
        //            TaskItem.Add(Task);
        //        }



        //    }
        //    return PartialView(obj);
        //}



        [AbpMvcAuthorize(AppPermissions.Pages_DocumentManagements_Create, AppPermissions.Pages_DocumentManagements_Edit)]
        public async Task<ActionResult> CreateOrEdit(int? id, bool IsMOC)
        {
            GetProjectFileForEditOutput getProjectFileForEditOutput;
            if (id.HasValue)
            {
                getProjectFileForEditOutput = await _projectFilesAppService.GetProjectFileForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getProjectFileForEditOutput = new GetProjectFileForEditOutput
                {
                    ProjectFile = new CreateProjectFileDto()
                };
            }

            var viewModel = new CreateOrEditProjectFileModalViewModel()
            {
                ProjectFile = getProjectFileForEditOutput.ProjectFile,
                ProjectName = getProjectFileForEditOutput.ProjectName,
                ProjectFileUserList = await _projectFilesAppService.UserListWithDepartment(),
                SelectedApproversId = await _projectFilesAppService.GetSelectedUser(id),
                DocumentTypeDocumentTypeName = getProjectFileForEditOutput.DocumentTypeDocumentTypeName,
                DocumentCategoryDocumentCategoryName = getProjectFileForEditOutput.DocumentCategoryDocumentCategoryName,
                OrganizationUnitDisplayName = getProjectFileForEditOutput.OrganizationUnitDisplayName,
                DocumentManagementDocumentTypeList = await _documentManagementsAppService.GetAllDocumentTypeForTableDropdown(),
                DocumentManagementDocumentCategoryList = await _documentManagementsAppService.GetAllDocumentCategoryForTableDropdown(),
                DocumentManagementOrganizationUnitList = await _documentManagementsAppService.GetAllOrganizationUnitForTableDropdown(),

                //	ProjectFileProjectList = await _projectFilesAppService.GetAllProjectForTableDropdown((int)getProjectFileForEditOutput.ProjectFile.RecordId),                
            };



            return View(viewModel);
        }


        public async Task<ActionResult> CreateOrEditForMaster(int? id)
        {

            List<long> MemberedReviewer = null;
            List<long> MemberedViewer = null;
            List<long> MemberedEditor = null;
            ViewBag.IsReviewed = false;
            List<CreateOrEditDocumentManagementReviewerDto> MemberedReviewers = null;
            GetDocumentManagementForEditOutput getDocumentManagementForEditOutput;
            var Username = _userManager.FindByIdAsync(AbpSession.GetUserId().ToString()).Result.FullName;

            if (id.HasValue)
            {
                getDocumentManagementForEditOutput = await _documentManagementsAppService.GetDocumentManagementForEdit(new EntityDto { Id = (int)id });


                //MemberedViewer = (from o in _documentViewRightRepository.GetAllList()
                //                  where o.DocumentManagementId == id
                //                  select o.UserId).ToList();
                //MemberedEditor = (from o in _documentChangeRightRepository.GetAllList()
                //                  where o.DocumentManagementId == id
                //                  select o.UserId).ToList();
                MemberedReviewer = (from o in _documentManagementReviewerRepository.GetAllList()
                                    where o.DocumentManagementId == id
                                    select o.ReviewerId).ToList();
                //getDocumentManagementForEditOutput.DocumentManagement.FilePath= Path.Combine(_env.ContentRootPath + getDocumentManagementForEditOutput.DocumentManagement.FilePath);
            }
            else
            {
                getDocumentManagementForEditOutput = new GetDocumentManagementForEditOutput
                {
                    DocumentManagement = new CreateOrEditDocumentManagementDto()
                };
                getDocumentManagementForEditOutput.DocumentManagement.Retention = DateTime.UtcNow;
                getDocumentManagementForEditOutput.DocumentManagement.EffectiveDate = DateTime.UtcNow;
            }

            var viewModel = new CreateOrEditDocumentManagementViewModel()
            {
                DocumentManagement = getDocumentManagementForEditOutput.DocumentManagement,
                DisposalMethodDisposalMethodName = getDocumentManagementForEditOutput.DisposalMethodDisposalMethodName,
                DocumentTypeDocumentTypeName = getDocumentManagementForEditOutput.DocumentTypeDocumentTypeName,
                DocumentCategoryDocumentCategoryName = getDocumentManagementForEditOutput.DocumentCategoryDocumentCategoryName,
                OrganizationUnitDisplayName = getDocumentManagementForEditOutput.OrganizationUnitDisplayName,
                UserName = getDocumentManagementForEditOutput.UserName,
                UserName2 = getDocumentManagementForEditOutput.UserName2,
                DocumentManagementDisposalMethodList = await _documentManagementsAppService.GetAllDisposalMethodForTableDropdown(),
                DocumentManagementDocumentTypeList = await _documentManagementsAppService.GetAllDocumentTypeForTableDropdown(),
                DocumentManagementDocumentCategoryList = await _documentManagementsAppService.GetAllDocumentCategoryForTableDropdown(),
                DocumentManagementOrganizationUnitList = await _documentManagementsAppService.GetAllOrganizationUnitForTableDropdown(),
                DocumentManagementUserList = await _documentManagementsAppService.UserListWithDepartment(),
                //   MemberedEditor = MemberedEditor,
                MemberedReviewer = MemberedReviewer,
                //   MemberedViewer = MemberedViewer,
                LoginUserName = Username
            };





            return View(viewModel);
        }



        public async Task<ActionResult> ViewDocumentManagement(int id)
        {
            var getDocumentManagementForViewDto = await _documentManagementsAppService.GetDocumentManagementForView(id);

            var model = new DocumentManagementViewModel()
            {
                DocumentManagement = getDocumentManagementForViewDto.DocumentManagement
                ,
                DisposalMethodDisposalMethodName = getDocumentManagementForViewDto.DisposalMethodDisposalMethodName

                ,
                DocumentTypeDocumentTypeName = getDocumentManagementForViewDto.DocumentTypeDocumentTypeName

                ,
                DocumentCategoryDocumentCategoryName = getDocumentManagementForViewDto.DocumentCategoryDocumentCategoryName

                ,
                OrganizationUnitDisplayName = getDocumentManagementForViewDto.OrganizationUnitDisplayName

                ,
                UserName = getDocumentManagementForViewDto.UserName

                ,
                UserName2 = getDocumentManagementForViewDto.UserName2

            };

            return View(model);
        }

        [HttpPost]
        public async Task<ViewComponentResult> UpdateCommentVC(int? MasterRecordId, int? ModuleId, long? Approver, long? DocController, long? CreatorId)
        {

            return ViewComponent("AppComments", new { MasterRecordId = MasterRecordId, ModuleId = ModuleId, Approver = Approver, DocController = DocController, CreatorId = CreatorId });
        }

        public async Task<PartialViewResult> UploadFiles(int id)
        {
            ViewBag.Id = id;
            return PartialView("_UploadFiles");
        }

        public async Task<PartialViewResult> UploadFile(int id)
        {
            ViewBag.Id = id;

            return PartialView("_UploadFile");
        }
        public async Task<PartialViewResult> TransferFile(int id, int Type)
        {
            var getProjectForViewDto = await _documentManagementsAppService.GetProjectChilds(id, Type, 0);
            ViewBag.Type = Type;
            return PartialView("_TransferFile", getProjectForViewDto.Where(c => c.Project.Type != 4).ToList());
        }



        [HttpPost]
        public async Task<ActionResult> AddSingleFile(IFormCollection form)
        {
            int Id = 0;
            var filedata = await _projectFileRepository.GetAsync(Convert.ToInt32(form["id"]));
            if (filedata.ParentId == null)
            {
                filedata.ActiveFile = false;
                await _projectFileRepository.UpdateAsync(filedata);
            }
            var allRelatedFiles = _projectFileRepository.GetAll().Where(c => c.DocumentName == filedata.DocumentName && c.ParentId == filedata.Id).ToList();
            foreach (var itm in allRelatedFiles)
            {
                var data = await _projectFileRepository.GetAsync(itm.Id);
                data.ActiveFile = false;
                await _projectFileRepository.UpdateAsync(data);
            }
            if (filedata.ResolutionStatus == 3)
            {
                if (Request.Form.Files.Count > 0)
                {


                    var file = Request.Form.Files[0];

                    //Check input
                    if (file == null)
                    {
                        throw new UserFriendlyException(L("File_Empty_Error"));
                    }

                    if (file.Length > 10000000) //10MB
                    {
                        throw new UserFriendlyException(L("File_SizeLimit_Error"));
                    }

                    //byte[] fileBytes;
                    //using (var stream = file.OpenReadStream())
                    //{
                    //    fileBytes = stream.GetAllBytes();
                    //    //long fileSizeibKbs = fileSizeibBytes / 1024;
                    //    //long fileSizeibMbs = fileSizeibBytes / (1024 * 1024);
                    //}
                    var URL = await _documentManagementsAppService.UploadDocument(file, "DocumentManagement/" + filedata.RecordId);

                    filedata.FileExtension = Path.GetExtension(file.FileName);
                    filedata.ContentType = file.ContentType;
                    filedata.FilePath = SimpleStringCipher.Instance.Encrypt(URL);
                    filedata.FileName = Path.GetFileNameWithoutExtension(file.FileName);
                    filedata.FileSize = file.Length;
                    filedata.ResolutionStatus = 1;
                    filedata.ActiveFile = true;

                    Id = await _projectFileRepository.InsertOrUpdateAndGetIdAsync(filedata);
                    await CurrentUnitOfWork.SaveChangesAsync();

                }


            }
            else
            {
                if (Request.Form.Files.Count > 0)
                {


                    var file = Request.Form.Files[0];

                    //Check input
                    if (file == null)
                    {
                        throw new UserFriendlyException(L("File_Empty_Error"));
                    }

                    if (file.Length > 10000000) //10MB
                    {
                        throw new UserFriendlyException(L("File_SizeLimit_Error"));
                    }

                    //byte[] fileBytes;
                    //using (var stream = file.OpenReadStream())
                    //{
                    //    fileBytes = stream.GetAllBytes();
                    //    //long fileSizeibKbs = fileSizeibBytes / 1024;
                    //    //long fileSizeibMbs = fileSizeibBytes / (1024 * 1024);
                    //}
                    var URL = await _documentManagementsAppService.UploadDocument(file, "DocumentManagement/" + filedata.RecordId);

                    ProjectFile Pf = new ProjectFile();
                    Pf.FileExtension = Path.GetExtension(file.FileName);
                    Pf.ContentType = file.ContentType;
                    Pf.FilePath = SimpleStringCipher.Instance.Encrypt(URL);
                    Pf.FileName = Path.GetFileNameWithoutExtension(file.FileName);
                    Pf.DocumentName = filedata.DocumentName;
                    Pf.FileSize = file.Length;
                    Pf.RecordId = filedata.RecordId;
                    Pf.DocumentNo = filedata.DocumentNo;
                    Pf.ProjectId = filedata.ProjectId;
                    Pf.OldProjectId = filedata.OldProjectId;
                    Pf.Hierarchy = filedata.Hierarchy;
                    Pf.DocumentTemplateType = filedata.DocumentTemplateType;
                    Pf.OrganizationUnitId = filedata.OrganizationUnitId;
                    Pf.DocumentCategoryId = filedata.DocumentCategoryId;
                    Pf.DocumentTypeId = filedata.DocumentTypeId;
                    Pf.ParentId = filedata.Id;
                    Pf.ResolutionStatus = 4;
                    Pf.ActiveFile = true;
                    Pf.RetentionType = 1;
                    Pf.ModuleId = (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Document;
                    if (AbpSession.TenantId != null)
                    {
                        Pf.TenantId = (int?)AbpSession.TenantId;
                    }
                    Id = await _projectFileRepository.InsertAndGetIdAsync(Pf);
                    await CurrentUnitOfWork.SaveChangesAsync();

                }

            }


            return Json(Id);
        }
        //public async Task<PartialViewResult> FileExplorer(int id)
        //{
        //    var ProjectUserList = await _documentManagementsAppService.GetProjectUsers(id); //await _projectsAppService.UserListWithDepartment();

        //    var getProjectForViewDto = await _documentManagementsAppService.GetProjectChilds(id, 1, 0);
        //    // var data = getProjectForViewDto.Where(c => c.Project.Type == 3 || c.ProjectFiles.Count!=0).ToList();


        //    return PartialView("_FileExplorer", getProjectForViewDto);
        //}


        [HttpPost]
        public async Task<ActionResult> AddFile(CreateOrEditDocumentManagementDto obj, IFormCollection Form)
        {

            var Id = await _documentManagementsAppService.CreateOrEdit(obj);
            var Pid = (from pf in _projectRepository.GetAll()
                       where pf.OrganizationUnitId == obj.OrganizationUnitId
                       select pf.Id).FirstOrDefault();
            var subfolders = await _documentManagementsAppService.GetProjectChilds((int)Pid, 2, 0);
            ProjectFile Pf = new ProjectFile();

            if (obj.DocumentTemplateType == 2)
            {
                var globalSettings = new GlobalSettings
                {
                    ColorMode = ColorMode.Color,
                    Orientation = DinkToPdf.Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 10 },
                    DocumentTitle = obj.DocumentName
                };
                var objectSettings = new ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = obj.ProcessList,
                    WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\SmartAdmin1\\css", "page-invoice.css") },
                    HeaderSettings = { FontName = "calibri", FontSize = 8, Right = "Page [page] of [toPage]", Line = true },
                    FooterSettings = { FontName = "calibri", FontSize = 8, Line = true, Center = obj.Statement }
                };
                var pdf = new HtmlToPdfDocument()
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };
                var file = _converter.Convert(pdf);
                MemoryStream memStream = new MemoryStream(file);
                IFormFile file1 = new Microsoft.AspNetCore.Http.FormFile(memStream, 0, file.Length, obj.DocumentName, obj.DocumentName);
                // File.WriteAllBytes("Foo.txt", arrBytes); // Requires System.IO


                var URL = await _documentManagementsAppService.UploadDocument(file1, "DocumentManagement/" + Id);

                Pf.FileExtension = ".pdf";
                Pf.FilePath = SimpleStringCipher.Instance.Encrypt(URL);
                Pf.ContentType = "application/pdf";
                Pf.FileName = obj.DocumentName;
                Pf.DocumentName = obj.DocumentName;
                Pf.FileSize = file.Length;
                Pf.RecordId = (int)Id;//subfolders.FirstOrDefault().Project.Id;
                Pf.ProjectId = subfolders.FirstOrDefault().Project.Id;
                Pf.OldProjectId = subfolders.FirstOrDefault().Project.Id;
                Pf.Hierarchy = subfolders.FirstOrDefault().Project.Hierarchy;
                Pf.ActiveFile = true;
                Pf.CurrentFile = false;
                Pf.RecordId = (int)Id; //subfolders.FirstOrDefault().Project.Id;
                Pf.DocumentTemplateType = obj.DocumentTemplateType;
                Pf.OrganizationUnitId = obj.OrganizationUnitId;
                Pf.DocumentCategoryId = obj.DocumentCategoryId;
                Pf.DocumentTypeId = obj.DocumentTypeId;
                Pf.RetentionType = 1;
                Pf.ResolutionStatus = 4;
                Pf.DocumentNo = obj.DocumentNo;
                // Pf.Version = "1";
                Pf.ModuleId = (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Document;
                if (AbpSession.TenantId != null)
                {
                    Pf.TenantId = (int?)AbpSession.TenantId;
                }
                await _projectFileRepository.InsertAsync(Pf);
                await CurrentUnitOfWork.SaveChangesAsync();
                //    var ProcessList = JsonConvert.Deseriali
                //    zeObject<List<DocumentProcessDto>>(obj.ProcessList);
            }
            else
            {
                if (Request.Form.Files.Count > 0)
                {

                    var file = Request.Form.Files[0];

                    //Check input
                    if (file == null)
                    {
                        throw new UserFriendlyException(L("File_Empty_Error"));
                    }

                    if (file.Length > 20000000) //10MB
                    {
                        throw new UserFriendlyException(L("File_SizeLimit_Error"));
                    }

                    //byte[] fileBytes;
                    //using (var stream = file.OpenReadStream())
                    //{
                    //    fileBytes = stream.GetAllBytes();
                    //    //long fileSizeibKbs = fileSizeibBytes / 1024;
                    //    //long fileSizeibMbs = fileSizeibBytes / (1024 * 1024);
                    //}

                    var URL = await _documentManagementsAppService.UploadDocument(file, "DocumentManagement/" + Id);

                    Pf.FileExtension = Path.GetExtension(file.FileName);
                    Pf.FilePath = SimpleStringCipher.Instance.Encrypt(URL); ;
                    Pf.ContentType = file.ContentType;
                    Pf.FileName = Path.GetFileNameWithoutExtension(file.FileName);
                    Pf.DocumentName = obj.DocumentName;
                    Pf.FileSize = file.Length;
                    Pf.RecordId = (int)Id; //subfolders.FirstOrDefault().Project.Id;
                    Pf.DocumentTemplateType = obj.DocumentTemplateType;
                    Pf.OrganizationUnitId = obj.OrganizationUnitId;
                    Pf.DocumentCategoryId = obj.DocumentCategoryId;
                    Pf.DocumentTypeId = obj.DocumentTypeId;
                    Pf.ProjectId = subfolders.FirstOrDefault().Project.Id;
                    Pf.OldProjectId = subfolders.FirstOrDefault().Project.Id;
                    Pf.Hierarchy = subfolders.FirstOrDefault().Project.Hierarchy;
                    Pf.ActiveFile = true;
                    Pf.CurrentFile = false;
                    Pf.RetentionType = 1;
                    Pf.ResolutionStatus = 4;
                    Pf.DocumentNo = obj.DocumentNo;
                    //  Pf.Version = "1";
                    Pf.ModuleId = (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Document;
                    if (AbpSession.TenantId != null)
                    {
                        Pf.TenantId = (int?)AbpSession.TenantId;
                    }
                    await _projectFileRepository.InsertAsync(Pf);
                    await CurrentUnitOfWork.SaveChangesAsync();

                }

            }
            return Json(Pf.Id);
        }


        public async Task<PartialViewResult> WorkManagement()
        {
          //  GetProjectForEditOutput getProjectForEditOutput;

          //  //var DepartmentId = (from uo in _userOrganizationUnitRepository.GetAll()
          //  //                    join ou in _lookup_organizationUnitRepository.GetAll() on uo.OrganizationUnitId equals ou.Id
          //  //                    where ou.ParentId == null && uo.UserId == AbpSession.UserId
          //  //                    select ou.Id).ToList();

          //  var organizationUnitIds = _contextAccessor.HttpContext.User.Claims
          //    .Where(c => c.Type == "Application_OrganizationUnits").Select(c => JsonConvert.DeserializeObject<IEnumerable<long>>(c.Value)).FirstOrDefault().ToList();


          ////  var DepartmentId = Convert.ToInt32(_contextAccessor.HttpContext.Session.GetString("Application_OrganizationUnit"));

          //  var Pid = await _documentManagementsAppService.GetProjectId(DepartmentId);
          //  if (Pid != 0)
          //  {
          //      getProjectForEditOutput = await _documentManagementsAppService.GetProjectForEdit(new EntityDto { Id = (int)Pid });
          //  }
          //  else
          //  {
          //      getProjectForEditOutput = new GetProjectForEditOutput
          //      {
          //          Project = new CreateOrEditProjectDto()
          //      };
          //      getProjectForEditOutput.Project.Startdate = DateTime.Now;
          //      getProjectForEditOutput.Project.Enddate = DateTime.Now;
          //  }


          //  var viewModel = new CreateOrEditProjectModalViewModel()
          //  {
          //      Project = getProjectForEditOutput.Project,
          //      WorkingDays = getProjectForEditOutput.WorkingDays,
          //      ProjectUserList = await _documentManagementsAppService.UserListWithDepartment(Pid, getProjectForEditOutput.Project.Type),
          //      Assignees = await _documentManagementsAppService.GetProjectUsers(DepartmentId)

          //  };

            return PartialView("_WorkManagement");
        }


        public async Task<PartialViewResult> FileExplorer()
        {
            List<object> items = new List<object>();

            ViewBag.resultData = await _documentManagementsAppService.GetOrganizationFolders();

        items.Add(new { text = "Folder", });
        items.Add(new {  text = "Files",});
            ViewBag.items = items;
return PartialView("_FileExplorer");
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<object> GetFiles([FromBody] FileManagerDirectoryContent args)
        {
            var resultData = await _documentManagementsAppService.GetOrganizationFolders();
            FileManagerResponse fileManagerResponse = new FileManagerResponse();

            var items =  resultData
            .Where(i => i.parentId == args.Id)
            .Select(i => new FileManagerDirectoryContent
            {
                Id = i.id,
                ParentId = i.parentId,
                Name = i.name,
                FilterPath = i.filterPath,
                IsFile = i.isFile,
                Type = i.type,
                HasChild = resultData.Any(c => c.parentId == i.id),
                DateCreated = i.dateCreated,
                DateModified = i.dateModified,
            }).ToList();

            var cwd = new FileManagerDirectoryContent
            {
                DateCreated = DateTime.Now,
                DateModified = DateTime.Parse("2024-01-08T18:16:38.4384894+05:30"),
                FilterPath = "",
                HasChild = true,
                Id = "0",
                IsFile = false,
                Name = "File Explorer",
                ParentId = "",
                Type = "folder",

            };

            return Json(new {files =items,cwd = cwd });
        }


        private bool BeforeDelete(FileManagerDirectoryContent args)
        {
            Console.WriteLine("Before Delete: " + args.Path);
            // Implement logic to prevent deletion if necessary  
            foreach (var name in args.Names)
            {
                if (name.Equals("RestrictedFile.txt"))
                {
                    Console.WriteLine("Deletion restricted for: " + name);
                    return true; // Cancel the delete operation  
                }
            }
            return false;
        }

        private void OnDelete(FileManagerDirectoryContent args)
        {
            Console.WriteLine("File Deleted: " + args.Path);
            // Implement logic to handle post-deletion actions  
        }

        private bool BeforeFolderCreate(FileManagerDirectoryContent args)
        {
            Console.WriteLine("Before Folder Create: " + args.Name);
            // Implement logic to restrict folder creation if necessary  
            if (args.Name.Equals("RestrictedFolder"))
            {
                Console.WriteLine("Folder creation restricted for: " + args.Name);
                return true; // Cancel the folder creation  
            }
            return false;
        }
        [HttpPost]
        public async Task<ActionResult> OnFolderCreate(int Pid,string Name)
        {
            if (Pid != 0)
            {
                var project1 = new Project();
                project1.Name = Name;
                project1.Icon = "fas fa-folder text-warning";
                //   if (Pid != 0)
                project1.ParentId = Pid;
                //   else
                //       project1.ParentId = null;
                if (AbpSession.TenantId != null)
                {
                    project1.TenantId = (int?)AbpSession.TenantId;
                }

                project1.Code = await GetNextChildCodeAsync(project1.ParentId);
                project1.AccessType = 2;
                project1.Type = 3;
                await _projectRepository.InsertAsync(project1);
                await CurrentUnitOfWork.SaveChangesAsync();
                // Implement logic to handle post-folder-creation actions  
                return Json(true);

            }
            else
            {

                return Json(false);

            }
        }

        private void OnSearch(FileManagerDirectoryContent args)
        {
            Console.WriteLine("Search: " + args.SearchString);
            // Implement logic for handling search actions  
        }

        private bool BeforeRename(FileManagerDirectoryContent args)
        {
            Console.WriteLine("Before Rename: " + args.Path);
            // Implement logic to restrict rename action if necessary  
            if (args.Name.Equals("RestrictedFile.txt"))
            {
                Console.WriteLine("Rename restricted for: " + args.Name);
                return true; // Cancel the rename operation  
            }
            return false;
        }

        private void OnRename(FileManagerDirectoryContent args)
        {
            Console.WriteLine("File Renamed: " + args.Path);
            // Implement logic to handle post-rename actions  
        }

        private bool BeforeMove(FileManagerDirectoryContent args)
        {
            Console.WriteLine("Before Move: " + args.Path);
            // Implement logic to handle before move actions  
            if (args.Names.Contains("RestrictedFile.txt"))
            {
                Console.WriteLine("Move restricted for: " + args.Names);
                return true; // Cancel the move operation  
            }
            return false;
        }

        private void OnMove(FileManagerDirectoryContent args)
        {
            Console.WriteLine("File Moved: " + args.Path);
            // Implement logic to handle post-move actions  
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Upload(FileManagerDirectoryContent args)
        {
            int lastInteger = GetLastIntegerFromString(args.Path);

            if (args.UploadFiles == null || args.UploadFiles.Count == 0)
                return BadRequest("Upload files.");

            foreach (var filedata in args.UploadFiles)
            {
                var URL = await _documentManagementsAppService.UploadDocument(filedata, "DocumentManagement/"+ lastInteger);

                ProjectFile Pf = new ProjectFile();
                Pf.FileExtension = Path.GetExtension(filedata.FileName);
                Pf.ContentType = filedata.ContentType;
                Pf.FilePath = SimpleStringCipher.Instance.Encrypt(URL);
                Pf.FileName = Path.GetFileNameWithoutExtension(filedata.FileName);
                Pf.DocumentName = filedata.Name;
                Pf.FileSize = filedata.Length;
                Pf.RecordId = lastInteger;
                Pf.ProjectId = lastInteger;
                //Pf.OldProjectId = filedata.OldProjectId;
            //    Pf.Hierarchy = args.Hierarchy;
                //Pf.DocumentTemplateType = filedata.DocumentTemplateType;
                //Pf.OrganizationUnitId = filedata.OrganizationUnitId;
                //Pf.DocumentCategoryId = filedata.DocumentCategoryId;
                //Pf.DocumentTypeId = filedata.DocumentTypeId;
               // Pf.ParentId = lastInteger;
                Pf.ResolutionStatus = 4;
                Pf.ActiveFile = true;
                Pf.RetentionType = 1;
                Pf.ModuleId = (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Document;
                if (AbpSession.TenantId != null)
                {
                    Pf.TenantId = (int?)AbpSession.TenantId;
                }
                await _projectFileRepository.InsertAsync(Pf);
                await CurrentUnitOfWork.SaveChangesAsync();
            }
            return Json(new { success = true });

        }
        [HttpPost]
        public async Task<IActionResult> ViewFile(int id)
        {
            var getProjectFileForEditOutput = await _projectFilesAppService.GetProjectFileForEdit(new EntityDto { Id = (int)id });

            if (getProjectFileForEditOutput.ProjectFile.FileExtension == ".docx" || getProjectFileForEditOutput.ProjectFile.FileExtension == ".xlsx" || getProjectFileForEditOutput.ProjectFile.FileExtension == ".pptx")
            {
                string tenant = "Next Level";

                if (AbpSession.TenantId != null)
                {
                    tenant = _tenantManager.GetByIdAsync(AbpSession.GetTenantId()).Result.TenancyName;
                }
                var dir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant);
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                string filePath = Path.Combine(dir, (getProjectFileForEditOutput.ProjectFile.FileName + getProjectFileForEditOutput.ProjectFile.FileExtension));
                using var stream = System.IO.File.Create(filePath);
                stream.Write(getProjectFileForEditOutput.ProjectFile.Bytes, 0, getProjectFileForEditOutput.ProjectFile.Bytes.Length);
                //Uri siteUri = new Uri("http://www.contoso.com/");

                string url = "https://mynextlevel.online/Clients/" + $"{tenant}/{getProjectFileForEditOutput.ProjectFile.FileName + getProjectFileForEditOutput.ProjectFile.FileExtension}";
                return View(model: url);
            }
            else
            {
                return File(getProjectFileForEditOutput.ProjectFile.Bytes, getProjectFileForEditOutput.ProjectFile.ContentType);

            }
        }
        [HttpPost]
        public async Task<IActionResult> DownloadFile(int id)
        {
            var getProjectFileForEditOutput = await _projectFilesAppService.GetProjectFileForEdit(new EntityDto { Id = (int)id });

            return File(getProjectFileForEditOutput.ProjectFile.Bytes, getProjectFileForEditOutput.ProjectFile.ContentType, getProjectFileForEditOutput.ProjectFile.FileName + getProjectFileForEditOutput.ProjectFile.FileExtension);
        }
        public static int GetLastIntegerFromString(string input)
        {
            // Split the string by '/' and filter out empty entries  
            var parts = input.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries);

            // Convert the string parts to integers  
            var integers = parts.Select(int.Parse).ToList();

            // Get the last integer value  
            return integers.Last();
        }
        [HttpGet]
        [IgnoreAntiforgeryToken]
        public async Task<ActionResult> GetImage(FileManagerDirectoryContent args)
        {
            return _operation.GetImage(args.Path, args.Id, true, null, null);
        }

        [HttpPost]
        public async Task<ViewComponentResult> GetStatsVC()
        {

            return ViewComponent("DocumentManagementStats");
        }

        public async Task<PartialViewResult> SendTask(int id, string title, string description)
        {
            ViewBag.UserList = await _documentManagementsAppService.UserListWithDepartment();
            ViewBag.Selected = await _documentManagementsAppService.GetSelectedUserForDM(id);

            //var todo = (from td in _todolistRepository.GetAll()
            //            where td.MasterRecordId == id && td.ModuleId == Convert.ToInt32(ModuleStatusNames.ChatModuleName.Document)
            //            select td.AssignedTo).ToList();
            Selected Selected = new Selected();

            Selected.SelectedIds = new List<long?>();

            ViewBag.val = null;
            ViewBag.Id = id;

            if (ViewBag.Selected.Count == 0)
            {
                //ViewBag.MemberedViewer = (from o in _documentViewRightRepository.GetAllList()
                //                          where o.DocumentManagementId == id
                //                          select o.UserId).ToList();
                //if (ViewBag.MemberedViewer.Count != 0)
                //{
                //    ViewBag.val = new[] { string.Join(",",ViewBag.MemberedViewer) };
                //}
                //ViewBag.MemberedEditor = (from o in _documentChangeRightRepository.GetAllList()
                //                          where o.DocumentManagementId == id
                //                          select o.UserId).ToList();
                //if (ViewBag.MemberedEditor.Count != 0)
                //{
                //    ViewBag.val = new[] { string.Join(",", ViewBag.MemberedViewer) };
                //}
                var MemberedReviewer = (from o in _projectFileWorkflowRepository.GetAllList()
                                        where o.ProjectFileId == id
                                        select o.UserId).ToList();
                if (MemberedReviewer.Count != 0)
                {
                    Selected.SelectedIds.AddRange(MemberedReviewer);
                }
            }
            //else
            //{
            //    ViewBag.val = new[] { string.Join(",", todo) };

            //}
            ViewBag.Id = id;
            ViewBag.Title = "Document Training - (" + title + ")";
            ViewBag.Description = title + " is ready for your review.Click on the button to view the document and acknowledge by clicking the checkbox";
            //if (ViewBag.val == null)
            //{
            //    ViewBag.Users = new MultiSelectList(ViewBag.UserList, "Id", "DisplayName");
            //}
            //else
            //{
            //    ViewBag.Users = new MultiSelectList(ViewBag.UserList, "Id", "DisplayName", ViewBag.val);

            //}

            return PartialView("_SendTask", Selected);

        }


        //Rewritten code with comments
        public async Task<JsonResult> GetSuggestions(int id, string Activityname)
        {
            //Declare two lists to store the API result and the data
            List<string> apiresult = new List<string>();
            List<string> data = new List<string>();
            string testresult = string.Empty;
            //var response = Response;
            //response.Headers.Add("Content-Type", "text/event-stream");

            ////Create an instance of the OpenAIClient
            //var api = new OpenAIClient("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", null);
            //OpenAIAPI apiai = new OpenAIAPI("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"); // shorthand
            string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
            string key = _appConfiguration["AzureOpenAI:Key"];
            var deployment = _appConfiguration["AzureOpenAI:DeploymentName"] ?? "NextLevelAIDeployment";
            ChatClient chatClient = null;
            try
            {
                chatClient = new ChatClient(
                    credential: new ApiKeyCredential(key),
                    model: deployment,
                    options: new OpenAIClientOptions
                    {
                        Endpoint = new Uri(endpoint),
                        NetworkTimeout = TimeSpan.FromMinutes(25)
                    });
            }
            catch (Exception ex)
            {

            }
            //Check the value of the id parameter
            if (id == 1)
            {

                ChatMessage[] messages =
                 {
               new SystemChatMessage("You are a Process Safety Specialist knowing everything about safety in every industry."),
                new UserChatMessage("You have been tasked to write Safety instructions for '" + Activityname + "'. Provide your answer in a HTML list format. Do not add any additional comments or notes at the end of the answer. Make the title in Bold and Bigger font.")
                };
              
                ChatCompletion completion = chatClient.CompleteChat(messages);

                var result = completion.Content[0].Text;
                return Json(result);
            }


            //Check if the id parameter is equal to 5
            else if (id == 5)
            {

                ChatMessage[] messages =
                {
               new SystemChatMessage("You are the worlds' best risk consultant who is familiar with all risk assessment models and methodologies.You are a documentation specialist who specializes in writing concise and comprehensive Standard Operating Procedures (SOP's)."),
                new UserChatMessage("You have been tasked to write a standard operating procedure for '" + Activityname + "'. Provide your answer in a HTML with the SOP title and following sections (1) Purpose and Scope (2) responsibility (3) Procedure (4) Related Records. Do not add any additional comments or notes at the end of the answer. Start your answer with a related title in Bold.")
                };

                ChatCompletion completion = chatClient.CompleteChat(messages);

                var result = completion.Content[0].Text;
                return Json(result);

            }
            else
            {

                ChatMessage[] messages =
               {
               new SystemChatMessage("You are an operations consultant who knows everything about every industry in the world."),
                new UserChatMessage("You have been tasked to write Operational instructions for '" + Activityname + "'. Provide your answer in a HTML list format. Do not add any additional comments or notes at the end of the answer. Make the title in Bold and Bigger font.")
                };

                ChatCompletion completion = chatClient.CompleteChat(messages);

                var result = completion.Content[0].Text;
                return Json(result);

            }

        }



        public async Task<PartialViewResult> DraftDoc(CreateOrEditDocumentManagementDto obj)
        {

            return PartialView("_DraftDoc", obj);

        }

        public static object[] ChartDataYTD(dynamic chartdata)
        {

            object[] array = new object[chartdata.Count + 1];

            for (int i = 0; i < 1; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count - 1];
                int k = -1;

                foreach (var item in anonymousDictionary)
                {
                    if (k != -1)
                    {
                        array1[k] = item.Key;
                    }
                    // array1[k] = item.Key == "1" ? "January" : item.Key == "2" ? "February" : item.Key == "3" ? "March" : item.Key == "4" ? "April" : item.Key == "5" ? "May" : item.Key == "6" ? "June" : item.Key == "7" ? "July" : item.Key == "8" ? "August" : item.Key == "9" ? "September" : item.Key == "10" ? "October" : item.Key == "11" ? "November" : item.Key == "12" ? "December" : item.Key;

                    k++;
                }
                array[i] = (array1);

            }
            int j = 1;
            for (int i = 0; i < chartdata.Count; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count - 1];

                int k = -1;
                foreach (var item in anonymousDictionary)
                {
                    if (k != -1)
                    {
                        array1[k] = item.Value;
                    }

                    k++;

                }
                array[j] = (array1);
                j++;
            }



            return array;
        }

        public static object[] ConvertYTD(dynamic data)
        {

            IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(data[0]);
            object[] array = new object[anonymousDictionary.Count - 1];
            int k = -1;

            foreach (var item in anonymousDictionary)
            {
                if (k != -1)
                {
                    array[k] = item.Key;
                }
                // array1[k] = item.Key == "1" ? "January" : item.Key == "2" ? "February" : item.Key == "3" ? "March" : item.Key == "4" ? "April" : item.Key == "5" ? "May" : item.Key == "6" ? "June" : item.Key == "7" ? "July" : item.Key == "8" ? "August" : item.Key == "9" ? "September" : item.Key == "10" ? "October" : item.Key == "11" ? "November" : item.Key == "12" ? "December" : item.Key;

                k++;
            }
            return array;
        }

        public static object[] Convert1(dynamic data)
        {

            IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(data[0]);
            object[] array = new object[anonymousDictionary.Count];
            int k = 0;

            foreach (var item in anonymousDictionary)
            {
                array[k] = item.Key;

                k++;
            }
            return array;
        }

        [HttpPost]
        public async Task<ActionResult> ByDocCategoryCount()
        {
            IEnumerable<dynamic> ByDocCategoryCount = await _documentManagementsAppService.ByDocCategoryCount();

            if (ByDocCategoryCount.Count() != 0)
            {

                ViewBag.ByDocCategoryCountField = JsonConvert.SerializeObject(ByDocCategoryCount.Select(c => c.DocumentCategoryName).ToArray());
                ViewBag.ByDocCategoryCount = JsonConvert.SerializeObject(ByDocCategoryCount.Select(c => c.Series).ToArray());


            }
            return PartialView("_ByDocCategoryCount");
        }


        [HttpPost]
        public async Task<ActionResult> ByDocTypeCount()
        {
            IEnumerable<dynamic> ByDocTypeCount = await _documentManagementsAppService.ByDocTypeCount();

            if (ByDocTypeCount.Count() != 0)
            {


                ViewBag.ByDocTypeCountField = JsonConvert.SerializeObject(ByDocTypeCount.Select(c => c.DocumentTypeName).ToArray());
                ViewBag.ByDocTypeCount = JsonConvert.SerializeObject(ByDocTypeCount.Select(c => c.Series).ToArray());
            }
            return PartialView("_ByDocTypeCount");
        }

        //[HttpPost]
        //public async Task<ActionResult> Print()
        //{
        //    string mime = "";
        //    int ext = 1;
        //    var path = _env.ContentRootPath + "\\wwwroot\\Reports\\RiskReport.rdlc";
        //    Dictionary<string, string> parameters = new Dictionary<string, string>();
        //    parameters.Add("asd", "Risk");
        //    LocalReport report = new LocalReport(path);
        //    var resutl = report.Execute(RenderType.Pdf, ext, parameters, mime);
        //    return File(resutl.MainStream, "application/pdf");
        //}

        [HttpPost]
        public async Task<ActionResult> DMCategoryByDepartmentChart()
        {
            IEnumerable<dynamic> CategoryData = await _documentManagementsAppService.DMCategoryByDepartmentChart();

            if (CategoryData.Count() != 0)
            {
                var series = new List<Serie>();

                foreach (var itm in CategoryData)
                {
                    foreach (var ser in itm)
                    {
                        if (ser.Key != "Department")
                        {
                            var serie = new Serie();
                            serie.Name = ser.Key;
                            serie.Data = ChartDataYTD(CategoryData, ser.Key);
                            // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                            series.Add(serie);

                        }
                    }
                    break;
                }
                ViewBag.CategoryData = JsonConvert.SerializeObject(series);
                ViewBag.CategoryDataField = JsonConvert.SerializeObject(CategoryData.Select(c => c.Department).ToArray());


            }
            return PartialView("_DMCategoryByDepartmentChart");
        }


        [HttpPost]
        public async Task<ActionResult> DMTypeByDepartmentChart()
        {

            IEnumerable<dynamic> TypeData = await _documentManagementsAppService.DMTypeByDepartmentChart();

            if (TypeData.Count() != 0)
            {
                var series = new List<Serie>();

                foreach (var itm in TypeData)
                {
                    foreach (var ser in itm)
                    {
                        if (ser.Key != "Department")
                        {
                            var serie = new Serie();
                            serie.Name = ser.Key;
                            serie.Data = ChartDataYTD(TypeData, ser.Key);
                            // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                            series.Add(serie);

                        }
                    }
                    break;
                }
                ViewBag.TypeData = JsonConvert.SerializeObject(series);
                ViewBag.TypeDataField = JsonConvert.SerializeObject(TypeData.Select(c => c.Department).ToArray());


            }
            return PartialView("_DMTypeByDepartmentChart");
        }

        public static object[] ChartDataYTD(dynamic chartdata, string Key)
        {

            object[] array = new object[chartdata.Count];
            int k = 0;
            foreach (var item in chartdata)
            {
                foreach (var itm in item)
                {
                    if (itm.Key == Key)
                    {
                        array[k] = itm.Value;
                        k++;
                    }

                }
            }

            return array;
        }


        public static object[] ChartData(dynamic chartdata)
        {

            object[] array = new object[chartdata.Count + 1];
            for (int i = 0; i < 1; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count];

                int k = 0;
                foreach (var item in anonymousDictionary)
                {

                    array1[k] = item.Key;

                    k++;

                }
                array[i] = (array1);

            }
            int j = 1;
            for (int i = 0; i < chartdata.Count; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count];

                int k = 0;
                foreach (var item in anonymousDictionary)
                {

                    array1[k] = item.Value;

                    k++;

                }
                array[j] = (array1);
                j++;

            }



            return array;
        }
        private string GetUniqueFileName(string fileName)
        {
            fileName = Path.GetFileName(fileName);
            return Path.GetFileNameWithoutExtension(fileName)
                   + "_"
                   + Guid.NewGuid().ToString().Substring(0, 4)
                   + Path.GetExtension(fileName);
        }

      //  Reads the storage
        public FileManagerResponse GetFiles(string folderId,string path)
        {
            return GetFilesAsync(folderId, path).GetAwaiter().GetResult();
        }

   //     Reads the storage files
        protected async Task<FileManagerResponse> GetFilesAsync(string folderId, string path)
        {
            FileManagerResponse readResponse = new FileManagerResponse();
            List<FileManagerDirectoryContent> details = new List<FileManagerDirectoryContent>();
            try
            {
                if(folderId=="" || folderId==null)
                {

                    var blobs = await _documentManagementsAppService.GetOrganizationFolders();
                    foreach (var blob in blobs)
                    {


                        FileManagerDirectoryContent entry = new FileManagerDirectoryContent();
                        entry.Name = Path.GetFileNameWithoutExtension(blob.name);
                        entry.Id=blob.id;
                        entry.Type = blob.type;
                        entry.IsFile = blob.isFile;
                        entry.DateModified = blob.dateModified;
                        entry.DateCreated = blob.dateCreated;   
                        entry.HasChild = blob.hasChild;
                        entry.FilterPath = blob.filterPath;
                        entry.ParentId=blob.parentId;
                        entry.Size= blob.size;
                        //   entry.Permission = GetPermission(item.Name.Replace(entry.Name, ""), entry.Name, true);
                        details.Add(entry);

                    }
                }
                else
                {
                    var container = await _blobMethods.SetUpContainer();

                    var blobs = await _blobMethods.GetFilesInSubfolder("directoryName");

                    foreach (IListBlobItem blobItem in blobs)
                    {
                        CloudBlockBlob blob = (CloudBlockBlob)blobItem;
                        await blob.FetchAttributesAsync();


                        FileManagerDirectoryContent entry = new FileManagerDirectoryContent();
                        entry.Name = Path.GetFileNameWithoutExtension(blob.Name);
                        entry.Type = Path.GetExtension(blob.Name);
                        entry.IsFile = true;
                        entry.Size = blob.Properties.Length;
                        entry.DateModified = blob.Properties.LastModified.Value.LocalDateTime;
                        entry.HasChild = false;
                        //    entry.FilterPath = selectedItems.Length > 0 ? path.Replace(rootPath, "") : "/";
                        //   entry.Permission = GetPermission(item.Name.Replace(entry.Name, ""), entry.Name, true);
                        details.Add(entry);

                    }
                }
               

            }
            catch (Exception)
            {
                return readResponse;
            }
            try
            {
                //if ((cwd.Permission != null && !cwd.Permission.Read))
                //{
                //    readResponse.Files = null;
                //    accessMessage = cwd.Permission.Message;
                //    throw new UnauthorizedAccessException("'" + cwd.Name + "' is not accessible. You need permission to perform the read action.");
                //}
            }
            catch (Exception e)
            {
                ErrorDetails er = new ErrorDetails();
                er.Message = e.Message.ToString();
                er.Code = er.Message.Contains("is not accessible. You need permission") ? "401" : "417";
                if ((er.Code == "401") && !string.IsNullOrEmpty(accessMessage)) { er.Message = accessMessage; }
                readResponse.Error = er;
                return readResponse;
            }
            readResponse.Files = details;
            return readResponse;
        }

        // Returns the last modified date for directories
        protected async Task<DateTime> DirectoryLastModified(string path)
        {
            foreach (Azure.Page<BlobItem> page in container.GetBlobs(prefix: path).AsPages())
            {
                DateTime checkFileModified = (page.Values.ToList().OrderByDescending(m => m.Properties.LastModified).ToList().First()).Properties.LastModified.Value.LocalDateTime;
                lastUpdated = prevUpdated = prevUpdated < checkFileModified ? checkFileModified : prevUpdated;
            }
            return lastUpdated;
        }

        // Converts the byte size value to appropriate value
        protected string ByteConversion(long fileSize)
        {
            try
            {
                string[] index = { "B", "KB", "MB", "GB", "TB", "PB", "EB" };
                // Longs run out around EB
                if (fileSize == 0)
                {
                    return "0 " + index[0];
                }
                int value = Convert.ToInt32(Math.Floor(Math.Log(Math.Abs(fileSize), 1024)));
                return (Math.Sign(fileSize) * Math.Round(Math.Abs(fileSize) / Math.Pow(1024, value), 1)).ToString() + " " + index[value];
            }
            catch (Exception)
            {
                throw;
            }
        }

     //   Gets the size value of the directory
        protected async Task<long> GetSizeValue(string path)
        {
            foreach (Azure.Page<BlobItem> page in container.GetBlobs(prefix: path + "/").AsPages())
            {
                foreach (BlobItem item in page.Values)
                {
                    BlobClient blob = container.GetBlobClient(item.Name);
                    //BlobProperties properties = await blob.GetPropertiesAsync();
                    //size += properties.ContentLength;
                }
            }
            return size;
        }

   //     Gets details of the files
        public FileManagerResponse Details(string path, string[] names, params FileManagerDirectoryContent[] data)
        {
            return GetDetailsAsync(path, names, data).GetAwaiter().GetResult();
        }

        // Gets the details
        protected async Task<FileManagerResponse> GetDetailsAsync(string path, string[] names, IEnumerable<object> selectedItems = null)
        {
            bool isVariousFolders = false;
            string previousPath = "";
            string previousName = "";
            FileManagerResponse detailsResponse = new FileManagerResponse();
            try
            {
                bool isFile = false;
                bool namesAvailable = names.Length > 0;
                if (names.Length == 0 && selectedItems != null)
                {
                    List<string> values = new List<string>();
                    foreach (FileManagerDirectoryContent item in selectedItems)
                    {
                        values.Add(item.Name);
                    }
                    names = values.ToArray();
                }
                FileDetails fileDetails = new FileDetails();
                long multipleSize = 0;
                if (selectedItems != null)
                {
                    foreach (FileManagerDirectoryContent fileItem in selectedItems)
                    {
                        if (names.Length == 1)
                        {
                            if (fileItem.IsFile)
                            {
                                BlobClient blob = container.GetBlobClient(rootPath + fileItem.FilterPath + fileItem.Name);
                            //    BlobProperties properties = await blob.GetPropertiesAsync();
                            //    isFile = fileItem.IsFile;
                            //    fileDetails.IsFile = isFile;
                            //    fileDetails.Name = fileItem.Name;
                            //    fileDetails.Location = (namesAvailable ? (rootPath + fileItem.FilterPath + fileItem.Name) : path.TrimEnd('/')).Replace("/", @"\");
                            //    fileDetails.Size = ByteConversion(properties.ContentLength); fileDetails.Modified = properties.LastModified.LocalDateTime; detailsResponse.Details = fileDetails;
                            }
                            else
                            {
                                long sizeValue = GetSizeValue((namesAvailable ? rootPath + fileItem.FilterPath + fileItem.Name : path.TrimEnd('/'))).Result;
                                isFile = false;
                                fileDetails.Name = fileItem.Name;
                                fileDetails.Location = (namesAvailable ? rootPath + fileItem.FilterPath + fileItem.Name : path.Substring(0, path.Length - 1)).Replace("/", @"\");
                                fileDetails.Size = ByteConversion(sizeValue); fileDetails.Modified = await DirectoryLastModified(path); detailsResponse.Details = fileDetails;
                            }
                        }
                        else
                        {
                            multipleSize += (fileItem.IsFile ? fileItem.Size : GetSizeValue(namesAvailable ? rootPath + fileItem.FilterPath + fileItem.Name : path).Result);
                            size = 0;
                            fileDetails.Name = previousName == "" ? previousName = fileItem.Name : previousName + ", " + fileItem.Name;
                            previousPath = previousPath == "" ? rootPath + fileItem.FilterPath : previousPath;
                            if (previousPath == rootPath + fileItem.FilterPath && !isVariousFolders)
                            {
                                previousPath = rootPath + fileItem.FilterPath;
                                fileDetails.Location = ((rootPath + fileItem.FilterPath).Replace("/", @"\")).Substring(0, (rootPath + fileItem.FilterPath).Replace(" / ", @"\").Length - 1);
                            }
                            else
                            {
                                isVariousFolders = true;
                                fileDetails.Location = "Various Folders";
                            }
                            fileDetails.Size = ByteConversion(multipleSize); fileDetails.MultipleFiles = true; detailsResponse.Details = fileDetails;
                        }
                    }
                }
                return await Task.Run(() =>
                {
                    size = 0;
                    return detailsResponse;
                });
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Creates a new folder
        public FileManagerResponse Create(string path, string name, params FileManagerDirectoryContent[] selectedItems)
        {
            this.isFolderAvailable = false;
            FileManagerResponse createResponse = new FileManagerResponse();
            AccessPermission PathPermission = GetPathPermission(path, false);
            try
            {
                if (PathPermission != null && (!PathPermission.Read || !PathPermission.WriteContents))
                {
                    accessMessage = PathPermission.Message;
                    throw new UnauthorizedAccessException("'" + this.getFileNameFromPath(path) + "' is not accessible. You need permission to perform the writeContents action.");
                }
                CreateFolderAsync(path, name, selectedItems).GetAwaiter().GetResult();
                if (!this.isFolderAvailable)
                {
                    FileManagerDirectoryContent content = new FileManagerDirectoryContent();
                    content.Name = name;
                    FileManagerDirectoryContent[] directories = new[] { content };
                    createResponse.Files = (IEnumerable<FileManagerDirectoryContent>)directories;
                }
                else
                {
                    ErrorDetails error = new ErrorDetails();
                    error.FileExists = existFiles;
                    error.Code = "400";
                    error.Message = "Folder Already Exists";
                    createResponse.Error = error;
                }
                return createResponse;
            }
            catch (Exception e)
            {
                ErrorDetails er = new ErrorDetails();
                er.Message = e.Message.ToString();
                er.Code = er.Message.Contains("is not accessible. You need permission") ? "401" : "417";
                if ((er.Code == "401") && !string.IsNullOrEmpty(accessMessage)) { er.Message = accessMessage; }
                createResponse.Error = er;
                return createResponse;
            }
        }

        // Creates a new folder
        protected async Task CreateFolderAsync(string path, string name, IEnumerable<object> selectedItems = null)
        {
            string checkName = name.Contains(" ") ? name.Replace(" ", "%20") : name;
            foreach (Azure.Page<BlobHierarchyItem> page in container.GetBlobsByHierarchy(prefix: path, delimiter: "/").AsPages())
            {
                List<BlobItem> items = page.Values.Where(item => item.IsBlob).Select(item => item.Blob).ToList();
                if (await IsFolderExists(path + name) || (items.Where(x => x.Name.Split("/").Last().Replace("/", "").ToLower() == checkName.ToLower()).Select(i => i).ToArray().Length > 0))
                {
                    this.isFolderAvailable = true;
                }
                else
                {
                    BlobClient blob = container.GetBlobClient(path + name + "/About.txt");
                    await blob.UploadAsync(new MemoryStream(Encoding.UTF8.GetBytes("This is an auto generated file")), new BlobHttpHeaders() { ContentType = "text/plain" });
                }
            }
        }

        // Renames file(s) or folder(s)
        public FileManagerResponse Rename(string path, string oldName, string newName, bool replace = false, bool showFileExtension = true, params FileManagerDirectoryContent[] data)
        {
            return RenameAsync(path, oldName, newName, showFileExtension, data).GetAwaiter().GetResult();
        }

        // Renames file(s) or folder(s)
        protected async Task<FileManagerResponse> RenameAsync(string path, string oldName, string newName, bool showFileExtension, params FileManagerDirectoryContent[] selectedItems)
        {
            FileManagerResponse renameResponse = new FileManagerResponse();
            List<FileManagerDirectoryContent> details = new List<FileManagerDirectoryContent>();
            FileManagerDirectoryContent entry = new FileManagerDirectoryContent();
            try
            {
                AccessPermission permission = GetPermission(GetPath(path), oldName, selectedItems[0].IsFile);
                if (permission != null && (!permission.Read || !permission.Write))
                {
                    accessMessage = permission.Message;
                    throw new UnauthorizedAccessException();
                }
                bool isAlreadyAvailable = false;
                bool isFile = false;
                foreach (FileManagerDirectoryContent fileItem in selectedItems)
                {
                    FileManagerDirectoryContent directoryContent = fileItem;
                    isFile = directoryContent.IsFile;
                    isAlreadyAvailable = await IsFileExists(path + newName);
                    entry.Name = newName;
                    entry.Type = directoryContent.Type;
                    entry.IsFile = isFile;
                    entry.Size = directoryContent.Size;
                    entry.HasChild = directoryContent.HasChild;
                    entry.FilterPath = directoryContent.FilterPath;
                    details.Add(entry);
                    break;
                }
                if (!isAlreadyAvailable)
                {
                    if (isFile)
                    {
                        if (!showFileExtension)
                        {
                            oldName = oldName + selectedItems[0].Type;
                            newName = newName + selectedItems[0].Type;
                        }
                        BlobClient existBlob = container.GetBlobClient(path + oldName);
                        await (container.GetBlobClient(path + newName)).StartCopyFromUriAsync(existBlob.Uri);
                        await existBlob.DeleteAsync();
                    }
                    else
                    {
                        foreach (Azure.Page<BlobItem> page in container.GetBlobs(prefix: path + oldName + "/").AsPages())
                        {
                            foreach (BlobItem item in page.Values)
                            {
                                string name = Uri.UnescapeDataString(container.GetBlobClient(item.Name).Uri.AbsolutePath.Replace(container.GetBlobClient(path + oldName).Uri.AbsolutePath + "/", "").Replace("%20", " "));
                                await (container.GetBlobClient(path + newName + "/" + name)).StartCopyFromUriAsync(container.GetBlobClient(item.Name).Uri);
                                await container.GetBlobClient(path + oldName + "/" + name).DeleteAsync();
                            }
                        }
                    }
                    renameResponse.Files = details;
                }
                else
                {
                    ErrorDetails error = new ErrorDetails();
                    error.FileExists = existFiles;
                    error.Code = "400";
                    error.Message = "File or Folder Already Exists";
                    renameResponse.Error = error;
                }
                return renameResponse;
            }
            catch (Exception e)
            {
                ErrorDetails er = new ErrorDetails();
                er.Message = (e.GetType().Name == "UnauthorizedAccessException") ? "'" + this.getFileNameFromPath(path + oldName) + "' is not accessible. You need permission to perform the write action." : e.Message.ToString();
                er.Code = er.Message.Contains("is not accessible. You need permission") ? "401" : "417";
                if ((er.Code == "401") && !string.IsNullOrEmpty(accessMessage)) { er.Message = accessMessage; }
                renameResponse.Error = er;
                return renameResponse;
            }
        }

        // Deletes file(s) or folder(s)
        public FileManagerResponse Delete(string path, string[] names, params FileManagerDirectoryContent[] data)
        {
            return RemoveAsync(names, path, data).GetAwaiter().GetResult();
        }

    //    Deletes file(s) or folder(s)
        protected async Task<FileManagerResponse> RemoveAsync(string[] names, string path, params FileManagerDirectoryContent[] selectedItems)
        {
            FileManagerResponse removeResponse = new FileManagerResponse();
            List<FileManagerDirectoryContent> details = new List<FileManagerDirectoryContent>();
            FileManagerDirectoryContent entry = new FileManagerDirectoryContent();
            try
            {
                foreach (FileManagerDirectoryContent item in selectedItems)
                {
                    AccessPermission permission = GetPermission(path, item.Name, item.IsFile);
                    if (permission != null && (!permission.Read || !permission.Write))
                    {
                        accessMessage = permission.Message;
                        throw new UnauthorizedAccessException("'" + (path + item.Name) + "' is not accessible.  You need permission to perform the write action.");
                    }
                    AccessPermission PathPermission = GetPathPermission(path, item.IsFile);
                    if (PathPermission != null && (!PathPermission.Read || !PathPermission.Write))
                    {
                        accessMessage = permission.Message;
                        throw new UnauthorizedAccessException("'" + this.getFileNameFromPath(path) + "' is not accessible.  You need permission to perform the write action.");
                    }
                }
                foreach (FileManagerDirectoryContent fileItem in selectedItems)
                {
                    if (fileItem.IsFile)
                    {
                        path = filesPath.Replace(blobPath, "") + fileItem.FilterPath;
                        BlobClient currentFile = container.GetBlobClient(path + fileItem.Name);
                        currentFile.DeleteIfExists();
                        string absoluteFilePath = Path.Combine(Path.GetTempPath(), fileItem.Name);
                        DirectoryInfo tempDirectory = new DirectoryInfo(Path.GetTempPath());
                        foreach (string file in Directory.GetFiles(tempDirectory.ToString()))
                        {
                            if (file.ToString() == absoluteFilePath)
                            {
                             //   File.Delete(file);
                            }
                        }
                        entry.Name = fileItem.Name;
                        entry.Type = fileItem.Type;
                        entry.IsFile = fileItem.IsFile;
                        entry.Size = fileItem.Size;
                        entry.HasChild = fileItem.HasChild;
                        entry.FilterPath = path;
                        details.Add(entry);
                    }
                    else
                    {
                        path = filesPath.Replace(blobPath, "") + fileItem.FilterPath;
                        foreach (Azure.Page<BlobItem> items in container.GetBlobs(prefix: path + fileItem.Name + "/").AsPages())
                        {
                            foreach (BlobItem item in items.Values)
                            {
                                BlobClient currentFile = container.GetBlobClient(item.Name);
                                await currentFile.DeleteAsync();
                            }
                            entry.Name = fileItem.Name;
                            entry.Type = fileItem.Type;
                            entry.IsFile = fileItem.IsFile;
                            entry.Size = fileItem.Size;
                            entry.HasChild = fileItem.HasChild;
                            entry.FilterPath = path;
                            details.Add(entry);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ErrorDetails er = new ErrorDetails();
                er.Message = e.Message.ToString();
                er.Code = er.Message.Contains(" is not accessible.  You need permission") ? "401" : "417";
                if ((er.Code == "401") && !string.IsNullOrEmpty(accessMessage)) { er.Message = accessMessage; }
                removeResponse.Error = er;
                return removeResponse;
            }
            removeResponse.Files = details;
            return removeResponse;
        }

        // Upload file(s) to the storage
        //public FileManagerResponse Upload(string path, IList<IFormFile> files, string action, params FileManagerDirectoryContent[] data)
        //{
        //    return UploadAsync(files, action, path, data).GetAwaiter().GetResult();
        //}

        // Upload file(s) to the storage
        //protected async Task<FileManagerResponse> UploadAsync(IEnumerable<IFormFile> files, string action, string path, IEnumerable<object> selectedItems = null)
        //{
        //    FileManagerResponse uploadResponse = new FileManagerResponse();
        //    try
        //    {
        //        AccessPermission PathPermission = GetPathPermission(path, false);
        //        if (PathPermission != null && (!PathPermission.Read || !PathPermission.Upload))
        //        {
        //            accessMessage = PathPermission.Message;
        //            throw new UnauthorizedAccessException("'" + this.getFileNameFromPath(path) + "' is not accessible. You need permission to perform the upload action.");
        //        }
        //        foreach (IFormFile file in files)
        //        {
        //            if (files != null)
        //            {
        //                BlockBlobClient blockBlobClient = container.GetBlockBlobClient(path.Replace(blobPath, "") + file.FileName);
        //                BlobClient blockBlob = container.GetBlobClient(path.Replace(blobPath, "") + file.FileName);
        //                string fileName = file.FileName;
        //                string absoluteFilePath = Path.Combine(path, fileName);
        //                if (action == "save")
        //                {
        //                    if (!await IsFileExists(absoluteFilePath))
        //                    {
        //                        await PerformUpload(file, blockBlobClient, blockBlob);
        //                    }
        //                    else
        //                    {
        //                        existFiles.Add(fileName);
        //                    }
        //                }
        //                else if (action == "replace")
        //                {
        //                    if (await IsFileExists(absoluteFilePath))
        //                    {
        //                        await blockBlob.DeleteAsync();
        //                    }
        //                    await PerformUpload(file, blockBlobClient, blockBlob);
        //                }
        //                else if (action == "keepboth")
        //                {
        //                    string newAbsoluteFilePath = absoluteFilePath;
        //                    string newFileName = file.FileName;
        //                    int index = absoluteFilePath.LastIndexOf(".");
        //                    int indexValue = newFileName.LastIndexOf(".");
        //                    if (index >= 0)
        //                    {
        //                        newAbsoluteFilePath = absoluteFilePath.Substring(0, index);
        //                        newFileName = newFileName.Substring(0, indexValue);
        //                    }
        //                    int fileCount = 0;
        //                    while (await IsFileExists(newAbsoluteFilePath + (fileCount > 0 ? "(" + fileCount.ToString() + ")" + Path.GetExtension(fileName) : Path.GetExtension(fileName))))
        //                    {
        //                        fileCount++;
        //                    }
        //                    newAbsoluteFilePath = newFileName + (fileCount > 0 ? "(" + fileCount.ToString() + ")" : "") + Path.GetExtension(fileName);
        //                    BlobClient newBlob = container.GetBlobClient(path.Replace(blobPath, "") + newAbsoluteFilePath);
        //                    BlockBlobClient newBlockBlobClient = container.GetBlockBlobClient(path.Replace(blobPath, "") + file.FileName);
        //                    await PerformUpload(file, newBlockBlobClient, newBlob);
        //                }
        //            }
        //        }
        //        if (existFiles.Count != 0)
        //        {
        //            ErrorDetails error = new ErrorDetails();
        //            error.FileExists = existFiles;
        //            error.Code = "400";
        //            error.Message = "File Already Exists";
        //            uploadResponse.Error = error;
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        ErrorDetails er = new ErrorDetails();

        //        er.Message = (e.GetType().Name == "UnauthorizedAccessException") ? "'" + this.getFileNameFromPath(path) + "' is not accessible. You need permission to perform the upload action." : e.Message.ToString();
        //        er.Code = er.Message.Contains("is not accessible. You need permission") ? "401" : "417";
        //        if ((er.Code == "401") && !string.IsNullOrEmpty(accessMessage)) { er.Message = accessMessage; }
        //        uploadResponse.Error = er;
        //        return uploadResponse;
        //    }
        //    return uploadResponse;
        //}

        //private async Task PerformUpload(IFormFile file, BlockBlobClient blockBlobClient, BlobClient blockBlob)
        //{
        //    if (file.ContentType == "application/octet-stream")
        //    {
        //        if (HttpContext?.Request?.Form != null)
        //        {
        //            var chunkIndex = Convert.ToInt32(HttpContext.Request.Form["chunk-index"]);
        //            var totalChunk = Convert.ToInt32(HttpContext.Request.Form["total-chunk"]);
        //            using (var fileStream = file.OpenReadStream())
        //            {
        //                var blockId = Convert.ToBase64String(Encoding.UTF8.GetBytes(chunkIndex.ToString("d6")));

        //                await blockBlobClient.StageBlockAsync(blockId, fileStream);

        //                if (chunkIndex == totalChunk - 1)
        //                {
        //                    var blockList = Enumerable.Range(0, totalChunk)
        //                        .Select(i => Convert.ToBase64String(Encoding.UTF8.GetBytes(i.ToString("d6")))).ToList();

        //                    await blockBlobClient.CommitBlockListAsync(blockList);
        //                }
        //            }
        //        }
        //        else
        //        {
        //            throw new InvalidOperationException("HttpContext or Request Form data is not available.");
        //        }
        //    }
        //    else
        //    {
        //        await blockBlob.UploadAsync(file.OpenReadStream());
        //    }
        //}

        protected async Task CopyFileToTemp(string path, BlobClient blockBlob)
        {
            //using (FileStream fileStream = File.Create(path))
            //{
            //    await blockBlob.DownloadToAsync(fileStream);
            //    fileStream.Close();
            //}
        }

        //// Download file(s) from the storage
        //public virtual FileStreamResult Download(string path, string[] names = null, params FileManagerDirectoryContent[] selectedItems)
        //{
        //    return DownloadAsync(filesPath + path + "", names, selectedItems).GetAwaiter().GetResult();
        //}

        //// Download file(s) from the storage
        //protected async Task<FileStreamResult> DownloadAsync(string path, string[] names = null, params FileManagerDirectoryContent[] selectedItems)
        //{
        //    try
        //    {
        //        foreach (FileManagerDirectoryContent file in selectedItems)
        //        {
        //            AccessPermission FilePermission = GetPermission(path.Replace(this.blobPath, ""), file.Name, file.IsFile);
        //            if (FilePermission != null && (!FilePermission.Read || !FilePermission.Download))
        //            {
        //                throw new UnauthorizedAccessException("'" + this.rootName + path + file.Name + "' is not accessible. Access is denied.");
        //            }
        //            AccessPermission FolderPermission = GetPathPermission(path.Replace(this.blobPath, ""), file.IsFile);
        //            if (FolderPermission != null && (!FolderPermission.Read || !FolderPermission.Download))
        //            {
        //                throw new UnauthorizedAccessException("'" + this.rootName + path + file.Name + "' is not accessible. Access is denied.");
        //            }
        //            if (file.IsFile && selectedItems.Length == 1)
        //            {
        //                string relativeFilePath = filesPath + selectedItems[0].FilterPath;
        //                relativeFilePath = relativeFilePath.Replace(blobPath, "");
        //                // Initialize BlobClient object with the container, relative file path, and the name of the selected item in Azure Blob Storage.
        //                BlobClient blockBlob = container.GetBlobClient(relativeFilePath + selectedItems[0].Name);
        //                string absoluteFilePath = Path.GetTempPath() + selectedItems[0].Name;
        //                // Copy file from Azure Blob Storage to a temporary location using the CopyFileToTemp method.
        //                await CopyFileToTemp(absoluteFilePath, blockBlob);
        //                FileStream fileStreamInput = new FileStream(absoluteFilePath, FileMode.Open, FileAccess.Read, FileShare.Delete);
        //                FileStreamResult fileStreamResult = new FileStreamResult(fileStreamInput, "APPLICATION/octet-stream");
        //                fileStreamResult.FileDownloadName = selectedItems[0].Name;
        //                return fileStreamResult;
        //            }
        //            else
        //            {
        //                ZipArchiveEntry zipEntry = null;
        //                ZipArchive archive;
        //                string tempPath = Path.Combine(Path.GetTempPath(), "temp.zip");
        //                using (archive = ZipFile.Open(tempPath, ZipArchiveMode.Update))
        //                {
        //                    foreach (FileManagerDirectoryContent files in selectedItems)
        //                    {
        //                        if (String.IsNullOrEmpty(files.FilterPath))
        //                        {
        //                            files.FilterPath = "/";
        //                        }
        //                        string relativeFilePath = filesPath + files.FilterPath;
        //                        relativeFilePath = relativeFilePath.Replace(blobPath, "");
        //                        currentFolderName = files.Name;
        //                        if (files.IsFile)
        //                        {
        //                            BlobClient blockBlob = container.GetBlobClient(relativeFilePath + files.Name);
        //                            //if (File.Exists(Path.Combine(Path.GetTempPath(), files.Name)))
        //                            //{
        //                            //    File.Delete(Path.Combine(Path.GetTempPath(), files.Name));
        //                            //}
        //                            //string absoluteFilePath = Path.GetTempPath() + files.Name;
        //                            //await CopyFileToTemp(absoluteFilePath, blockBlob);
        //                            //zipEntry = archive.CreateEntryFromFile(absoluteFilePath, files.Name, CompressionLevel.Fastest);
        //                            //if (File.Exists(Path.Combine(Path.GetTempPath(), files.Name)))
        //                            //{
        //                            //    File.Delete(Path.Combine(Path.GetTempPath(), files.Name));
        //                            //}
        //                        }
        //                        else
        //                        {
        //                            relativeFilePath = relativeFilePath.Replace(blobPath, "");
        //                            pathValue = relativeFilePath == files.Name + files.FilterPath ? relativeFilePath : relativeFilePath + files.Name + "/";
        //                            previousFolderName = relativeFilePath == files.Name + files.FilterPath ? "" : relativeFilePath;
        //                            await DownloadFolder(relativeFilePath, files.Name, zipEntry, archive);
        //                        }
        //                    }
        //                }
        //                archive.Dispose();
        //                FileStream fileStreamInput = new FileStream(tempPath, FileMode.Open, FileAccess.Read, FileShare.Delete);
        //                FileStreamResult fileStreamResult = new FileStreamResult(fileStreamInput, "APPLICATION/octet-stream");
        //                fileStreamResult.FileDownloadName = selectedItems.Length == 1 && selectedItems[0].Name != "" ? selectedItems[0].Name + ".zip" : "Files.zip";
        //                //if (File.Exists(Path.Combine(Path.GetTempPath(), "temp.zip")))
        //                //{
        //                //    File.Delete(Path.Combine(Path.GetTempPath(), "temp.zip"));
        //                //}
        //                return fileStreamResult;
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        return null;
        //    }
        //    return null;
        //}

        //// Download folder(s) from the storage
        //private async Task DownloadFolder(string path, string folderName, ZipArchiveEntry zipEntry, ZipArchive archive)
        //{
        //    zipEntry = archive.CreateEntry(currentFolderName + "/");
        //    foreach (Azure.Page<BlobHierarchyItem> page in container.GetBlobsByHierarchy(prefix: pathValue, delimiter: "/").AsPages())
        //    {
        //        foreach (BlobItem item in page.Values.Where(item => item.IsBlob).Select(item => item.Blob))
        //        {
        //            BlobClient blob = container.GetBlobClient(item.Name);
        //            int index = blob.Name.LastIndexOf("/");
        //            string fileName = blob.Name.Substring(index + 1);
        //            string absoluteFilePath = Path.GetTempPath() + blob.Name.Split("/").Last();
        //            //if (File.Exists(absoluteFilePath))
        //            //{
        //            //    File.Delete(absoluteFilePath);
        //            //}
        //            //await CopyFileToTemp(absoluteFilePath, blob);
        //            //zipEntry = archive.CreateEntryFromFile(absoluteFilePath, currentFolderName + "\\" + fileName, CompressionLevel.Fastest);
        //            //if (File.Exists(absoluteFilePath))
        //            //{
        //            //    File.Delete(absoluteFilePath);
        //            //}
        //        }
        //        foreach (string item in page.Values.Where(item => item.IsPrefix).Select(item => item.Prefix))
        //        {
        //            string absoluteFilePath = item.Replace(blobPath, ""); // <-- Change your download target path here
        //            pathValue = absoluteFilePath;
        //            string targetPath = item.Replace(filesPath + "/", "");
        //            string folderPath = new DirectoryInfo(targetPath).Name;
        //            currentFolderName = previousFolderName.Length > 1 ? item.Replace(previousFolderName, "").Trim('/') : item.Trim('/');
        //            await DownloadFolder(absoluteFilePath, folderPath, zipEntry, archive);
        //        }
        //    }
        //}

        // Check whether the directory has child
        private async Task<bool> HasChildDirectory(string path)
        {
            List<string> prefixes = new List<string>() { };
            foreach (Azure.Page<BlobHierarchyItem> page in container.GetBlobsByHierarchy(prefix: path, delimiter: "/").AsPages())
            {
                prefixes = page.Values.Where(item => item.IsPrefix).Select(item => item.Prefix).ToList();
            }
            return prefixes.Count != 0;
        }

        // To get the file details
        private static FileManagerDirectoryContent GetFileDetails(string targetPath, FileManagerDirectoryContent fileDetails)
        {
            FileManagerDirectoryContent entry = new FileManagerDirectoryContent();
            entry.Name = fileDetails.Name;
            entry.Type = fileDetails.Type;
            entry.IsFile = fileDetails.IsFile;
            entry.Size = fileDetails.Size;
            entry.HasChild = fileDetails.HasChild;
            entry.FilterPath = targetPath.Replace(rootPath, "");
            return entry;
        }

        // To check if folder exists
        private async Task<bool> IsFolderExists(string path)
        {
            List<string> x = new List<string>() { };
            foreach (Azure.Page<BlobHierarchyItem> page in container.GetBlobsByHierarchy(prefix: path, delimiter: "/").AsPages())
            {
                x = page.Values.Where(item => item.IsPrefix).Select(item => item.Prefix).ToList();
            }
            return x.Count > 0;
        }

        // To check if file exists
        private async Task<bool> IsFileExists(string path)
        {
            BlobClient newBlob = container.GetBlobClient(path);
            return await newBlob.ExistsAsync();
        }

        // Copies file(s) or folders
        public FileManagerResponse Copy(string path, string targetPath, string[] names, string[] renameFiles, FileManagerDirectoryContent targetData, params FileManagerDirectoryContent[] data)
        {
            return CopyToAsync(path, targetPath, names, renameFiles, data).GetAwaiter().GetResult();
        }

        private async Task<FileManagerResponse> CopyToAsync(string path, string targetPath, string[] names, string[] renamedFiles = null, params FileManagerDirectoryContent[] data)
        {
            FileManagerResponse copyResponse = new FileManagerResponse();
            HashSet<string> processedItems = new HashSet<string>();
            try
            {
                renamedFiles = renamedFiles ?? Array.Empty<string>();
                foreach (FileManagerDirectoryContent item in data)
                {
                    if (processedItems.Contains(item.Name))
                    {
                        continue;
                    }
                    processedItems.Add(item.Name);
                    AccessPermission permission = GetPathPermission(path, item.IsFile);
                    if (permission != null && (!permission.Read || !permission.Copy))
                    {
                        accessMessage = permission.Message;
                        throw new UnauthorizedAccessException("'" + this.getFileNameFromPath(path) + "' is not accessible. You need permission to perform the copy action.");
                    }
                    AccessPermission pathPermission = GetPermission(path, item.Name, item.IsFile);
                    if (pathPermission != null && (!pathPermission.Read || !pathPermission.Copy))
                    {
                        accessMessage = permission.Message;
                        throw new UnauthorizedAccessException("'" + path + item.Name + "' is not accessible. You need permission to perform the copy action.");
                    }
                    if (item.IsFile)
                    {
                        if (await IsFileExists(targetPath + item.Name))
                        {
                            int index = -1;
                            if (renamedFiles.Length > 0)
                            {
                                index = Array.FindIndex(renamedFiles, Items => Items.Contains(item.Name));
                            }
                            if ((index != -1))
                            {
                                string newName = await FileRename(targetPath, item.Name);
                                CopyItems(rootPath + item.FilterPath, targetPath, item.Name, newName);
                                copiedFiles.Add(GetFileDetails(targetPath, item));
                            }
                            else
                            {
                                this.existFiles.Add(item.Name);
                            }
                        }
                        else
                        {
                            CopyItems(rootPath + item.FilterPath, targetPath, item.Name, null);
                            copiedFiles.Add(GetFileDetails(targetPath, item));
                        }
                    }
                    else
                    {
                        if (!await IsFolderExists((rootPath + item.FilterPath + item.Name)))
                        {
                            missingFiles.Add(item.Name);
                        }
                        else if (await IsFolderExists(targetPath + item.Name))
                        {
                            int index = -1;
                            if (renamedFiles.Length > 0)
                            {
                                index = Array.FindIndex(renamedFiles, Items => Items.Contains(item.Name));
                            }
                            if ((path == targetPath) || (index != -1))
                            {
                                item.Path = rootPath + item.FilterPath + item.Name;
                                item.Name = await FileRename(targetPath, item.Name);
                                CopySubFolder(item, targetPath);
                                copiedFiles.Add(GetFileDetails(targetPath, item));
                            }
                            else
                            {
                                existFiles.Add(item.Name);
                            }
                        }
                        else
                        {
                            item.Path = rootPath + item.FilterPath + item.Name;
                            CopySubFolder(item, targetPath);
                            copiedFiles.Add(GetFileDetails(targetPath, item));
                        }
                    }

                }
                copyResponse.Files = copiedFiles;
                if (existFiles.Count > 0)
                {
                    ErrorDetails error = new ErrorDetails();
                    error.FileExists = existFiles;
                    error.Code = "400";
                    error.Message = "File Already Exists";
                    copyResponse.Error = error;
                }
                if (missingFiles.Count > 0)
                {
                    string missingFilesList = missingFiles[0];
                    for (int k = 1; k < missingFiles.Count; k++)
                    {
                        missingFilesList = missingFilesList + ", " + missingFiles[k];
                    }
                    throw new FileNotFoundException(missingFilesList + " not found in given location.");
                }
                return copyResponse;
            }
            catch (Exception e)
            {
                ErrorDetails error = new ErrorDetails();
                error.Message = e.Message.ToString();
                error.Code = error.Message.Contains("is not accessible. You need permission") ? "401" : "404";
                if ((error.Code == "401") && !string.IsNullOrEmpty(accessMessage)) { error.Message = accessMessage; }
                error.FileExists = copyResponse.Error?.FileExists;
                copyResponse.Error = error;
                return copyResponse;
            }
        }

        // To iterate and copy subfolder
        private void CopySubFolder(FileManagerDirectoryContent subFolder, string targetPath)
        {
            targetPath = targetPath + subFolder.Name + "/";
            foreach (Azure.Page<BlobHierarchyItem> page in container.GetBlobsByHierarchy(prefix: subFolder.Path + "/", delimiter: "/").AsPages())
            {
                foreach (BlobItem item in page.Values.Where(item => item.IsBlob).Select(item => item.Blob))
                {
                    string name = item.Name.Replace(subFolder.Path + "/", "");
                    string sourcePath = item.Name.Replace(name, "");
                    CopyItems(sourcePath, targetPath, name, null);
                }
                foreach (string item in page.Values.Where(item => item.IsPrefix).Select(item => item.Prefix))
                {
                    FileManagerDirectoryContent itemDetail = new FileManagerDirectoryContent();
                    itemDetail.Name = item.Replace(subFolder.Path, "").Replace("/", "");
                    itemDetail.Path = subFolder.Path + "/" + itemDetail.Name;
                    CopySubFolder(itemDetail, targetPath);
                }
            }
        }

        // To iterate and copy files
        private void CopyItems(string sourcePath, string targetPath, string name, string newName)
        {
            if (newName == null)
            {
                newName = name;
            }
            BlobClient existBlob = container.GetBlobClient(sourcePath + name);
            BlobClient newBlob = container.GetBlobClient(targetPath + newName);
            newBlob.StartCopyFromUri(existBlob.Uri);
        }

        // To rename files incase of duplicates
        private async Task<string> FileRename(string newPath, string fileName)
        {
            int index = fileName.LastIndexOf(".");
            string nameNotExist = string.Empty;
            nameNotExist = index >= 0 ? fileName.Substring(0, index) : fileName;
            int fileCount = 0;
            while (index > -1 ? await IsFileExists(newPath + nameNotExist + (fileCount > 0 ? "(" + fileCount.ToString() + ")" + Path.GetExtension(fileName) : Path.GetExtension(fileName))) : await IsFolderExists(newPath + nameNotExist + (fileCount > 0 ? "(" + fileCount.ToString() + ")" + Path.GetExtension(fileName) : Path.GetExtension(fileName))))
            {
                fileCount++;
            }
            fileName = nameNotExist + (fileCount > 0 ? "(" + fileCount.ToString() + ")" : "") + Path.GetExtension(fileName);
            return await Task.Run(() =>
            {
                return fileName;
            });
        }

        // Returns the image 
        public FileStreamResult GetImage(string path, string id, bool allowCompress, ImageSize size, params FileManagerDirectoryContent[] data)
        {
            AccessPermission PathPermission = GetFilePermission("Files" + path);
            if (PathPermission != null && !PathPermission.Read)
            {
                return null;
            }
            return new FileStreamResult((new MemoryStream(new WebClient().DownloadData(filesPath + path))), "APPLICATION/octet-stream");
        }

        private async Task MoveItems(string sourcePath, string targetPath, string name, string newName)
        {
            BlobClient existBlob = container.GetBlobClient(sourcePath + name);
            CopyItems(sourcePath, targetPath, name, newName);
            await existBlob.DeleteAsync();
        }

        private async void MoveSubFolder(FileManagerDirectoryContent subFolder, string targetPath)
        {
            targetPath = targetPath + subFolder.Name + "/";
            foreach (Azure.Page<BlobHierarchyItem> page in container.GetBlobsByHierarchy(prefix: subFolder.Path + "/", delimiter: "/").AsPages())
            {
                foreach (BlobItem item in page.Values.Where(item => item.IsBlob).Select(item => item.Blob))
                {
                    string name = item.Name.Replace(subFolder.Path + "/", "");
                    string sourcePath = item.Name.Replace(name, "");
                    await MoveItems(sourcePath, targetPath, name, null);
                }
                foreach (string item in page.Values.Where(item => item.IsPrefix).Select(item => item.Prefix))
                {
                    FileManagerDirectoryContent itemDetail = new FileManagerDirectoryContent();
                    itemDetail.Name = item.Replace(subFolder.Path, "").Replace("/", "");
                    itemDetail.Path = subFolder.Path + "/" + itemDetail.Name;
                    MoveSubFolder(itemDetail, targetPath);
                }
            }
        }

        // Moves file(s) or folders
        public FileManagerResponse Move(string path, string targetPath, string[] names, string[] renameFiles, FileManagerDirectoryContent targetData, params FileManagerDirectoryContent[] data)
        {
            return MoveToAsync(path, targetPath, names, renameFiles, data).GetAwaiter().GetResult();
        }

        private async Task<FileManagerResponse> MoveToAsync(string path, string targetPath, string[] names, string[] renamedFiles = null, params FileManagerDirectoryContent[] data)
        {
            FileManagerResponse moveResponse = new FileManagerResponse();
            try
            {
                renamedFiles = renamedFiles ?? Array.Empty<string>();
                foreach (FileManagerDirectoryContent item in data)
                {
                    AccessPermission permission = GetPermission(path, item.Name, item.IsFile);
                    if (permission != null && (!permission.Read || !permission.Write))
                    {
                        accessMessage = permission.Message;
                        throw new UnauthorizedAccessException("'" + (path + item.Name) + "' is not accessible. You need permission to perform the write action.");
                    }
                    AccessPermission PathPermission = GetPathPermission(path, item.IsFile);
                    if (PathPermission != null && (!PathPermission.Read || !PathPermission.WriteContents))
                    {
                        accessMessage = PathPermission.Message;
                        throw new UnauthorizedAccessException("'" + this.getFileNameFromPath(path) + "' is not accessible. You need permission to perform the write action.");
                    }
                    if (item.IsFile)
                    {
                        if (await IsFileExists(targetPath + item.Name))
                        {
                            int index = -1;
                            if (renamedFiles.Length > 0)
                            {
                                index = Array.FindIndex(renamedFiles, Items => Items.Contains(item.Name));
                            }
                            if ((path == targetPath) || (index != -1))
                            {
                                string newName = await FileRename(targetPath, item.Name);
                                await MoveItems(rootPath + item.FilterPath, targetPath, item.Name, newName);
                                copiedFiles.Add(GetFileDetails(targetPath, item));
                            }
                            else
                            {
                                this.existFiles.Add(item.Name);
                            }
                        }
                        else
                        {
                            await MoveItems(rootPath + item.FilterPath, targetPath, item.Name, null);
                            copiedFiles.Add(GetFileDetails(targetPath, item));
                        }
                    }
                    else
                    {
                        if (!await IsFolderExists(rootPath + item.FilterPath + item.Name))
                        {
                            missingFiles.Add(item.Name);
                        }
                        else if (await IsFolderExists(targetPath + item.Name))
                        {
                            int index = -1;
                            if (renamedFiles.Length > 0)
                            {
                                index = Array.FindIndex(renamedFiles, Items => Items.Contains(item.Name));
                            }
                            if ((path == targetPath) || (index != -1))
                            {
                                item.Path = rootPath + item.FilterPath + item.Name;
                                item.Name = await FileRename(targetPath, item.Name);
                                MoveSubFolder(item, targetPath);
                                copiedFiles.Add(GetFileDetails(targetPath, item));
                            }
                            else
                            {
                                existFiles.Add(item.Name);
                            }
                        }
                        else
                        {
                            item.Path = rootPath + item.FilterPath + item.Name;
                            MoveSubFolder(item, targetPath);
                            copiedFiles.Add(GetFileDetails(targetPath, item));
                        }
                    }
                }
                moveResponse.Files = copiedFiles;
                if (existFiles.Count > 0)
                {
                    ErrorDetails error = new ErrorDetails();
                    error.FileExists = existFiles;
                    error.Code = "400";
                    error.Message = "File Already Exists";
                    moveResponse.Error = error;
                }
                if (missingFiles.Count > 0)
                {
                    string nameList = missingFiles[0];
                    for (int k = 1; k < missingFiles.Count; k++)
                    {
                        nameList = nameList + ", " + missingFiles[k];
                    }
                    throw new FileNotFoundException(nameList + " not found in given location.");
                }
                return moveResponse;
            }
            catch (Exception e)
            {
                ErrorDetails error = new ErrorDetails();
                error.Message = e.Message.ToString();
                error.Code = error.Message.Contains("is not accessible. You need permission") ? "401" : "404";
                if ((error.Code == "401") && !string.IsNullOrEmpty(accessMessage)) { error.Message = accessMessage; }
                error.FileExists = moveResponse.Error?.FileExists;
                moveResponse.Error = error;
                return moveResponse;
            }
        }

        // Search for file(s) or folders
        public FileManagerResponse Search(string path, string searchString, bool showHiddenItems, bool caseSensitive, params FileManagerDirectoryContent[] data)
        {
            directoryContentItems.Clear();
            FileManagerResponse searchResponse = GetFiles(path, searchString);
            directoryContentItems.AddRange(searchResponse.Files);
            GetAllFiles(path, searchResponse);
            searchResponse.Files = directoryContentItems.Where(item => new Regex(WildcardToRegex(searchString), (caseSensitive ? RegexOptions.None : RegexOptions.IgnoreCase)).IsMatch(item.Name));
            return searchResponse;
        }

        // Gets all files
        protected virtual void GetAllFiles(string path, FileManagerResponse data)
        {
            FileManagerResponse directoryList = new FileManagerResponse();
            directoryList.Files = data.Files.Where(item => item.IsFile == false);
            for (int i = 0; i < directoryList.Files.Count(); i++)
            {
                FileManagerResponse innerData = GetFiles(path,"");
                innerData.Files = innerData.Files.Select(file => new FileManagerDirectoryContent
                {
                    Name = file.Name,
                    Type = file.Type,
                    IsFile = file.IsFile,
                    Size = file.Size,
                    HasChild = file.HasChild,
                    FilterPath = (file.FilterPath)
                });
                directoryContentItems.AddRange(innerData.Files);
                GetAllFiles(path + directoryList.Files.ElementAt(i).Name + "/", innerData);
            }
        }

        protected virtual string WildcardToRegex(string pattern)
        {
            return "^" + Regex.Escape(pattern).Replace(@"\*", ".*").Replace(@"\?", ".") + "$";
        }

        protected virtual string[] GetFolderDetails(string path)
        {
            string[] str_array = path.Split('/'), fileDetails = new string[2];
            string parentPath = "";
            for (int i = 0; i < str_array.Length - 2; i++)
            {
                parentPath += str_array[i] + "/";
            }
            fileDetails[0] = parentPath;
            fileDetails[1] = str_array[str_array.Length - 2];
            return fileDetails;
        }
        protected virtual string GetPath(string path)
        {
            String fullPath = (this.blobPath + path);
            return fullPath;
        }
        protected virtual bool HasPermission(Permission rule)
        {
            return rule == Permission.Allow ? true : false;
        }
        protected virtual AccessPermission UpdateFileRules(AccessPermission filePermission, AccessRule fileRule)
        {
            filePermission.Copy = HasPermission(fileRule.Copy);
            filePermission.Download = HasPermission(fileRule.Download);
            filePermission.Write = HasPermission(fileRule.Write);
            filePermission.Read = HasPermission(fileRule.Read);
            filePermission.Message = string.IsNullOrEmpty(fileRule.Message) ? string.Empty : fileRule.Message;
            return filePermission;
        }

        protected virtual AccessPermission GetPermission(string location, string name, bool isFile)
        {
            AccessPermission FilePermission = new AccessPermission();
            if (isFile)
            {
                if (this.AccessDetails.AccessRules == null) return null;
                string nameExtension = Path.GetExtension(name).ToLower();
                string fileName = Path.GetFileNameWithoutExtension(name);
                string currentPath = GetPath(location);
                //string currentPath = (location + name+"/");
                foreach (AccessRule fileRule in AccessDetails.AccessRules)
                {
                    if (!string.IsNullOrEmpty(fileRule.Path) && fileRule.IsFile && (fileRule.Role == null || fileRule.Role == AccessDetails.Role))
                    {
                        if (fileRule.Path.IndexOf("*.*") > -1)
                        {
                            string parentPath = fileRule.Path.Substring(0, fileRule.Path.IndexOf("*.*"));
                            if (currentPath.IndexOf(GetPath(parentPath)) == 0 || parentPath == "")
                            {
                                FilePermission = UpdateFileRules(FilePermission, fileRule);
                            }
                        }
                        else if (fileRule.Path.IndexOf("*.") > -1)
                        {
                            string pathExtension = Path.GetExtension(fileRule.Path).ToLower();
                            string parentPath = fileRule.Path.Substring(0, fileRule.Path.IndexOf("*."));
                            if ((GetPath(parentPath) == currentPath || parentPath == "") && nameExtension == pathExtension)
                            {
                                FilePermission = UpdateFileRules(FilePermission, fileRule);
                            }
                        }
                        else if (fileRule.Path.IndexOf(".*") > -1)
                        {
                            string pathName = Path.GetFileNameWithoutExtension(fileRule.Path);
                            string parentPath = fileRule.Path.Substring(0, fileRule.Path.IndexOf(pathName + ".*"));
                            if ((GetPath(parentPath) == currentPath || parentPath == "") && fileName == pathName)
                            {
                                FilePermission = UpdateFileRules(FilePermission, fileRule);
                            }
                        }
                        else if (GetPath(fileRule.Path) == GetPath(location + name) || (GetPath(fileRule.Path) == GetPath(location + fileName)))
                        {
                            FilePermission = UpdateFileRules(FilePermission, fileRule);
                        }
                    }
                }
                return FilePermission;
            }
            else
            {
                if (AccessDetails.AccessRules == null) { return null; }
                foreach (AccessRule folderRule in AccessDetails.AccessRules)
                {
                    if (folderRule.Path != null && folderRule.IsFile == false && (folderRule.Role == null || folderRule.Role == AccessDetails.Role))
                    {
                        if (folderRule.Path.IndexOf("*") > -1)
                        {
                            string parentPath = folderRule.Path.Substring(0, folderRule.Path.IndexOf("*"));
                            if ((location + name).IndexOf(GetPath(parentPath)) == 0 || parentPath == "")
                            {
                                FilePermission = UpdateFolderRules(FilePermission, folderRule);
                            }
                        }
                        else if (GetPath(folderRule.Path) == (location + name) || GetPath(folderRule.Path) == (location + name + Path.DirectorySeparatorChar) || GetPath(folderRule.Path) == (location + name + "/"))
                        {
                            FilePermission = UpdateFolderRules(FilePermission, folderRule);
                        }
                        else if ((location + name).IndexOf(GetPath(folderRule.Path)) == 0)
                        {
                            FilePermission = UpdateFolderRules(FilePermission, folderRule);
                        }
                    }
                }
                return FilePermission;
            }
        }
        protected virtual AccessPermission UpdateFolderRules(AccessPermission folderPermission, AccessRule folderRule)
        {
            folderPermission.Copy = HasPermission(folderRule.Copy);
            folderPermission.Download = HasPermission(folderRule.Download);
            folderPermission.Write = HasPermission(folderRule.Write);
            folderPermission.WriteContents = HasPermission(folderRule.WriteContents);
            folderPermission.Read = HasPermission(folderRule.Read);
            folderPermission.Upload = HasPermission(folderRule.Upload);
            folderPermission.Message = string.IsNullOrEmpty(folderRule.Message) ? string.Empty : folderRule.Message;
            return folderPermission;
        }

        protected virtual AccessPermission GetPathPermission(string path, bool isFile)
        {
            string[] fileDetails = GetFolderDetails(path);
            if (isFile)
            {
                return GetPermission(GetPath(fileDetails[0]), fileDetails[1], true);
            }
            return GetPermission(GetPath(fileDetails[0]), fileDetails[1], false);
        }
        private string getFileNameFromPath(string path)
        {
            int index = path.LastIndexOf("/");
            return path.Remove(index);
        }
        protected virtual AccessPermission GetFilePermission(string path)
        {
            string parentPath = path.Substring(0, path.LastIndexOf("/") + 1);
            string fileName = Path.GetFileName(path);
            return GetPermission(parentPath, fileName, true);
        }

        public string ToCamelCase(object userData)
        {
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            };

            return System.Text.Json.JsonSerializer.Serialize(userData, options);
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
        public virtual async Task<Project> GetLastChildOrNullAsync(int? parentId)
        {
            IOrderedQueryable<Project> queryable = from ou in _projectRepository.GetAll()
                                                   where ou.ParentId == parentId
                                                   orderby ou.Code descending
                                                   select ou;
            return await AsyncQueryableExecuter.FirstOrDefaultAsync(queryable);
        }

        public virtual async Task<string> GetCodeAsync(int id)
        {
            return (await _projectRepository.GetAsync(id)).Code;
        }
        public async Task<ActionResult> Report()
        {
            var report = new DocumentManagementReport();
            int tenantId = 0;
            long userId = 0;
            tenantId = (int)_abpSession.TenantId;
            userId = (long)_abpSession.UserId;

            report.Parameters["TenantId"].Value = tenantId;
            report.Parameters["UserId"].Value = userId;
            // Get objectives for dropdown
            var documentType = await _documentManagementsAppService.GetAllDocumentTypeForTableDropdown();

            // Configure the parameter with lookup settings
            var objParam = report.Parameters["DocumentTypeId"];
            if (objParam != null)
            {
                objParam.LookUpSettings = new DynamicListLookUpSettings
                {
                    DataSource = documentType,
                    DisplayMember = "DisplayName",
                    ValueMember = "Id"
                };
                objParam.Visible = true; // Ensure parameter is visible
                objParam.MultiValue = false; // Ensure single selection
                objParam.Description = "Select Document Type"; // Optional: Friendly name
                objParam.Value = 0;
                // Set default value
                //if (documentType.Any())
                //{
                //    objParam.Value = documentType.First().Id;
                //}
            }
            report.RequestParameters = true;
            // Handle parameter submission
            
            report.DataSourceDemanded += (s, e) =>
            {
                int tenantId = 0;
                long userId = 0;
                tenantId = (int)_abpSession.TenantId;
                userId = (long)_abpSession.UserId;

                report.Parameters["TenantId"].Value = tenantId;
                report.Parameters["UserId"].Value = userId;
                UpdateReportData(s as DocumentManagementReport, null);
            };

            var initialObjectiveId = objParam?.Value != null ? Convert.ToInt32(objParam.Value) : (documentType.Any() ? documentType.First().Id : 0);
            if (initialObjectiveId > 0)
            {
                var initialObjective = await _documentManagementsAppService.GetObjectiveType(initialObjectiveId);
                report.DataSource = initialObjective;
            }

            return View(report);
        }
        private void UpdateReportData(DocumentManagementReport report, ParametersRequestEventArgs e)
        {
            int selectedId = 0;

            // Get the selected ID either from event args or from report parameter
            if (e != null)
            {
                var parameter = e.ParametersInformation.FirstOrDefault(p => p.Parameter.Name == "DocumentTypeId");
                if (parameter != null)
                {
                    selectedId = Convert.ToInt32(parameter.Parameter.Value);
                }
            }
            else if (report.Parameters["DocumentTypeId"]?.Value != null)
            {
                selectedId = Convert.ToInt32(report.Parameters["DocumentTypeId"].Value);
            }

            if (selectedId > 0)
            {
               // GetDocumentManagementForViewDto objective = _documentManagementsAppService.GetObjectiveType(selectedId).GetAwaiter().GetResult();
                var documentmanagement = _documentManagementsAppService.GetObjectiveType(selectedId).GetAwaiter().GetResult();
                if (documentmanagement != null && documentmanagement.Count > 0)
                {
                    // Update main report
                    report.DataSource = documentmanagement;
                }
                
            }
        }

        //[IgnoreAntiforgeryToken]
        //public IActionResult Open(IFormCollection openRequest)
        //{
        //    OpenRequest open = new OpenRequest();
        //    open.File = openRequest.Files[0];
        //    return Content(Workbook.Open(open));
        //}
        //[AcceptVerbs("Post")]
        //[HttpPost]
        //[Route("Save")]
        //[IgnoreAntiforgeryToken]
        //public async void Save(SaveSettings saveSettings)
        //{
        //    var data = saveSettings.FileName.Split('-');
        //    saveSettings.FileName = data[0];


        //    ExcelEngine excelEngine = new ExcelEngine();
        //    IApplication application = excelEngine.Excel;
        //    // Convert Spreadsheet data as Stream
        //    Stream fileStream = Workbook.Save<Stream>(saveSettings);
        //    IWorkbook workbook = application.Workbooks.Open(fileStream);
        //    string tenant = "Next Level";

        //    tenant = _tenantManager.GetByIdAsync(AbpSession.TenantId.Value).Result.TenancyName;
        //    var getDocumentManagementForEditOutput = await _documentManagementsAppService.GetDocumentManagementForEdit(new EntityDto { Id = (int)data[1] });

        //    //// Add your code to get files from database
        //    var dir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant, "DocumentManagement", getDocumentManagementForEditOutput.OrganizationUnitDisplayName, getDocumentManagementForEditOutput.DocumentCategoryDocumentCategoryName, saveSettings.FileName);
        //    FileStream outputStream = new FileStream(dir, FileMode.Create, FileAccess.ReadWrite);
    
        //    //    if (document.Revisions[i].Author == getDocumentManagementForEditOutput.UserName)
        //    //        document.Revisions[i].Reject();
        //    //    //Resets to last item when reject the moving related revisions.
        //    //    if (i > document.Revisions.Count - 1)
        //    //        i = document.Revisions.Count;
        //    //}

        //    workbook.SaveAs(outputStream);
        //    workbook.Close();
        //    outputStream.Dispose();

        //}
    }
    //[Route("api/[controller]")]
    //public class DocumentEditorController : GRCControllerBase
    //{
    //    private readonly IHostEnvironment _env;
    //    private IMemoryCache _cache;
    //    private readonly TenantManager _tenantManager;
    //    private IDistributedCache _distributedCache;
    //    private readonly IDocumentManagementsAppService _documentManagementsAppService;

    //    public DocumentEditorController(IDocumentManagementsAppService documentManagementsAppService, IDistributedCache distributedCache, TenantManager tenantManager, IHostEnvironment env, IMemoryCache cache)
    //    {

    //        _env = env;
    //        _cache = cache;
    //        _tenantManager = tenantManager;
    //        _distributedCache = distributedCache;
    //        _documentManagementsAppService = documentManagementsAppService;
    //    }

    //    [AcceptVerbs("Post")]
    //    [HttpPost]
    //    [Route("LoadDefault")]
    //    [IgnoreAntiforgeryToken]
    //    public async Task<string> LoadDefault([FromQuery] string filePath, [FromQuery] string fileName)
    //    {
    //        //  string tenant = "Next Level";


    //        //      tenant = _tenantManager.GetByIdAsync(tenantId).Result.TenancyName;
    //        //  var getDocumentManagementForEditOutput = await _documentManagementsAppService.GetDocumentManagementForEdit(new EntityDto { Id = (int)id });

    //        // Add your code to get files from database
    //        var dir = Path.Combine(_env.ContentRootPath + filePath.Replace("/", "\\"), fileName);


    //        if (!System.IO.File.Exists(dir))
    //            return null;
    //        Stream stream = System.IO.File.OpenRead(dir);
    //        stream.Position = 0;
    //        // In database if document is stored as varbinary format. Convert it in to Stream and then pass the stream to Load method
    //        Syncfusion.EJ2.DocumentEditor.WordDocument document = Syncfusion.EJ2.DocumentEditor.WordDocument.Load(stream, Syncfusion.EJ2.DocumentEditor.FormatType.Docx);
    //        string json = JsonConvert.SerializeObject(document);
    //        document.Dispose();
    //        stream.Close();
    //        return json;
    //    }


    //    [AcceptVerbs("Post")]
    //    [HttpPost]
    //    [Route("Import")]
    //    [IgnoreAntiforgeryToken]
    //    public string Import(IFormCollection data)
    //    {

    //        Stream stream = new MemoryStream();
    //        string type = "docx";
    //        if (data.Files.Count == 0)
    //            return null;
    //        IFormFile file = data.Files[0];
    //        int index = file.FileName.LastIndexOf('.');
    //        type = index > -1 && index < file.FileName.Length - 1 ? file.FileName.Substring(index + 1) : "";
    //        file.CopyTo(stream);
    //        stream.Position = 0;

    //        Syncfusion.EJ2.DocumentEditor.WordDocument document = Syncfusion.EJ2.DocumentEditor.WordDocument.Load(stream, GetFormatType(type.ToLower()));
    //        string json = JsonConvert.SerializeObject(document);
    //        document.Dispose();
    //        return json;
    //    }

    //    //Save document in wwwroot folder.
    //    [AcceptVerbs("Post")]
    //    [HttpPost]
    //    [Route("Save")]
    //    [IgnoreAntiforgeryToken]
    //    public async Task<string> Save([FromBody] CustomParameter param)
    //    {
    //        string tenant = "Next Level";


    //        tenant = _tenantManager.GetByIdAsync(param.tenantId).Result.TenancyName;
    //        var getDocumentManagementForEditOutput = await _documentManagementsAppService.GetDocumentManagementForEdit(new EntityDto { Id = (int)param.id });

    //        // Add your code to get files from database
    //        var dir = Path.Combine(_env.ContentRootPath + getDocumentManagementForEditOutput.DocumentManagement.FilePath.Replace("/", "\\"), getDocumentManagementForEditOutput.DocumentManagement.FileName);
    //        int index = param.fileName.LastIndexOf('.');
    //        string type = index > -1 && index < param.fileName.Length - 1 ? param.fileName.Substring(index + 1) : "";
    //        Byte[] byteArray = Convert.FromBase64String(param.documentData);
    //        Stream stream = new MemoryStream(byteArray);
    //        Syncfusion.EJ2.DocumentEditor.FormatType Ftype = GetFormatType(type);
    //        try
    //        {
    //            FileStream fileStream = new FileStream(dir, FileMode.Create, FileAccess.ReadWrite);

    //            if (Ftype != Syncfusion.EJ2.DocumentEditor.FormatType.Docx)
    //            {
    //                Syncfusion.DocIO.DLS.WordDocument document = new Syncfusion.DocIO.DLS.WordDocument(stream, Syncfusion.DocIO.FormatType.Docx);
    //                document.Save(fileStream, Syncfusion.DocIO.FormatType.Docx);
    //                document.Close();
    //            }
    //            else
    //            {
    //                stream.Position = 0;
    //                stream.CopyTo(fileStream);
    //            }
    //            stream.Dispose();
    //            fileStream.Dispose();
    //            return "Sucess";
    //        }
    //        catch
    //        {
    //            Console.WriteLine("err");
    //            return "Failure";
    //        }
    //    }


    //    [AcceptVerbs("Post")]
    //    [HttpPost]
    //    [Route("SystemClipboard")]
    //    public string SystemClipboard([FromBody] CustomParameter param)
    //    {
    //        if (param.content != null && param.content != "")
    //        {
    //            Syncfusion.EJ2.DocumentEditor.WordDocument document = Syncfusion.EJ2.DocumentEditor.WordDocument.LoadString(param.content, GetFormatType(param.type.ToLower()));
    //            string json = Newtonsoft.Json.JsonConvert.SerializeObject(document);
    //            document.Dispose();
    //            return json;
    //        }
    //        return "";
    //    }

    //    [AcceptVerbs("Post")]
    //    [HttpPost]
    //    [Route("RestrictEditing")]
    //    public string[] RestrictEditing([FromBody] CustomRestrictParameter param)
    //    {
    //        if (param.passwordBase64 == "" && param.passwordBase64 == null)
    //            return null;
    //        return Syncfusion.EJ2.DocumentEditor.WordDocument.ComputeHash(param.passwordBase64, param.saltBase64, param.spinCount);
    //    }

    //    internal static Syncfusion.EJ2.DocumentEditor.FormatType GetFormatType(string format)
    //    {
    //        if (string.IsNullOrEmpty(format))
    //            throw new NotSupportedException("EJ2 Document editor does not support this file format.");
    //        switch (format.ToLower())
    //        {
    //            case "dotx":
    //            case "docx":
    //            case "docm":
    //            case "dotm":
    //                return Syncfusion.EJ2.DocumentEditor.FormatType.Docx;
    //            case "dot":
    //            case "doc":
    //                return Syncfusion.EJ2.DocumentEditor.FormatType.Doc;
    //            case "rtf":
    //            case ".rtf":
    //                return Syncfusion.EJ2.DocumentEditor.FormatType.Rtf;
    //            case "txt":
    //                return Syncfusion.EJ2.DocumentEditor.FormatType.Txt;
    //            case "xml":
    //                return Syncfusion.EJ2.DocumentEditor.FormatType.WordML;
    //            case "html":
    //            case ".html":
    //                return Syncfusion.EJ2.DocumentEditor.FormatType.Html;
    //            default:
    //                throw new NotSupportedException("EJ2 Document editor does not support this file format.");
    //        }
    //    }

    //    internal WDocument GetDocument(IFormCollection data)
    //    {
    //        Stream stream = new MemoryStream();
    //        if (data.Files.Count == 0)
    //            return null;
    //        IFormFile file = data.Files[0];

    //        file.CopyTo(stream);
    //        stream.Position = 0;

    //        WDocument document = new WDocument(stream, WFormatType.Docx);
    //        stream.Dispose();
    //        return document;
    //    }

    //    [AcceptVerbs("Post")]
    //    [HttpPost]
    //    [Route("Load")]
    //    [IgnoreAntiforgeryToken]
    //    public IActionResult Load([FromBody] Dictionary<string, string> jsonObject)
    //    {
    //        PdfRenderer pdfviewer = new PdfRenderer(_cache, _distributedCache);
    //        MemoryStream stream = new MemoryStream();
    //        object jsonResult = new object();
    //        if (jsonObject != null && jsonObject.ContainsKey("document"))
    //        {
    //            if (bool.Parse(jsonObject["isFileName"]))
    //            {
    //                string documentPath = GetDocumentPath(jsonObject["document"]);
    //                if (!string.IsNullOrEmpty(documentPath))
    //                {
    //                    byte[] bytes = System.IO.File.ReadAllBytes(documentPath);
    //                    stream = new MemoryStream(bytes);
    //                }
    //                else
    //                {
    //                    string fileName = jsonObject["document"].Split(new string[] { "://" }, StringSplitOptions.None)[0];

    //                    if (fileName == "http" || fileName == "https")
    //                    {
    //                        WebClient WebClient = new WebClient();

    //                        byte[] pdfDoc = WebClient.DownloadData(jsonObject["document"]);

    //                        stream = new MemoryStream(pdfDoc);
    //                    }
    //                    else
    //                    {
    //                        return this.Content(jsonObject["document"] + " is not found");
    //                    }
    //                }
    //            }
    //            else
    //            {
    //                byte[] bytes = Convert.FromBase64String(jsonObject["document"]);
    //                stream = new MemoryStream(bytes);
    //            }
    //        }
    //        jsonResult = pdfviewer.Load(stream, jsonObject);
    //        return Content(JsonConvert.SerializeObject(jsonResult));
    //    }
    //    [AcceptVerbs("Post")]
    //    [HttpPost]
    //    [Route("RenderPdfPages")]
    //    [IgnoreAntiforgeryToken]
    //    public IActionResult RenderPdfPages([FromBody] Dictionary<string, string> jsonObject)
    //    {
    //        PdfRenderer pdfviewer = new PdfRenderer(_cache);
    //        object jsonResult = pdfviewer.GetPage(jsonObject);
    //        return Content(JsonConvert.SerializeObject(jsonResult));
    //    }
    //    [AcceptVerbs("Post")]
    //    [HttpPost]
    //    [Route("RenderAnnotationComments")]
    //    [IgnoreAntiforgeryToken]
    //    public IActionResult RenderAnnotationComments([FromBody] Dictionary<string, string> jsonObject)
    //    {
    //        PdfRenderer pdfviewer = new PdfRenderer(_cache);
    //        object jsonResult = pdfviewer.GetAnnotationComments(jsonObject);
    //        return Content(JsonConvert.SerializeObject(jsonResult));
    //    }
    //    [AcceptVerbs("Post")]
    //    [HttpPost]
    //    [Route("Unload")]
    //    [IgnoreAntiforgeryToken]
    //    public IActionResult Unload([FromBody] Dictionary<string, string> jsonObject)
    //    {
    //        PdfRenderer pdfviewer = new PdfRenderer(_cache);
    //        pdfviewer.ClearCache(jsonObject);
    //        return this.Content("Document cache is cleared");
    //    }
    //    [AcceptVerbs("Post")]
    //    [HttpPost]
    //    [Route("RenderThumbnailImages")]
    //    [IgnoreAntiforgeryToken]
    //    public IActionResult RenderThumbnailImages([FromBody] Dictionary<string, string> jsonObject)
    //    {
    //        PdfRenderer pdfviewer = new PdfRenderer(_cache);
    //        object result = pdfviewer.GetThumbnailImages(jsonObject);
    //        return Content(JsonConvert.SerializeObject(result));
    //    }
    //    [AcceptVerbs("Post")]
    //    [HttpPost]
    //    [Route("Bookmarks")]
    //    [IgnoreAntiforgeryToken]
    //    public IActionResult Bookmarks([FromBody] Dictionary<string, string> jsonObject)
    //    {
    //        PdfRenderer pdfviewer = new PdfRenderer(_cache);
    //        object jsonResult = pdfviewer.GetBookmarks(jsonObject);
    //        return Content(JsonConvert.SerializeObject(jsonResult));
    //    }
    //    [AcceptVerbs("Post")]
    //    [HttpPost]
    //    [Route("Download")]
    //    [IgnoreAntiforgeryToken]
    //    public IActionResult Download([FromBody] Dictionary<string, string> jsonObject)
    //    {
    //        PdfRenderer pdfviewer = new PdfRenderer(_cache);
    //        string documentBase = pdfviewer.GetDocumentAsBase64(jsonObject);
    //        return Content(documentBase);
    //    }
    //    [AcceptVerbs("Post")]
    //    [HttpPost]
    //    [Route("PrintImages")]
    //    [IgnoreAntiforgeryToken]
    //    public IActionResult PrintImages([FromBody] Dictionary<string, string> jsonObject)
    //    {
    //        PdfRenderer pdfviewer = new PdfRenderer(_cache);
    //        object pageImage = pdfviewer.GetPrintImage(jsonObject);
    //        return Content(JsonConvert.SerializeObject(pageImage));
    //    }
    //    [AcceptVerbs("Post")]
    //    [HttpPost]
    //    [Route("ExportAnnotations")]
    //    [IgnoreAntiforgeryToken]
    //    public IActionResult ExportAnnotations([FromBody] Dictionary<string, string> jsonObject)
    //    {
    //        PdfRenderer pdfviewer = new PdfRenderer(_cache);
    //        string jsonResult = pdfviewer.ExportAnnotation(jsonObject);
    //        return Content(jsonResult);
    //    }
    //    [AcceptVerbs("Post")]
    //    [HttpPost]
    //    [Route("ImportAnnotations")]
    //    [IgnoreAntiforgeryToken]
    //    public IActionResult ImportAnnotations([FromBody] Dictionary<string, string> jsonObject)
    //    {
    //        PdfRenderer pdfviewer = new PdfRenderer(_cache);
    //        string jsonResult = string.Empty;
    //        if (jsonObject != null && jsonObject.ContainsKey("fileName"))
    //        {
    //            string documentPath = GetDocumentPath(jsonObject["fileName"]);
    //            if (!string.IsNullOrEmpty(documentPath))
    //            {
    //                jsonResult = System.IO.File.ReadAllText(documentPath);
    //            }
    //            else
    //            {
    //                return Content(jsonObject["document"] + " is not found");
    //            }
    //        }
    //        return Content(jsonResult);
    //    }
    //    private string GetDocumentPath(string document)
    //    {
    //        string documentPath = string.Empty;
    //        if (!System.IO.File.Exists(document))
    //        {
    //            var Sourcedir = Path.Combine(_env.ContentRootPath + document.Replace("/", "\\"));

    //            if (System.IO.File.Exists(Sourcedir))
    //                documentPath = Sourcedir;
    //        }
    //        else
    //        {
    //            documentPath = document;
    //        }
    //        return documentPath;
    //    }
    //    public class CustomParameter
    //    {
    //        public string content { get; set; }
    //        public string type { get; set; }
    //        public string fileName { get; set; }
    //        public int tenantId { get; set; }


    //        public string documentData { get; set; }
    //        public int id { get; set; }


    //    }

    //    public class CustomRestrictParameter
    //    {
    //        public string passwordBase64 { get; set; }
    //        public string saltBase64 { get; set; }
    //        public int spinCount { get; set; }
    //    }
    //}



    internal class SwimLaneModel
    {
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("type")]
        [JsonProperty("type")]
        public string Type { get; set; }

        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("lanes")]
        [JsonProperty("lanes")]
        public List<Lane> Lanes { get; set; }

        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("orientation")]
        [JsonProperty("orientation")]
        public string Orientation { get; set; }

        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("isLane")]
        [JsonProperty("isLane")]
        public bool IsLane { get; set; }

        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("isPhase")]
        [JsonProperty("isPhase")]
        public bool IsPhase { get; set; }
    }

    public class SwimLane
    {
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("type")]
        [JsonProperty("type")]
        public string Type
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("header")]
        [JsonProperty("header")]
        public Header Header
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("lanes")]
        [JsonProperty("lanes")]
        public List<Lane> Lanes
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("phases")]
        [JsonProperty("phases")]
        public List<Phase> Phases
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("phaseSize")]
        [JsonProperty("phaseSize")]
        public double PhaseSize
        {
            get;
            set;
        }
    }

    public class Header
    {
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("annotation")]
        [JsonProperty("annotation")]
        public object Annotation
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("height")]
        [JsonProperty("height")]
        public double Height
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("width")]
        [JsonProperty("width")]
        public double Width
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("orientation")]
        [JsonProperty("orientation")]
        public string Orientation
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("style")]
        [JsonProperty("style")]
        public DiagramTextStyle Style
        {
            get;
            set;
        }
    }

    public class Lane
    {
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("id")]
        [JsonProperty("id")]
        public string Id
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("header")]
        [JsonProperty("header")]
        public Header Header
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("style")]
        [JsonProperty("style")]
        public DiagramTextStyle Style
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("height")]
        [JsonProperty("height")]
        public double Height
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("width")]
        [JsonProperty("width")]
        public double Width
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("children")]
        [JsonProperty("children")]
        public List<DiagramNode> Children
        {
            get;
            set;
        }
    }

    public class Phase
    {
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("id")]
        [JsonProperty("id")]
        public string Id
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("offset")]
        [JsonProperty("offset")]
        public double Offset
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("style")]
        [JsonProperty("style")]
        public DiagramTextStyle Style
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("header")]
        [JsonProperty("header")]
        public Header Header
        {
            get;
            set;
        }
    }

    public class MenuItems
    {
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("text")]
        [JsonProperty("text")]
        public string Text
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("id")]
        [JsonProperty("id")]
        public string Id
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("target")]
        [JsonProperty("target")]
        public string Target
        {
            get;
            set;
        }
    }
}
