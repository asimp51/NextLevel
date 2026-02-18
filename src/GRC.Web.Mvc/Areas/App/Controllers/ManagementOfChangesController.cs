using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ManagementOfChanges;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MOC;
using GRC.MOC.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using GRC.Web.Areas.App.Models.DocumentManagements;
using System.Collections.Generic;
using GRC.OrganizationContext;
using Abp.IO.Extensions;
using Abp.UI;
using DinkToPdf;
using GRC.DocumentControl.Dtos;
using GRC.WorkManagement;
using Microsoft.AspNetCore.Http;
using GRC.WorkManagement.Dtos;
using Abp.Domain.Repositories;
using System.Linq;
using System.Linq.Dynamic.Core;
using GRC.DocumentControl;
using Abp.Organizations;
using System.IO;
using Newtonsoft.Json;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ManagementOfChanges)]
    public class ManagementOfChangesController : GRCControllerBase
    {
        private readonly IManagementOfChangesAppService _managementOfChangesAppService;
        private readonly IRiskIdentificationsAppService _riskIdentificationsAppService;
        private readonly IProjectFilesAppService _projectFilesAppService;
        private readonly IRepository<ProjectFile> _projectFileRepository;
        private readonly IRepository<DocumentManagement> _documentManagementRepository;
        private readonly IRepository<GRC.Authorization.Users.User, long> _userRepository;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;


        public ManagementOfChangesController(IRepository<DocumentManagement> documentManagementRepository,IRepository<ProjectFile> projectFileRepository,IProjectsAppService projectsAppService,IRepository<Project> projectRepository,IProjectFilesAppService projectFilesAppService,IRiskIdentificationsAppService riskIdentificationsAppService,IManagementOfChangesAppService managementOfChangesAppService, IRepository<GRC.Authorization.Users.User, long> userRepository, IRepository<OrganizationUnit, long> organizationUnitRepository)
        {
            _managementOfChangesAppService = managementOfChangesAppService;
            _riskIdentificationsAppService = riskIdentificationsAppService;
            _projectFilesAppService = projectFilesAppService;
            _projectFileRepository = projectFileRepository;
            _documentManagementRepository = documentManagementRepository;
            _userRepository = userRepository;
            _organizationUnitRepository = organizationUnitRepository;


        }

        public ActionResult Index()
        {
            var model = new ManagementOfChangesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        public ActionResult Setup()
        {

            var model = new ManagementOfChangesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }


        [AbpMvcAuthorize(AppPermissions.Pages_ManagementOfChanges_Create, AppPermissions.Pages_ManagementOfChanges_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id, int? RecordId, int? OuId)
        {
            GetManagementOfChangeForEditOutput getManagementOfChangeForEditOutput;

            // If opening from DMS (RecordId provided, no id), check if MOC already exists for this document
            if (!id.HasValue && RecordId.HasValue)
            {
                var existingMocId = await _managementOfChangesAppService.GetMOCIdByDocumentRecordId(RecordId.Value);
                if (existingMocId.HasValue)
                {
                    id = existingMocId.Value;
                }
            }

            if (id.HasValue)
            {
                getManagementOfChangeForEditOutput = await _managementOfChangesAppService.GetManagementOfChangeForEdit(new EntityDto { Id = (int)id });
                if(getManagementOfChangeForEditOutput.ManagementOfChange.CommunicatedTo!=null)
                {
                    getManagementOfChangeForEditOutput.ManagementOfChange.Communicated= getManagementOfChangeForEditOutput.ManagementOfChange.CommunicatedTo.Split(',').Select(long.Parse).ToArray();
                }

                // Deserialize JSON fields to collections
                try
                {
                    if (!string.IsNullOrEmpty(getManagementOfChangeForEditOutput.ManagementOfChange.ImpactItemsJson))
                    {
                        getManagementOfChangeForEditOutput.ManagementOfChange.ImpactItems = 
                            JsonConvert.DeserializeObject<List<ImpactItemDto>>(getManagementOfChangeForEditOutput.ManagementOfChange.ImpactItemsJson) 
                            ?? new List<ImpactItemDto>();
                    }
                    else
                    {
                        getManagementOfChangeForEditOutput.ManagementOfChange.ImpactItems = new List<ImpactItemDto>();
                    }

                    if (!string.IsNullOrEmpty(getManagementOfChangeForEditOutput.ManagementOfChange.CostItemsJson))
                    {
                        getManagementOfChangeForEditOutput.ManagementOfChange.CostItems = 
                            JsonConvert.DeserializeObject<List<CostItemDto>>(getManagementOfChangeForEditOutput.ManagementOfChange.CostItemsJson) 
                            ?? new List<CostItemDto>();
                    }
                    else
                    {
                        getManagementOfChangeForEditOutput.ManagementOfChange.CostItems = new List<CostItemDto>();
                    }

                    if (!string.IsNullOrEmpty(getManagementOfChangeForEditOutput.ManagementOfChange.TrainingItemsJson))
                    {
                        getManagementOfChangeForEditOutput.ManagementOfChange.TrainingItems = 
                            JsonConvert.DeserializeObject<List<TrainingItemDto>>(getManagementOfChangeForEditOutput.ManagementOfChange.TrainingItemsJson) 
                            ?? new List<TrainingItemDto>();
                    }
                    else
                    {
                        getManagementOfChangeForEditOutput.ManagementOfChange.TrainingItems = new List<TrainingItemDto>();
                    }
                }
                catch (JsonException ex)
                {
                    // Log the error and initialize empty collections
                    Logger.Error("Error deserializing MOC JSON fields", ex);
                    getManagementOfChangeForEditOutput.ManagementOfChange.ImpactItems = new List<ImpactItemDto>();
                    getManagementOfChangeForEditOutput.ManagementOfChange.CostItems = new List<CostItemDto>();
                    getManagementOfChangeForEditOutput.ManagementOfChange.TrainingItems = new List<TrainingItemDto>();
                }
            }
            else
            {
                getManagementOfChangeForEditOutput = new GetManagementOfChangeForEditOutput
                {
                    ManagementOfChange = new CreateOrEditManagementOfChangeDto()
                };
                getManagementOfChangeForEditOutput.ManagementOfChange.ImplementationDate = DateTime.UtcNow;
                getManagementOfChangeForEditOutput.ManagementOfChange.RecordId = RecordId;
                getManagementOfChangeForEditOutput.ManagementOfChange.DocumentManagementId = RecordId;
                getManagementOfChangeForEditOutput.ManagementOfChange.OrganizationUnitId = OuId;

                getManagementOfChangeForEditOutput.ManagementOfChange.ModuleId = (RecordId==null ? null :(int?)GRC.Status.ModuleStatusNames.ChatModuleName.Document);

                // Set Initiator Information from current user
                if (AbpSession.UserId.HasValue)
                {
                    var currentUser = await _userRepository.FirstOrDefaultAsync(AbpSession.UserId.Value);
                    if (currentUser != null)
                    {
                        getManagementOfChangeForEditOutput.ManagementOfChange.InitiatorName = currentUser.FullName;
                        getManagementOfChangeForEditOutput.ManagementOfChange.InitiationDate = DateTime.Now;

                        // Get user's department
                        if (currentUser.OrganizationUnitId.HasValue)
                        {
                            var department = await _organizationUnitRepository.FirstOrDefaultAsync(currentUser.OrganizationUnitId.Value);
                            if (department != null)
                            {
                                getManagementOfChangeForEditOutput.ManagementOfChange.InitiatorDepartment = department.DisplayName;
                            }
                        }
                    }
                }

                // Initialize empty collections for create mode
                getManagementOfChangeForEditOutput.ManagementOfChange.ImpactItems = new List<ImpactItemDto>();
                getManagementOfChangeForEditOutput.ManagementOfChange.CostItems = new List<CostItemDto>();
                getManagementOfChangeForEditOutput.ManagementOfChange.TrainingItems = new List<TrainingItemDto>();
            }

            var viewModel = new CreateOrEditManagementOfChangeModalViewModel()
            {
                ManagementOfChange = getManagementOfChangeForEditOutput.ManagementOfChange,
                UserName = getManagementOfChangeForEditOutput.UserName,
                UserName2 = getManagementOfChangeForEditOutput.UserName2,
                TypeOfChangeTitle = getManagementOfChangeForEditOutput.TypeOfChangeTitle,
                OrganizationUnitDisplayName = getManagementOfChangeForEditOutput.OrganizationUnitDisplayName,
                ManagementOfChangeUserList = await _managementOfChangesAppService.GetAllUserForTableDropdown(),
                ManagementOfChangeDocumentManagementList = await _managementOfChangesAppService.GetAllDocumentManagementForTableDropdown(),

                ManagementOfChangeTypeOfChangeList = await _managementOfChangesAppService.GetAllTypeOfChangeForTableDropdown(),
                ManagementOfChangeRiskCategoryList = await _managementOfChangesAppService.GetAllRiskCategoryForTableDropdown(),
                ManagementOfChangeMOCCategoryList = await _managementOfChangesAppService.GetAllMOCCategoryForTableDropdown(),
                ManagementOfChangeMOCSubCategoryList = await _managementOfChangesAppService.GetAllMOCSubCategoryForTableDropdown(),
                ManagementOfChangeBIProcessList = await _managementOfChangesAppService.GetAllBIProcessForTableDropdown(),
                ManagementOfChangeVendorList = await _managementOfChangesAppService.GetAllVendorForTableDropdown(),
                ManagementOfChangeSoftwareList = await _managementOfChangesAppService.GetAllSoftwareForTableDropdown(),
                ManagementOfChangeOrganizationUnitList = await _managementOfChangesAppService.GetAllOrganizationUnitForTableDropdown(),
                RiskIdentification= id.HasValue ? await _managementOfChangesAppService.GetAllRiskIdentification((int)id) : new List<RiskIdentificationDto>() ,
                ProjectFileUserList = await _managementOfChangesAppService.UserListWithDepartment(),
                SelectedApproversId = await _managementOfChangesAppService.GetSelectedUser(id),
            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        [HttpPost]
        public async Task<ActionResult> AddFile(CreateOrEditManagementOfChangeDto obj, IFormCollection Form)
        {
            int Id = 0;
            obj.IsApproved = 1;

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

                byte[] fileBytes;
                using (var stream = file.OpenReadStream())
                {
                    fileBytes = stream.GetAllBytes();
                    //long fileSizeibKbs = fileSizeibBytes / 1024;
                    //long fileSizeibMbs = fileSizeibBytes / (1024 * 1024);
                }
                obj.FileExtension = Path.GetExtension(file.FileName);
                obj.Bytes = fileBytes;
                obj.ContentType = file.ContentType;
                obj.FileName = file.FileName;
                obj.FileSize = file.Length;

                Id = await _managementOfChangesAppService.CreateOrEdit(obj);

            }
            else
            {
                Id = await _managementOfChangesAppService.CreateOrEdit(obj);

            }
            foreach (var itm in obj.RiskIdentification)
            {
                CreateOrEditRiskIdentificationDto Ri = new CreateOrEditRiskIdentificationDto();
                Ri.Id = itm.Id;
                Ri.ManagementOfChangeId = Id;
                Ri.RiskCategoryId = itm.RiskCategoryId;
                Ri.Remarks=itm.Remarks;
                Ri.ControlLimit=itm.ControlLimit;

               await _riskIdentificationsAppService.CreateOrEdit(Ri);
            }

            if (obj.RecordId == null)
            {
                CreateProjectFileDto Pf = new CreateProjectFileDto();
                Pf.RecordId = (int?)Id;
                Pf.FlowType = obj.FlowType;
                Pf.Resolution = obj.Description;
                Pf.ModuleId = (int?)GRC.Status.ModuleStatusNames.ChatModuleName.MOC;
                Pf.IsApproval = true;
                Pf.ResolutionStatus = 1;
                Pf.Approvers = obj.Approvers;
                await _projectFilesAppService.Create(Pf);

            }
            else
            {
                var docInfo = _projectFileRepository.FirstOrDefault(p => p.Id == obj.RecordId && p.ModuleId == (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Document);
              //  var oldPf = _projectFileRepository.FirstOrDefault(p => p.RecordId == obj.RecordId && p.ModuleId== (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Document);
                CreateProjectFileDto Pf = new CreateProjectFileDto();
                Pf.Resolution = obj.Description;
                Pf.FlowType = obj.FlowType;
                Pf.Resolution = obj.Description;
                Pf.ModuleId = (int?)GRC.Status.ModuleStatusNames.ChatModuleName.MOC;
                Pf.IsApproval = true;
                Pf.Approvers = obj.Approvers;
                Pf.FileExtension = docInfo.FileExtension;
                Pf.Bytes = docInfo.Bytes;
                Pf.ContentType = docInfo.ContentType;
                Pf.FileName = docInfo.FileName;
                Pf.DocumentName = docInfo.DocumentName;
                Pf.DocumentNo = docInfo.DocumentNo;
                Pf.FileSize = docInfo.FileSize;
                Pf.RecordId = Id;
                Pf.ResolutionStatus = 1;
                Pf.DocumentTemplateType = docInfo.DocumentTemplateType;
                Pf.OrganizationUnitId = docInfo.OrganizationUnitId;
                Pf.DocumentCategoryId = docInfo.DocumentCategoryId;
                Pf.DocumentTypeId = docInfo.DocumentTypeId;
                Pf.ProjectId = docInfo.OldProjectId;
                Pf.OldProjectId = docInfo.OldProjectId;
                Pf.RetentionType = 1;
                Pf.DocumentCode = docInfo.DocumentCode;
                await _projectFilesAppService.Create(Pf);

            }


            return Json(new { success = true, result = new { id = Id } });
        }

        public async Task<PartialViewResult> ViewManagementOfChangeModal(int? id)
        {

            var getManagementOfChangeForEditOutput = await _managementOfChangesAppService.GetManagementOfChangeForEdit(new EntityDto { Id = (int)id });
            if (getManagementOfChangeForEditOutput.ManagementOfChange.CommunicatedTo != null)
            {
                getManagementOfChangeForEditOutput.ManagementOfChange.Communicated = getManagementOfChangeForEditOutput.ManagementOfChange.CommunicatedTo.Split(',').Select(long.Parse).ToArray();
            }
            var viewModel = new CreateOrEditManagementOfChangeModalViewModel()
            {
                ManagementOfChange = getManagementOfChangeForEditOutput.ManagementOfChange,
                UserName = getManagementOfChangeForEditOutput.UserName,
                UserName2 = getManagementOfChangeForEditOutput.UserName2,
                TypeOfChangeTitle = getManagementOfChangeForEditOutput.TypeOfChangeTitle,
                OrganizationUnitDisplayName = getManagementOfChangeForEditOutput.OrganizationUnitDisplayName,
                ManagementOfChangeUserList = await _managementOfChangesAppService.GetAllUserForTableDropdown(),
                ManagementOfChangeDocumentManagementList = await _managementOfChangesAppService.GetAllDocumentManagementForTableDropdown(),

                ManagementOfChangeTypeOfChangeList = await _managementOfChangesAppService.GetAllTypeOfChangeForTableDropdown(),
                ManagementOfChangeRiskCategoryList = await _managementOfChangesAppService.GetAllRiskCategoryForTableDropdown(),
                ManagementOfChangeMOCCategoryList = await _managementOfChangesAppService.GetAllMOCCategoryForTableDropdown(),
                ManagementOfChangeMOCSubCategoryList = await _managementOfChangesAppService.GetAllMOCSubCategoryForTableDropdown(),
                ManagementOfChangeBIProcessList = await _managementOfChangesAppService.GetAllBIProcessForTableDropdown(),
                ManagementOfChangeVendorList = await _managementOfChangesAppService.GetAllVendorForTableDropdown(),
                ManagementOfChangeSoftwareList = await _managementOfChangesAppService.GetAllSoftwareForTableDropdown(),
                ManagementOfChangeOrganizationUnitList = await _managementOfChangesAppService.GetAllOrganizationUnitForTableDropdown(),
                RiskIdentification = id.HasValue ? await _managementOfChangesAppService.GetAllRiskIdentification((int)id) : new List<RiskIdentificationDto>(),
                ProjectFileUserList = await _managementOfChangesAppService.UserListWithDepartment(),
                SelectedApproversId = await _managementOfChangesAppService.GetSelectedUser(id),
            };

            return PartialView("_ViewManagementOfChangeModal", viewModel);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_ManagementOfChanges)]
        public async Task<PartialViewResult> MOCApprovalReportModal(int mocId, int projectFileId)
        {
            var getManagementOfChangeForEditOutput = await _managementOfChangesAppService.GetManagementOfChangeForEdit(new EntityDto { Id = mocId });
            var moc = getManagementOfChangeForEditOutput.ManagementOfChange;

            // Deserialize JSON fields
            var impactItems = new List<ImpactItemDto>();
            var costItems = new List<CostItemDto>();
            var trainingItems = new List<TrainingItemDto>();

            try
            {
                if (!string.IsNullOrEmpty(moc.ImpactItemsJson))
                    impactItems = JsonConvert.DeserializeObject<List<ImpactItemDto>>(moc.ImpactItemsJson) ?? new List<ImpactItemDto>();

                if (!string.IsNullOrEmpty(moc.CostItemsJson))
                    costItems = JsonConvert.DeserializeObject<List<CostItemDto>>(moc.CostItemsJson) ?? new List<CostItemDto>();

                if (!string.IsNullOrEmpty(moc.TrainingItemsJson))
                    trainingItems = JsonConvert.DeserializeObject<List<TrainingItemDto>>(moc.TrainingItemsJson) ?? new List<TrainingItemDto>();
            }
            catch (JsonException ex)
            {
                Logger.Error("Error deserializing MOC JSON fields for report", ex);
            }

            // Resolve impact item names from IDs (fallback for older records without names)
            if (impactItems.Any(i => string.IsNullOrEmpty(i.CategoryName) || string.IsNullOrEmpty(i.SubCategoryName)))
            {
                var allCategories = await _managementOfChangesAppService.GetAllMOCCategoryForTableDropdown();
                var allSubCategories = await _managementOfChangesAppService.GetAllMOCSubCategoryForTableDropdown();
                var catLookup = allCategories.ToDictionary(c => c.Id.ToString(), c => c.DisplayName);
                var subCatLookup = allSubCategories.ToDictionary(c => c.Id.ToString(), c => c.DisplayName);

                foreach (var item in impactItems)
                {
                    if (string.IsNullOrEmpty(item.CategoryName) && !string.IsNullOrEmpty(item.CategoryId) && catLookup.ContainsKey(item.CategoryId))
                        item.CategoryName = catLookup[item.CategoryId];
                    if (string.IsNullOrEmpty(item.SubCategoryName) && !string.IsNullOrEmpty(item.SubCategoryId) && subCatLookup.ContainsKey(item.SubCategoryId))
                        item.SubCategoryName = subCatLookup[item.SubCategoryId];
                }
            }

            var mocFiles = await _managementOfChangesAppService.GetMOCFiles(mocId);

            // Resolve process names from comma-separated IDs
            string processNames = null;
            if (!string.IsNullOrEmpty(moc.ProcessIds))
            {
                var allProcesses = await _managementOfChangesAppService.GetAllBIProcessForTableDropdown();
                var processIdList = moc.ProcessIds.Split(',').Select(p => p.Trim()).ToList();
                var names = allProcesses.Where(p => processIdList.Contains(p.Id.ToString())).Select(p => p.DisplayName);
                processNames = string.Join(", ", names);
            }

            // Resolve document name (DocumentManagementId stores a ProjectFile.Id)
            string documentName = null;
            int? documentFileId = null;
            if (moc.DocumentManagementId.HasValue)
            {
                var doc = _projectFileRepository.FirstOrDefault(moc.DocumentManagementId.Value);
                if (doc != null)
                {
                    documentName = !string.IsNullOrEmpty(doc.DocumentName) ? doc.DocumentName : doc.FileName;
                    documentFileId = doc.Id;
                }
            }

            // Resolve vendor name
            string vendorName = null;
            if (moc.VendorId.HasValue)
            {
                var allVendors = await _managementOfChangesAppService.GetAllVendorForTableDropdown();
                vendorName = allVendors.FirstOrDefault(v => v.Id == moc.VendorId.Value)?.DisplayName;
            }

            // Resolve software name
            string softwareName = null;
            if (moc.SoftwareId.HasValue)
            {
                var allSoftware = await _managementOfChangesAppService.GetAllSoftwareForTableDropdown();
                softwareName = allSoftware.FirstOrDefault(s => s.Id == moc.SoftwareId.Value)?.DisplayName;
            }

            // Resolve personnel user name
            string personnelUserName = null;
            if (moc.PersonnelUserId.HasValue)
            {
                var user = await _userRepository.FirstOrDefaultAsync(moc.PersonnelUserId.Value);
                personnelUserName = user?.FullName;
            }

            // Resolve verified by name
            string verifiedByName = null;
            if (moc.VerifiedById.HasValue)
            {
                var user = await _userRepository.FirstOrDefaultAsync(moc.VerifiedById.Value);
                verifiedByName = user?.FullName;
            }

            // Determine current user's workflow status
            bool isCurrentUserActiveApprover = false;
            bool hasCurrentUserAlreadyActed = false;
            bool isWorkflowComplete = false;
            bool isLastApprover = false;
            string waitingForUserName = null;
            int currentUserWorkflowId = 0;

            if (projectFileId > 0)
            {
                var projectFileData = await _projectFilesAppService.GetProjectFileForView(projectFileId);
                if (projectFileData?.ProjectFile != null)
                {
                    isWorkflowComplete = projectFileData.ProjectFile.ResolutionStatus == 2 || projectFileData.ProjectFile.ResolutionStatus == 3;

                    var allWorkflows = projectFileData.ProjectFile.ProjectFileWorkflows;

                    // Find active pending step first (for users in multiple stages), then fallback
                    // Status == null or Status == 0 both mean pending
                    var currentUserWorkflow = allWorkflows?
                        .FirstOrDefault(w => w.UserId == AbpSession.UserId && (w.Status == null || w.Status == 0) && w.ActivateFlow == true)
                        ?? allWorkflows?
                        .FirstOrDefault(w => w.UserId == AbpSession.UserId && (w.Status == null || w.Status == 0))
                        ?? allWorkflows?
                        .FirstOrDefault(w => w.UserId == AbpSession.UserId);

                    if (currentUserWorkflow != null)
                    {
                        currentUserWorkflowId = currentUserWorkflow.Id;

                        if (currentUserWorkflow.Status != null && currentUserWorkflow.Status != 0)
                        {
                            // All steps for this user are acted on
                            hasCurrentUserAlreadyActed = true;
                        }
                        else if (currentUserWorkflow.ActivateFlow == true)
                        {
                            isCurrentUserActiveApprover = true;

                            // Check if this is the last approver (no other pending steps remain besides current user)
                            var remainingPendingSteps = allWorkflows?
                                .Where(w => (w.Status == null || w.Status == 0) && w.UserId != AbpSession.UserId)
                                .ToList();
                            isLastApprover = remainingPendingSteps == null || !remainingPendingSteps.Any();
                        }
                        else
                        {
                            // Find who the user is waiting for (active user(s) with pending status)
                            var activeApprovers = allWorkflows?
                                .Where(w => w.ActivateFlow == true && (w.Status == null || w.Status == 0))
                                .Select(w => w.UserFk != null ? $"{w.UserFk.Name} {w.UserFk.Surname}".Trim() : "")
                                .Where(n => !string.IsNullOrEmpty(n))
                                .ToList();

                            if (activeApprovers != null && activeApprovers.Any())
                            {
                                waitingForUserName = string.Join(", ", activeApprovers);
                            }
                        }
                    }
                }
            }

            // Load user list for Implementation Responsibility dropdown
            var projectFileUserList = await _managementOfChangesAppService.UserListWithDepartment();

            var viewModel = new MOCApprovalReportViewModel
            {
                ManagementOfChange = moc,
                TypeOfChangeTitle = getManagementOfChangeForEditOutput.TypeOfChangeTitle,
                OrganizationUnitDisplayName = getManagementOfChangeForEditOutput.OrganizationUnitDisplayName,
                UserName = getManagementOfChangeForEditOutput.UserName,
                MOCCategoryTitle = getManagementOfChangeForEditOutput.MOCCategoryTitle,
                MOCSubCategoryTitle = getManagementOfChangeForEditOutput.MOCSubCategoryTitle,
                ProjectFileId = projectFileId,
                MOCFiles = mocFiles,
                ImpactItems = impactItems,
                CostItems = costItems,
                TrainingItems = trainingItems,
                ProcessNames = processNames,
                DocumentName = documentName,
                DocumentFileId = documentFileId,
                VendorName = vendorName,
                SoftwareName = softwareName,
                PersonnelUserName = personnelUserName,
                VerifiedByName = verifiedByName,
                IsCurrentUserActiveApprover = isCurrentUserActiveApprover,
                HasCurrentUserAlreadyActed = hasCurrentUserAlreadyActed,
                IsWorkflowComplete = isWorkflowComplete,
                WaitingForUserName = waitingForUserName,
                CurrentUserWorkflowId = currentUserWorkflowId,
                IsLastApprover = isLastApprover,
                ProjectFileUserList = projectFileUserList
            };

            return PartialView("_MOCApprovalReportModal", viewModel);
        }

        [HttpGet]
        public async Task<JsonResult> GetMOCSubCategoriesByMOCCategory(int mocCategoryId)
        {
            var mocSubCategories = await _managementOfChangesAppService.GetMOCSubCategoryByMOCCategoryId(mocCategoryId);
            return Json(mocSubCategories);
        }

        [HttpGet]
        public async Task<JsonResult> GetApprovedAndCurrentDocuments()
        {
            var documents = await _managementOfChangesAppService.GetApprovedAndCurrentDocuments();
            return Json(new { result = documents });
        }

        [HttpGet]
        public async Task<JsonResult> GetBIProcessesByOrganizationUnit(long organizationUnitId)
        {
            var biProcesses = await _managementOfChangesAppService.GetBIProcessByOrganizationUnitId(organizationUnitId);
            return Json(biProcesses);
        }

        [HttpPost]
        public async Task<JsonResult> GetBIProcessesByOrganizationUnits([FromBody] GetProcessesByDepartmentsRequest request)
        {
            try
            {
                var departmentIds = request?.DepartmentIds ?? new long[0];
                var processes = await _managementOfChangesAppService.GetProcessesByDepartments(departmentIds);
                return Json(new { success = true, result = processes });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public class GetProcessesByDepartmentsRequest
        {
            public long[] DepartmentIds { get; set; }
        }

        [AbpMvcAuthorize(AppPermissions.Pages_ManagementOfChanges)]
        public async Task<ViewComponentResult> GetWorkflowPartial(int projectFileId)
        {
            return ViewComponent("Workflow", new { id = projectFileId });
        }

        [AbpMvcAuthorize(AppPermissions.Pages_ManagementOfChanges)]
        public async Task<PartialViewResult> SendForApprovalModal(int id)
        {
            var moc = await _managementOfChangesAppService.GetManagementOfChangeForView(id);
            var userList = await _managementOfChangesAppService.UserListWithDepartment();

            var viewModel = new SendMOCForApprovalViewModel
            {
                ManagementOfChangeId = id,
                MOCCode = moc.ManagementOfChange.AutoCode,
                UserList = userList
            };

            return PartialView("_SendForApprovalModal", viewModel);
        }

        [HttpPost]
        public async Task<JsonResult> SendForApproval([FromBody] SendMOCForApprovalInput input)
        {
            await _managementOfChangesAppService.SendForApproval(input);
            return Json(new { success = true });
        }

        // ============= DOCUMENTS VAULT ACTIONS =============

        public async Task<JsonResult> GetDocuments(int id)
        {
            var files = await _managementOfChangesAppService.GetMOCFiles(id);
            return Json(new { result = files });
        }

        public async Task<PartialViewResult> GetMOCDocuments(int mocId)
        {
            var files = await _managementOfChangesAppService.GetMOCFiles(mocId);
            return PartialView("_MOCFileExplorer", files);
        }

        [HttpPost]
        public async Task<JsonResult> UploadMOCDocuments(IFormCollection form)
        {
            var mocId = Convert.ToInt32(form["mocId"]);
            var moc = await _managementOfChangesAppService.GetManagementOfChangeForEdit(new EntityDto { Id = mocId });

            var files = form.Files;
            var uploadedFiles = new List<string>();

            foreach (var file in files)
            {
                if (file.Length > 0)
                {
                    var directoryName = $"MOC/{moc.ManagementOfChange.AutoCode}";
                    var fileName = file.FileName;

                    using (var stream = file.OpenReadStream())
                    {
                        var uploadedUrl = await _managementOfChangesAppService.UploadMOCDocument(mocId, stream, fileName, directoryName);
                        uploadedFiles.Add(uploadedUrl);
                    }
                }
            }

            return Json(new { success = true, files = uploadedFiles });
        }

        [HttpPost]
        public async Task<JsonResult> DeleteMOCDocument(string fileUrl)
        {
            var result = await _managementOfChangesAppService.DeleteMOCDocument(fileUrl);
            return Json(new { success = result });
        }

        [HttpPost]
        public async Task<JsonResult> UpdateImplementeeSignature(int mocId, string implementeeSignature)
        {
            await _managementOfChangesAppService.UpdateImplementeeSignature(mocId, implementeeSignature);
            return Json(new { success = true });
        }

        public async Task<IActionResult> ViewFile(string url, string ext)
        {
            if (ext == ".docx" || ext == ".xlsx" || ext == ".pptx")
            {
                return View(model: url);
            }
            else
            {
                var file = await _managementOfChangesAppService.DownloadDocument(url);
                return File(file.Item1, file.Item2);
            }
        }

    }
}