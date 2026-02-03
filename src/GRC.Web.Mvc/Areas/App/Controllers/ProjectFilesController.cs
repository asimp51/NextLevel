using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ProjectFiles;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.WorkManagement;
using GRC.WorkManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.Text;
using GRC.DocumentControl;
using Abp.Runtime.Session;
using System.IO;
using GRC.MultiTenancy;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Hosting;
using Chilkat;
using Newtonsoft.Json;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class ProjectFilesController : GRCControllerBase
    {
        private readonly IProjectFilesAppService _projectFilesAppService;
        private readonly IProjectFileWorkflowsAppService _projectFileWorkflowsAppService;
        private readonly IDocumentManagementsAppService _documentManagementsAppService;
        private readonly IHostEnvironment _env;
        private readonly TenantManager _tenantManager;
        private readonly Microsoft.Extensions.Configuration.IConfiguration _configuration;

        public ProjectFilesController(
            TenantManager tenantManager,
            IHostEnvironment env,
            IDocumentManagementsAppService documentManagementsAppService,
            IProjectFilesAppService projectFilesAppService,
            IProjectFileWorkflowsAppService projectFileWorkflowsAppService,
            Microsoft.Extensions.Configuration.IConfiguration configuration)
        {
            _projectFilesAppService = projectFilesAppService;
            _projectFileWorkflowsAppService = projectFileWorkflowsAppService;
            _documentManagementsAppService = documentManagementsAppService;
            _env = env;
            _tenantManager = tenantManager;
            _configuration = configuration;
        }

        public ActionResult Index()
        {

            var model = new ProjectFilesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			public async Task<PartialViewResult> CreateOrEditModal(int? id, bool isResubmit = false)
			{
				GetProjectFileForEditOutput getProjectFileForEditOutput;

				if (id.HasValue && isResubmit)
				{
					// Resubmit rejected document - get pre-populated data for new version
					getProjectFileForEditOutput = await _projectFilesAppService.GetRejectedDocumentForResubmit((int)id);
				}
				else if (id.HasValue)
				{
					getProjectFileForEditOutput = await _projectFilesAppService.GetProjectFileForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getProjectFileForEditOutput = new GetProjectFileForEditOutput{
						ProjectFile = new CreateProjectFileDto()
					};
				}

				var viewModel = new CreateOrEditProjectFileModalViewModel()
				{
					ProjectFile = getProjectFileForEditOutput.ProjectFile,
					ProjectName = getProjectFileForEditOutput.ProjectName,
                    ProjectFileUserList = await _projectFilesAppService.UserListWithDepartment(),
                    SelectedApproversId = isResubmit ? null : await _projectFilesAppService.GetSelectedUser(id), // Don't load old approvers for resubmit
                    DocumentTypeDocumentTypeName = getProjectFileForEditOutput.DocumentTypeDocumentTypeName,
                    DocumentCategoryDocumentCategoryName = getProjectFileForEditOutput.DocumentCategoryDocumentCategoryName,
                    OrganizationUnitDisplayName = getProjectFileForEditOutput.OrganizationUnitDisplayName,
                    DocumentManagementDocumentTypeList = await _documentManagementsAppService.GetAllDocumentTypeForTableDropdown(),
                    DocumentManagementDocumentCategoryList = await _documentManagementsAppService.GetAllDocumentCategoryForTableDropdown(),
                    DocumentManagementOrganizationUnitList = await _documentManagementsAppService.GetAllOrganizationUnitForTableDropdown(),
                    IsResubmit = isResubmit, // Flag for view to show resubmit-specific UI

                    //	ProjectFileProjectList = await _projectFilesAppService.GetAllProjectForTableDropdown((int)getProjectFileForEditOutput.ProjectFile.RecordId),
                };

				return PartialView("_CreateOrEditModal", viewModel);
			}


        public async Task<PartialViewResult> UpdateModal(int? id)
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

            return PartialView("_UpdateModal", viewModel);
        }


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

                string url = "https://mynextlevel.online/Clients/"  + $"{tenant}/{getProjectFileForEditOutput.ProjectFile.FileName + getProjectFileForEditOutput.ProjectFile.FileExtension}";
                return View(model: url);
            }
            else
            {
                return File(getProjectFileForEditOutput.ProjectFile.Bytes, getProjectFileForEditOutput.ProjectFile.ContentType);

            }
        }

        public async Task<IActionResult> DownloadFile(int id)
        {
            var getProjectFileForEditOutput = await _projectFilesAppService.GetProjectFileForEdit(new EntityDto { Id = (int)id });

            return File(getProjectFileForEditOutput.ProjectFile.Bytes, getProjectFileForEditOutput.ProjectFile.ContentType, getProjectFileForEditOutput.ProjectFile.FileName+ getProjectFileForEditOutput.ProjectFile.FileExtension);
        }

        /// <summary>
        /// Download workflow attachment file from Azure Blob Storage
        /// </summary>
        public async Task<IActionResult> DownloadWorkflowAttachment(int id)
        {
            var workflowAttachment = await _projectFileWorkflowsAppService.GetWorkflowAttachment(id);
            if (workflowAttachment == null || workflowAttachment.Bytes == null)
            {
                return NotFound();
            }
            return File(workflowAttachment.Bytes, workflowAttachment.ContentType ?? "application/octet-stream", workflowAttachment.FileName + workflowAttachment.FileExtension);
        }

        public async Task<PartialViewResult> ViewProjectFileModal(int id)
        {
          
                var getProjectFileForViewDto = await _projectFilesAppService.GetProjectFileForView(id);

                var model = new ProjectFileViewModel()
                {
                    ProjectFile = getProjectFileForViewDto.ProjectFile ,
                    MOC=getProjectFileForViewDto.MOC,
                    ProjectName = getProjectFileForViewDto.ProjectName,
                    ProjectFiles = getProjectFileForViewDto.ProjectFiles,
                    ProjectFileUserList = await _projectFilesAppService.UserListWithDepartment(),
                    SelectedApproversId = await _projectFilesAppService.GetSelectedUser(id),
                    DocumentTypeDocumentTypeName = getProjectFileForViewDto.DocumentTypeDocumentTypeName,
                    DocumentCategoryDocumentCategoryName = getProjectFileForViewDto.DocumentCategoryDocumentCategoryName,
                    OrganizationUnitDisplayName = getProjectFileForViewDto.OrganizationUnitDisplayName,
                    DocumentManagementDocumentTypeList = await _documentManagementsAppService.GetAllDocumentTypeForTableDropdown(),
                    DocumentManagementDocumentCategoryList = await _documentManagementsAppService.GetAllDocumentCategoryForTableDropdown(),
                    DocumentManagementOrganizationUnitList = await _documentManagementsAppService.GetAllOrganizationUnitForTableDropdown(),

                };

                return PartialView("_ViewProjectFileModal", model);
            
        }
        public async Task<PartialViewResult> RetentionFile(int id)
        {
           var getProjectFileForEditOutput = await _projectFilesAppService.GetProjectFileForEdit(new EntityDto { Id = (int)id });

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

            };

            return PartialView("_RetentionFile", viewModel);
        }
        public async Task<PartialViewResult> RestoreProjectFile(int id)
        {
            var getProjectFileForViewDto = await _projectFilesAppService.CurrentFile(id);
            var model = new ProjectFileViewModel()
            {
                ProjectFile = getProjectFileForViewDto.ProjectFile
                ,
                ProjectName = getProjectFileForViewDto.ProjectName,
                ProjectFiles = getProjectFileForViewDto.ProjectFiles,
                ProjectFileUserList = await _projectFilesAppService.UserListWithDepartment(),
                SelectedApproversId = await _projectFilesAppService.GetSelectedUser(id),
                DocumentTypeDocumentTypeName = getProjectFileForViewDto.DocumentTypeDocumentTypeName,
                DocumentCategoryDocumentCategoryName = getProjectFileForViewDto.DocumentCategoryDocumentCategoryName,
                OrganizationUnitDisplayName = getProjectFileForViewDto.OrganizationUnitDisplayName,
                DocumentManagementDocumentTypeList = await _documentManagementsAppService.GetAllDocumentTypeForTableDropdown(),
                DocumentManagementDocumentCategoryList = await _documentManagementsAppService.GetAllDocumentCategoryForTableDropdown(),
                DocumentManagementOrganizationUnitList = await _documentManagementsAppService.GetAllOrganizationUnitForTableDropdown(),


            };

            return PartialView("_RestoreProjectFile", model);
        }

        [HttpPost]
        public async Task<ViewComponentResult> DecisionResultVC(int id)
        {

            return ViewComponent("DecisionResult", new { id = id });
        }
        [HttpPost]
        public async Task<ViewComponentResult> ResolutionResultVC(int id)
        {

            return ViewComponent("ResolutionResult", new { id = id });
        }
        [HttpPost]
        public async Task<ViewComponentResult> WorkflowVC(int id)
        {

            return ViewComponent("Workflow", new { id = id });
        }
        public async Task<PartialViewResult> ProjectFileApprovalModal(int id)
        {
            // for the rejeted document view send the status from the frontend and use condition in Appserivces
            var getProjectFileForViewDto = await _projectFilesAppService.GetProjectFileForView(id);

            var model = new ProjectFileViewModel()
            {
                ProjectFile = getProjectFileForViewDto.ProjectFile,
                ProjectName = getProjectFileForViewDto.ProjectName,
                ProjectFileUserList = await _projectFilesAppService.UserListWithDepartment(),
                SelectedApproversId = await _projectFilesAppService.GetSelectedUser(id),
                DocumentTypeDocumentTypeName = getProjectFileForViewDto.DocumentTypeDocumentTypeName,
                DocumentCategoryDocumentCategoryName = getProjectFileForViewDto.DocumentCategoryDocumentCategoryName,
                OrganizationUnitDisplayName = getProjectFileForViewDto.OrganizationUnitDisplayName,
                DocumentManagementDocumentTypeList = await _documentManagementsAppService.GetAllDocumentTypeForTableDropdown(),
                DocumentManagementDocumentCategoryList = await _documentManagementsAppService.GetAllDocumentCategoryForTableDropdown(),
                DocumentManagementOrganizationUnitList = await _documentManagementsAppService.GetAllOrganizationUnitForTableDropdown(),
                AutoCode = getProjectFileForViewDto.AutoCode
            };

            return PartialView("_ProjectFileApprovalModal", model);
        }

        public async Task<PartialViewResult> CustomWorkflowBuilderModal()
        {
            var viewModel = new CreateOrEditProjectFileModalViewModel()
            {
                ProjectFileUserList = await _projectFilesAppService.UserListWithDepartment()
            };

            return PartialView("_CustomWorkflowBuilderModal", viewModel);
        }

        #region ONLYOFFICE Document Editor

        /// <summary>
        /// Open document in ONLYOFFICE editor
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> EditInOnlyOffice(int id)
        {
            try
            {
                var config = await _projectFilesAppService.GetOnlyOfficeEditorConfigAsync(id);

                // Build URLs
                var baseUrl = $"{Request.Scheme}://{Request.Host}";
                var documentUrl = $"{baseUrl}/wopi/download/{id}";
                var callbackUrl = $"{baseUrl}/wopi/callback/{id}";

                // Get ONLYOFFICE server URL from tenant settings or use default
                var onlyOfficeServerUrl = await GetOnlyOfficeServerUrl();

                var viewModel = OnlyOfficeEditorViewModel.FromDto(config, documentUrl, callbackUrl, onlyOfficeServerUrl);

                return View("OnlyOfficeEditor", viewModel);
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to open document {id} in ONLYOFFICE: {ex.Message}", ex);
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// Get ONLYOFFICE server URL from appsettings.json
        /// </summary>
        private Task<string> GetOnlyOfficeServerUrl()
        {
            var serverUrl = _configuration["OnlyOffice:ServerUrl"];

            // Return configured URL or default fallback (using reverse proxy path)
            if (string.IsNullOrEmpty(serverUrl))
            {
                serverUrl = $"{Request.Scheme}://{Request.Host}/onlyoffice";
            }

            return System.Threading.Tasks.Task.FromResult(serverUrl);
        }

        /// <summary>
        /// Check if ONLYOFFICE is enabled
        /// </summary>
        private bool IsOnlyOfficeEnabled()
        {
            var isEnabled = _configuration["OnlyOffice:IsEnabled"];
            return string.IsNullOrEmpty(isEnabled) || isEnabled.ToLower() == "true";
        }

        #endregion

        /// <summary>
        /// Download workflow summary PDF only
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> DownloadWorkflowSummary(int id)
        {
            var input = new GenerateWorkflowPdfInput
            {
                ProjectFileId = id,
                PdfType = 1 // Summary only
            };

            var result = await _projectFilesAppService.GenerateWorkflowSummaryPdf(input);
            return File(result.PdfBytes, result.ContentType, result.FileName);
        }

        /// <summary>
        /// Download document with workflow summary appended
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> DownloadDocumentWithSummary(int id)
        {
            var input = new GenerateWorkflowPdfInput
            {
                ProjectFileId = id,
                PdfType = 2 // Document with summary
            };

            var result = await _projectFilesAppService.GenerateWorkflowSummaryPdf(input);
            return File(result.PdfBytes, result.ContentType, result.FileName);
        }

        /// <summary>
        /// Resubmit a rejected document with a new file version
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ResubmitDocument(
            Microsoft.AspNetCore.Http.IFormFile file,
            string documentName,
            string version,
            string resolution,
            int flowType,
            int? parentId,
            int? projectId,
            int? moduleId,
            int? recordId,
            bool moveAfter,
            int? moveAfterId,
            string moveAfterName,
            [FromForm] long[] approvers,
            string workflowDefinition,
            int? workflowType)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return BadRequest(new { success = false, message = L("PleaseSelectFile") });
                }

                // Read file bytes
                byte[] fileBytes;
                using (var memoryStream = new MemoryStream())
                {
                    await file.CopyToAsync(memoryStream);
                    fileBytes = memoryStream.ToArray();
                }

                // Get file extension
                var fileExtension = Path.GetExtension(file.FileName);
                var fileName = Path.GetFileNameWithoutExtension(file.FileName);

                // Create the DTO for the new document version
                var createDto = new CreateProjectFileDto
                {
                    DocumentName = documentName,
                    FileName = fileName,
                    FileExtension = fileExtension,
                    ContentType = file.ContentType,
                    FileSize = file.Length,
                    Bytes = fileBytes,
                    Version = version ?? "1.0",
                    Resolution = resolution,
                    FlowType = flowType,
                    ParentId = parentId,
                    ProjectId = projectId,
                    ModuleId = moduleId,
                    RecordId = recordId,
                    MoveAfter = moveAfter,
                    MoveAfterId = moveAfterId,
                    MoveAfterName = moveAfterName,
                    Approvers = approvers,
                    IsApproval = true,
                    ResolutionStatus = 1, // Pending
                    ActiveFile = true,
                    CurrentFile = false,
                    IsLastest = true
                };

                // Handle custom workflow definition if FlowType = 3
                if (flowType == 3 && !string.IsNullOrEmpty(workflowDefinition))
                {
                    createDto.WorkflowDefinition = Newtonsoft.Json.JsonConvert.DeserializeObject<WorkflowDefinitionDto>(workflowDefinition);
                    createDto.WorkflowType = workflowType;
                }

                // Create the new document version
                await _projectFilesAppService.Create(createDto);

                return Json(new { success = true, message = L("DocumentResubmittedSuccessfully") });
            }
            catch (Exception ex)
            {
                Logger.Error($"Error resubmitting document: {ex.Message}", ex);
                return BadRequest(new { success = false, message = L("ErrorResubmittingDocument") });
            }
        }


    }
}