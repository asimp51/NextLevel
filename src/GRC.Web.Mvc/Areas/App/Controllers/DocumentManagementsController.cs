using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.DocumentManagements;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.DocumentControl;
using GRC.DocumentControl.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.Collections.Generic;
using Abp.Domain.Repositories;
using System.Linq;
using Azure.AI.OpenAI;
using Azure;
using System.Linq.Dynamic.Core;
using Syncfusion.EJ2.PdfViewer;
using System.IO;
using GRC.Authorization.Users;
using GRC.MultiTenancy;
using Microsoft.Extensions.Hosting;
using Abp.Runtime.Session;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocIO;
using Syncfusion.XlsIO;
using MariGold.OpenXHTML;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Syncfusion.EJ2.DocumentEditor;
using Microsoft.AspNetCore.Cors;
using WDocument = Syncfusion.DocIO.DLS.WordDocument;
using WFormatType = Syncfusion.DocIO.FormatType;
using Syncfusion.EJ2.Spreadsheet;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Syncfusion.EJ2.Diagrams;
using System.ComponentModel;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM;
using System.Net;

using GRC.Status;
using System.Collections;
using GRC.WorkManagement;
using Abp.IO.Extensions;
using Abp.UI;
using DinkToPdf;
using DinkToPdf.Contracts;
using GRC.WorkManagement.Dtos;
using GRC.Web.Areas.App.Models.ProjectFiles;
using GRC.Web.Areas.App.Models.Projects;
using Abp.Organizations;
using static SkiaSharp.HarfBuzz.SKShaper;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using static GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.AuditStats.AuditStatsViewComponent;
using static DevExpress.Xpo.Helpers.AssociatedCollectionCriteriaHelper;
using OpenAI_API;
using static IdentityServer4.Models.IdentityResources;
using System.Threading;
using static DevExpress.Xpo.Helpers.CannotLoadObjectsHelper;
using GRC.Configuration;
using Microsoft.Extensions.Configuration;
using Abp.Runtime.Security;
using DevExpress.DashboardWeb;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_DocumentManagements)]
    public class DocumentManagementsController : GRCControllerBase
    {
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

        public DocumentManagementsController(IAppConfigurationAccessor configurationAccessor,IRepository<Project> projectRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<ProjectFileWorkflow> projectFileWorkflowRepository, IProjectFilesAppService projectFilesAppService, IConverter converter, IProjectsAppService projectsAppService, IRepository<ProjectFile> projectFileRepository, IRepository<Todolist> todolistRepository, TenantManager tenantManager, UserManager userManager, IHostEnvironment env, IRepository<DocumentChangeRight> documentChangeRightRepository, IRepository<DocumentViewRight> documentViewRightRepository, IRepository<DocumentManagementReviewer> documentManagementReviewerRepository, IRepository<MediaType> mediaTypeRepository, IRepository<DocumentFlowLine> documentFlowLineRepository, IDocumentManagementsAppService documentManagementsAppService)
        {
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
            var getProjectForViewDto = await _documentManagementsAppService.GetProjectChilds(id, Type,0);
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
            if(filedata.ResolutionStatus==3)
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
        public async Task<PartialViewResult> FileExplorer(int id)
        {
            var ProjectUserList = await _documentManagementsAppService.GetProjectUsers(id); //await _projectsAppService.UserListWithDepartment();

            var getProjectForViewDto = await _documentManagementsAppService.GetProjectChilds(id, 1,0);
            // var data = getProjectForViewDto.Where(c => c.Project.Type == 3 || c.ProjectFiles.Count!=0).ToList();


            return PartialView("_FileExplorer", getProjectForViewDto);
        }


        [HttpPost]
        public async Task<ActionResult> AddFile(CreateOrEditDocumentManagementDto obj, IFormCollection Form)
        {

            var Id = await _documentManagementsAppService.CreateOrEdit(obj);
            var Pid = (from pf in _projectRepository.GetAll()
                       where pf.OrganizationUnitId== obj.OrganizationUnitId
                       select pf.Id).FirstOrDefault();
            var subfolders = await _documentManagementsAppService.GetProjectChilds((int)Pid, 2,0);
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

                    var URL = await _documentManagementsAppService.UploadDocument(file ,"DocumentManagement/"+ Id);

                    Pf.FileExtension = Path.GetExtension(file.FileName);
                    Pf.FilePath = SimpleStringCipher.Instance.Encrypt(URL);;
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
            GetProjectForEditOutput getProjectForEditOutput;

            var DepartmentId = _userManager.FindByIdAsync(AbpSession.GetUserId().ToString()).Result.OrganizationUnitId;
            var Pid = await _documentManagementsAppService.GetProjectId((int)DepartmentId);
            if (Pid != 0)
            {
                getProjectForEditOutput = await _documentManagementsAppService.GetProjectForEdit(new EntityDto { Id = (int)Pid });
            }
            else
            {
                getProjectForEditOutput = new GetProjectForEditOutput
                {
                    Project = new CreateOrEditProjectDto()
                };
                getProjectForEditOutput.Project.Startdate = DateTime.Now;
                getProjectForEditOutput.Project.Enddate = DateTime.Now;
            }


            var viewModel = new CreateOrEditProjectModalViewModel()
            {
                Project = getProjectForEditOutput.Project,
                WorkingDays = getProjectForEditOutput.WorkingDays,
                ProjectUserList = await _documentManagementsAppService.UserListWithDepartment(Pid, getProjectForEditOutput.Project.Type),
                Assignees = await _documentManagementsAppService.GetProjectUsers((int)DepartmentId.Value)

            };

            return PartialView("_WorkManagement", viewModel);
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
        public async Task GetSuggestions(int id, string Activityname)
        {
            //Declare two lists to store the API result and the data
            List<string> apiresult = new List<string>();
            List<string> data = new List<string>();
            string testresult = string.Empty;
            var response = Response;
            response.Headers.Add("Content-Type", "text/event-stream");

            ////Create an instance of the OpenAIClient
            //var api = new OpenAIClient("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", null);
            //OpenAIAPI apiai = new OpenAIAPI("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"); // shorthand
            string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
            string key = _appConfiguration["AzureOpenAI:Key"];
            OpenAIClient client = null;

            try
            {
                client = new OpenAIClient(new Uri(endpoint), new AzureKeyCredential(key));
            }
            catch (Exception ex)
            {

            }
            //Check the value of the id parameter
            if (id == 1)
            {



                //        var result = await apiai.Chat.CreateChatCompletionAsync(new ChatRequest()
                //        {
                //            Model = Model.ChatGPTTurbo,
                //            Temperature = 0.7,
                //            MaxTokens = 1875,
                //            Messages = new ChatMessage[] {
                //    new ChatMessage(ChatMessageRole.User, "You are a Process Safety Specialist knowing everything about safety in every industry. You have been tasked to write Safety instructions for '" + Activityname + "'. Provide your answer in a HTML list format. Do not add any additional comments or notes at the end of the answer. Start your answer with a related title in Bold.")
                //}
                //        });

                var chatCompletionsOptions = new ChatCompletionsOptions()
                {
                    DeploymentName = "MyNextLevelAIDeployment", //This must match the custom deployment name you chose for your model
                    Messages =
                {
                   new ChatMessage(ChatRole.System, "You are a Process Safety Specialist knowing everything about safety in every industry."),
                    new ChatMessage(ChatRole.User, "You have been tasked to write Safety instructions for '" + Activityname + "'. Provide your answer in a HTML list format. Do not add any additional comments or notes at the end of the answer. Start your answer with a related title in Bold."),
                },
                    MaxTokens = 600,
                    Temperature = (float)0.7,

                    NucleusSamplingFactor = (float)0.95,
                    FrequencyPenalty = 0,
                    PresencePenalty = 0,
                };

                await foreach (StreamingChatCompletionsUpdate chatUpdate in client.GetChatCompletionsStreaming(chatCompletionsOptions))
                {
                    if (chatUpdate.Role.HasValue)
                    {
                        //   await Response.WriteAsync($"data: {chatUpdate.Role.Value.ToString().ToUpperInvariant()}: \n\n");
                    }
                    if (!string.IsNullOrEmpty(chatUpdate.ContentUpdate))
                    {
                        await response.WriteAsync($"data: {chatUpdate.ContentUpdate}\n\n");
                        await response.Body.FlushAsync();


                    }
                    else if (chatUpdate.FinishReason != null && chatUpdate.FinishReason.Value == "stop")
                    {
                        await response.WriteAsync($"data: {chatUpdate.ContentUpdate}\n\n");

                        await response.Body.FlushAsync();
                        await response.CompleteAsync();
                    }
                    //  await response.CompleteAsync();

                    //else if (chatUpdate.Role == null && chatUpdate.Id != "" && chatUpdate.ContentUpdate == null)
                    //{
                    //    await response.WriteAsync($"data: finished");
                    //    Console.Write("finished");
                    //    await response.Body.FlushAsync();

                    //    //  await response.CompleteAsync();
                    //}


                }

            }
            //Check if the id parameter is equal to 5
            else if (id == 5)
            {

                //        var result = await apiai.Chat.CreateChatCompletionAsync(new ChatRequest()
                //        {
                //            Model = Model.ChatGPTTurbo,
                //            Temperature = 0.7,
                //            MaxTokens = 1875,
                //            Messages = new ChatMessage[] {
                //    new ChatMessage(ChatMessageRole.User, "You are a documentation specialist who specializes in writing concise and comprehensive Standard Operating Procedures (SOP's). You have been tasked to write a standard operating procedure for '" + Activityname + "'. Provide your answer in a HTML with the SOP title and following sections (1) Purpose and Scope (2) responsibility (3) Procedure (4) Related Records. Do not add any additional comments or notes at the end of the answer. Start your answer with a related title in Bold.")
                //}
                //        });
                var chatCompletionsOptions = new ChatCompletionsOptions()
                {
                    DeploymentName = "MyNextLevelAIDeployment", //This must match the custom deployment name you chose for your model
                    Messages =
                {
                    new ChatMessage(ChatRole.System, "You are the worlds' best risk consultant who is familiar with all risk assessment models and methodologies.You are a documentation specialist who specializes in writing concise and comprehensive Standard Operating Procedures (SOP's)."),
                    new ChatMessage(ChatRole.User, "You have been tasked to write a standard operating procedure for '" + Activityname + "'. Provide your answer in a HTML with the SOP title and following sections (1) Purpose and Scope (2) responsibility (3) Procedure (4) Related Records. Do not add any additional comments or notes at the end of the answer. Start your answer with a related title in Bold."),
                },
                    MaxTokens = 600,
                    Temperature = (float)0.7,

                    NucleusSamplingFactor = (float)0.95,
                    FrequencyPenalty = 0,
                    PresencePenalty = 0,
                };

                await foreach (StreamingChatCompletionsUpdate chatUpdate in client.GetChatCompletionsStreaming(chatCompletionsOptions))
                {
                    if (chatUpdate.Role.HasValue)
                    {
                        //   await Response.WriteAsync($"data: {chatUpdate.Role.Value.ToString().ToUpperInvariant()}: \n\n");
                    }
                    if (!string.IsNullOrEmpty(chatUpdate.ContentUpdate))
                    {
                        await response.WriteAsync($"data: {chatUpdate.ContentUpdate}\n\n");
                        await response.Body.FlushAsync();


                    }
                    else if (chatUpdate.FinishReason != null && chatUpdate.FinishReason.Value == "stop")
                    {
                        await response.WriteAsync($"data: {chatUpdate.ContentUpdate}\n\n");

                        await response.Body.FlushAsync();
                        await response.CompleteAsync();
                    }
                    //  await response.CompleteAsync();

                    //else if (chatUpdate.Role == null && chatUpdate.Id != "" && chatUpdate.ContentUpdate == null)
                    //{
                    //    await response.WriteAsync($"data: finished");
                    //    Console.Write("finished");
                    //    await response.Body.FlushAsync();

                    //    //  await response.CompleteAsync();
                    //}


                }


            }
            //If the id parameter is not equal to 1 or 5
            else
            {
                //        var result = await apiai.Chat.CreateChatCompletionAsync(new ChatRequest()
                //        {
                //            Model = Model.ChatGPTTurbo,
                //            Temperature = 0.7,
                //            MaxTokens = 1875,
                //            Messages = new ChatMessage[] {
                //    new ChatMessage(ChatMessageRole.User, "You are an operations consultant who knows everything about every industry in the world. You have been tasked to write Operational instructions for '" + Activityname + "'. Provide your answer in a HTML list format. Do not add any additional comments or notes at the end of the answer. Start your answer with a related title in Bold.")
                //}
                //        });
                var chatCompletionsOptions = new ChatCompletionsOptions()
                {
                    DeploymentName = "MyNextLevelAIDeployment", //This must match the custom deployment name you chose for your model
                    Messages =
                {
                   new ChatMessage(ChatRole.System, "You are an operations consultant who knows everything about every industry in the world."),
                    new ChatMessage(ChatRole.User, "You have been tasked to write Operational instructions for '" + Activityname + "'. Provide your answer in a HTML list format. Do not add any additional comments or notes at the end of the answer. Start your answer with a related title in Bold."),
                },
                    MaxTokens = 600,
                    Temperature = (float)0.7,

                    NucleusSamplingFactor = (float)0.95,
                    FrequencyPenalty = 0,
                    PresencePenalty = 0,
                };

                await foreach (StreamingChatCompletionsUpdate chatUpdate in client.GetChatCompletionsStreaming(chatCompletionsOptions))
                {
                    if (chatUpdate.Role.HasValue)
                    {
                        //   await Response.WriteAsync($"data: {chatUpdate.Role.Value.ToString().ToUpperInvariant()}: \n\n");
                    }
                    if (!string.IsNullOrEmpty(chatUpdate.ContentUpdate))
                    {
                        await response.WriteAsync($"data: {chatUpdate.ContentUpdate}\n\n");
                        await response.Body.FlushAsync();


                    }
                    else if (chatUpdate.FinishReason != null && chatUpdate.FinishReason.Value == "stop")
                    {
                        await response.WriteAsync($"data: {chatUpdate.ContentUpdate}\n\n");

                        await response.Body.FlushAsync();
                        await response.CompleteAsync();
                    }
                    //  await response.CompleteAsync();

                    //else if (chatUpdate.Role == null && chatUpdate.Id != "" && chatUpdate.ContentUpdate == null)
                    //{
                    //    await response.WriteAsync($"data: finished");
                    //    Console.Write("finished");
                    //    await response.Body.FlushAsync();

                    //    //  await response.CompleteAsync();
                    //}


                }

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
                            serie.Data = ApexDataYTD(CategoryData, ser.Key);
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
                            serie.Data = ApexDataYTD(TypeData, ser.Key);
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

        public static object[] ApexDataYTD(dynamic chartdata, string Key)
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
        //    var getDocumentManagementForEditOutput = await _documentManagementsAppService.GetDocumentManagementForEdit(new EntityDto { Id = Convert.ToInt32(data[1]) });

        //    //// Add your code to get files from database
        //    var dir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant, "DocumentManagement", getDocumentManagementForEditOutput.OrganizationUnitDisplayName, getDocumentManagementForEditOutput.DocumentCategoryDocumentCategoryName, saveSettings.FileName);
        //    FileStream outputStream = new FileStream(dir, FileMode.Create);
        //    Syncfusion.DocIO.DLS.WordDocument document = new Syncfusion.DocIO.DLS.WordDocument(outputStream, Syncfusion.DocIO.FormatType.Docx);
        //    //Iterates into all the revisions in Word document
        //    //for (int i = document.Revisions.Count - 1; i >= 0; i--)
        //    //{
        //    //    //Checks the author of current revision and accepts it.
        //    //    if (document.Revisions[i].Author == getDocumentManagementForEditOutput.UserName)
        //    //        document.Revisions[i].Accept();
        //    //    //Resets to last item when accept the moving related revisions.
        //    //    if (i > document.Revisions.Count - 1)
        //    //        i = document.Revisions.Count;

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
