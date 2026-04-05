using System;
using System.Linq;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Inspections;
using GRC.Web.Controllers;
using System.Collections.Generic;
using GRC.Authorization;
using GRC.Inpection;
using GRC.Inpection.Dtos;
using GRC.QMS.App.InternalAudit;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.Inspections.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using GRC.Inspection.Dtos;
using GRC.Configuration;
using Microsoft.Extensions.Configuration;
using OpenAI;
using System.ClientModel;
using OpenAI.Chat;
using System.Text.Json;
using GRC.Inspections.AI.Dtos;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Inspections)]
    public class InspectionsController : GRCControllerBase
    {
        private readonly IInspectionsAppService _inspectionsAppService;
        private readonly IChecklistDetailsAppService _checklistDetailsAppService;
        private readonly IConfigurationRoot _appConfiguration;

        public InspectionsController(
            IInspectionsAppService inspectionsAppService,
            IChecklistDetailsAppService checklistDetailsAppService,
            IAppConfigurationAccessor configurationAccessor)
        {
            _inspectionsAppService = inspectionsAppService;
            _checklistDetailsAppService = checklistDetailsAppService;
            _appConfiguration = configurationAccessor.Configuration;
        }

        public ActionResult Index()
        {
            var model = new InspectionsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        public ActionResult Setup()
        {
            var model = new InspectionsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_Inspections_Create, AppPermissions.Pages_Inspections_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetInspectionForEditOutput getInspectionForEditOutput;

            if (id.HasValue)
            {
                getInspectionForEditOutput = await _inspectionsAppService.GetInspectionForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getInspectionForEditOutput = new GetInspectionForEditOutput
                {
                    Inspection = new CreateOrEditInspectionDto()
                };
                getInspectionForEditOutput.Inspection.Date = DateTime.Now;
            }

            // Get files only in edit mode
            var inspectionFiles = new List<Inpection.Dtos.InspectionFileDto>();
            if (id.HasValue)
            {
                inspectionFiles = await _inspectionsAppService.GetInspectionFiles(id.Value);
            }

            var viewModel = new CreateOrEditInspectionModalViewModel()
            {
                Inspection = getInspectionForEditOutput.Inspection,
                OrganizationUnitDisplayName = getInspectionForEditOutput.OrganizationUnitDisplayName,
                InspectionTypeTitle = getInspectionForEditOutput.InspectionTypeTitle,
                InspectionLocationTitle = getInspectionForEditOutput.InspectionLocationTitle,
                InspectionOrganizationUnitList = await _inspectionsAppService.GetAllOrganizationUnitForTableDropdown(),
                InspectionTypeList = await _inspectionsAppService.GetAllInspectionTypeForTableDropdown(),
                InspectionLocationList = await _inspectionsAppService.GetAllInspectionLocationForTableDropdown(),
                InspectionUserReportList = await _inspectionsAppService.GetAllUserForTableDropdown(),
                InternalUserList = getInspectionForEditOutput.Inspection.InternalUser != null
                    ? getInspectionForEditOutput.Inspection.InternalUser.Split(',').Select(item => item.Trim()).ToArray()
                    : null,
                InspectionFiles = inspectionFiles
            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        /// <summary>
        /// Visual Builder page for creating/editing inspection checklists (SafetyCulture-like UI)
        /// </summary>
        [AbpMvcAuthorize(AppPermissions.Pages_ChecklistDetails_Create, AppPermissions.Pages_ChecklistDetails_Edit)]
        public async Task<ActionResult> ChecklistVisualBuilder(int? id)
        {
            CreateOrEditInspectionChecklistDto inspectionChecklist;

            if (id.HasValue)
            {
                var checklistDetail = await _checklistDetailsAppService.GetChecklistDetailForEdit(new EntityDto { Id = id.Value });
                inspectionChecklist = new CreateOrEditInspectionChecklistDto
                {
                    Id = checklistDetail.ChecklistDetail.Id,
                    ChecklistName = checklistDetail.ChecklistDetail.ChecklistName,
                    Description = checklistDetail.ChecklistDetail.Description,
                    JsonData = checklistDetail.ChecklistDetail.JsonData
                };
            }
            else
            {
                inspectionChecklist = new CreateOrEditInspectionChecklistDto();
            }

            var viewModel = new CreateOrEditInspectionChecklistViewModel
            {
                InspectionChecklist = inspectionChecklist
            };

            return View(viewModel);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_ChecklistDetails_Create, AppPermissions.Pages_ChecklistDetails_Edit)]
        public async Task<ActionResult> ChecklistCreateOrEdit(int? id)
        {
            CreateOrEditInspectionChecklistDto inspectionChecklist;

            if (id.HasValue)
            {
                var checklistDetail = await _checklistDetailsAppService.GetChecklistDetailForEdit(new EntityDto { Id = id.Value });
                inspectionChecklist = new CreateOrEditInspectionChecklistDto
                {
                    Id = checklistDetail.ChecklistDetail.Id,
                    ChecklistName = checklistDetail.ChecklistDetail.ChecklistName,
                    Description = checklistDetail.ChecklistDetail.Description,
                    JsonData = checklistDetail.ChecklistDetail.JsonData
                };
            }
            else
            {
                inspectionChecklist = new CreateOrEditInspectionChecklistDto();
            }

            var viewModel = new CreateOrEditInspectionChecklistViewModel
            {
                InspectionChecklist = inspectionChecklist
            };

            return View(viewModel);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task<PartialViewResult> GetInspectionChecklistModal(int inspectionId)
        {
            // Get inspection details
            var inspection = await _inspectionsAppService.GetInspectionForEdit(new EntityDto { Id = inspectionId });

            // Get available inspection checklists (IsProcess=false, IsClause=false)
            var checklistsResult = await _checklistDetailsAppService.GetAllInspectionChecklists(new GRC.QMS.App.InternalAudit.Dtos.GetAllChecklistDetailsInput
            {
                MaxResultCount = int.MaxValue,
                SkipCount = 0
            });

            var viewModel = new SelectInspectionChecklistViewModel
            {
                InspectionId = inspectionId,
                InspectionTitle = inspection.Inspection.Title,
                AvailableChecklists = checklistsResult.Items.ToList()
            };

            return PartialView("_GetInspectionChecklistModal", viewModel);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task<ActionResult> ExecuteChecklist(int inspectionId)
        {
            // Get inspection with checklist data
            var inspectionWithChecklist = await _inspectionsAppService.GetInspectionWithChecklist(inspectionId);

            if (inspectionWithChecklist.Inspection.ChecklistId == null)
            {
                // No checklist attached, redirect back to index
                return RedirectToAction("Index");
            }

            // Parse JsonData to get the tab structure (Titles > Subtitles > Questions)
            var tabData = new List<InspectionTitle>();
            if (!string.IsNullOrEmpty(inspectionWithChecklist.Inspection.JsonData))
            {
                var checklistData = Newtonsoft.Json.JsonConvert.DeserializeObject<GRC.Inpection.Dtos.InspectionChecklistJsonDto>(inspectionWithChecklist.Inspection.JsonData);
                if (checklistData?.Titles != null)
                {
                    for (int ti = 0; ti < checklistData.Titles.Count; ti++)
                    {
                        var title = checklistData.Titles[ti];
                        var inspectionTitle = new InspectionTitle
                        {
                            TitleId = ti,
                            TitleGuid = title.Id,
                            TitleName = title.Title,
                            Subtitles = new List<InspectionSubtitle>()
                        };

                        if (title.Subtitles != null)
                        {
                            for (int si = 0; si < title.Subtitles.Count; si++)
                            {
                                var subtitle = title.Subtitles[si];
                                var inspectionSubtitle = new InspectionSubtitle
                                {
                                    SubtitleId = si,
                                    SubtitleGuid = subtitle.Id,
                                    SubtitleName = subtitle.Subtitle,
                                    Questions = new List<InspectionQuestion>()
                                };

                                if (subtitle.Questions != null)
                                {
                                    for (int qi = 0; qi < subtitle.Questions.Count; qi++)
                                    {
                                        var question = subtitle.Questions[qi];
                                        inspectionSubtitle.Questions.Add(new InspectionQuestion
                                        {
                                            QuestionId = qi,
                                            QuestionGuid = question.Id,
                                            Question = question.Question
                                        });
                                    }
                                }

                                inspectionTitle.Subtitles.Add(inspectionSubtitle);
                            }
                        }

                        tabData.Add(inspectionTitle);
                    }
                }
            }

            ViewData["TabData"] = tabData;

            var viewModel = new ExecuteChecklistViewModel
            {
                InspectionId = inspectionWithChecklist.Inspection.Id,
                InspectionTitle = inspectionWithChecklist.Inspection.Title,
                InspectionDate = inspectionWithChecklist.Inspection.Date,
                InspectionType = inspectionWithChecklist.InspectionTypeTitle,
                InspectionLocation = inspectionWithChecklist.InspectionLocationTitle,
                Department = inspectionWithChecklist.OrganizationUnitDisplayName,
                ChecklistName = inspectionWithChecklist.ChecklistName,
                ChecklistId = inspectionWithChecklist.Inspection.ChecklistId
            };

            return View(viewModel);
        }

        /// <summary>
        /// Execute Visual Checklist - for Visual Builder JSON format
        /// Supports Finding system with Internal/External communication
        /// </summary>
        [AbpMvcAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task<ActionResult> ExecuteVisualChecklist(int inspectionId)
        {
            var inspectionWithChecklist = await _inspectionsAppService.GetInspectionWithChecklist(inspectionId);

            if (inspectionWithChecklist.Inspection.ChecklistId == null)
            {
                return RedirectToAction("Index");
            }

            // Get vendors for external communication
            var vendors = await _inspectionsAppService.GetAllVendorsForDropdown();

            // Get employee list with department hierarchy for DropDownTree
            var employeeList = await _inspectionsAppService.UserListWithDepartment();
            ViewBag.EmployeeList = employeeList;

            var viewModel = new ExecuteVisualChecklistViewModel
            {
                InspectionId = inspectionWithChecklist.Inspection.Id,
                InspectionTitle = inspectionWithChecklist.Inspection.Title,
                InspectionDate = inspectionWithChecklist.Inspection.Date,
                InspectionType = inspectionWithChecklist.InspectionTypeTitle,
                InspectionLocation = inspectionWithChecklist.InspectionLocationTitle,
                Department = inspectionWithChecklist.OrganizationUnitDisplayName,
                ChecklistName = inspectionWithChecklist.ChecklistName,
                ChecklistId = inspectionWithChecklist.Inspection.ChecklistId,
                ChecklistJsonData = inspectionWithChecklist.Inspection.JsonData ?? "{}",
                CurrentUserId = AbpSession.UserId ?? 0,
                CurrentUserName = "",
                EmployeeList = employeeList,
                Vendors = vendors
            };

            return View(viewModel);
        }


        /// <summary>
        /// Returns the question partial view for AJAX loading (like Audit's AddEditQuestion)
        /// </summary>
        [HttpPost]
        [AbpMvcAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task<PartialViewResult> AddEditQuestion(int inspectionId, int titleIndex, int subtitleIndex, int pageNumber = 1)
        {
            var model = await _inspectionsAppService.GetChecklistQuestionForEdit(new GetChecklistQuestionInput
            {
                InspectionId = inspectionId,
                TitleIndex = titleIndex,
                SubtitleIndex = subtitleIndex,
                PageNumber = pageNumber
            });

            return PartialView("_AddEditQuestion", model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<ActionResult> PrintReport(int inspectionId)
        {
            var inspectionWithChecklist = await _inspectionsAppService.GetInspectionWithChecklist(inspectionId);

            // Get inspector name
            var inspection = await _inspectionsAppService.GetInspectionForEdit(new Abp.Application.Services.Dto.EntityDto { Id = inspectionId });
            ViewBag.InspectorName = inspection.Inspection.InternalUser ?? "-";

            return View(inspectionWithChecklist);
        }

        /// <summary>
        /// Opens the Report Builder modal for customizing report sections
        /// </summary>
        [AbpMvcAuthorize(AppPermissions.Pages_Inspections)]
        public PartialViewResult ReportBuilderModal()
        {
            return PartialView("_ReportBuilderModal");
        }

        /// <summary>
        /// Dynamic Report - renders report with selected sections only
        /// </summary>
        [AbpMvcAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<ActionResult> DynamicReport(int inspectionId, string sections = null)
        {
            var inspectionWithChecklist = await _inspectionsAppService.GetInspectionWithChecklist(inspectionId);

            // Get inspector name
            var inspection = await _inspectionsAppService.GetInspectionForEdit(new Abp.Application.Services.Dto.EntityDto { Id = inspectionId });
            ViewBag.InspectorName = inspection.Inspection.InternalUser ?? "-";

            // Pass sections JSON to view
            ViewBag.Sections = sections ?? "{}";

            return View(inspectionWithChecklist);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task<PartialViewResult> SendToExternalModal(int inspectionId, string ncId)
        {
            var vendors = await _inspectionsAppService.GetAllVendorsForDropdown();

            var viewModel = new SendToExternalViewModel
            {
                InspectionId = inspectionId,
                NcId = ncId,
                Vendors = vendors
            };

            return PartialView("_SendToExternalModal", viewModel);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task<PartialViewResult> SendToInternalModal(int inspectionId, string ncId)
        {
            var employees = await _inspectionsAppService.UserListWithDepartment();
            var ncList = await _inspectionsAppService.GetNonConformitiesList(inspectionId);
            var nc = ncList?.FirstOrDefault(n => n.NcId == ncId);

            var viewModel = new SendToInternalViewModel
            {
                InspectionId = inspectionId,
                NcId = ncId,
                NcTitle = nc?.Title ?? "",
                EmployeeList = employees
            };

            return PartialView("_SendToInternalModal", viewModel);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<ActionResult> NcDetails(int inspectionId, string ncId)
        {
            var inspection = await _inspectionsAppService.GetInspectionForEdit(new Abp.Application.Services.Dto.EntityDto { Id = inspectionId });
            var ncList = await _inspectionsAppService.GetNonConformitiesList(inspectionId);
            var nc = ncList?.FirstOrDefault(n => n.NcId == ncId);

            if (nc == null)
            {
                return RedirectToAction("Index");
            }

            // Check if current user is assigned to this NC
            var currentUserId = AbpSession.UserId?.ToString() ?? "";
            var isCurrentUserAssigned = nc.AssignedUserIds?.Contains(currentUserId) == true;
            var hasAdminPermission = await IsGrantedAsync(AppPermissions.Pages_Administration);

            var viewModel = new NcDetailsViewModel
            {
                InspectionId = inspectionId,
                InspectionTitle = inspection.Inspection.Title,
                NcId = ncId,
                NcTitle = nc.Title,  // NC Title (editable)
                NcDescription = nc.Description,  // NC Description (editable)
                NcStatus = nc.Status,
                NcStatusText = GetNcStatusText(nc.Status),
                QuestionId = nc.QuestionId,
                QuestionText = nc.QuestionText ?? nc.Title,  // Actual question text
                QuestionLocation = nc.Location,
                ReportedBy = nc.ReportedBy,
                ReportedAt = nc.ReportedAt,
                // External Access
                HasExternalAccess = nc.HasExternalAccess,
                VendorName = nc.VendorName,
                ExternalMessage = nc.ExternalMessage,
                ExternalDueDate = nc.ExternalDueDate,
                // Internal Access
                HasInternalAccess = nc.HasInternalAccess,
                AssignedUserIds = nc.AssignedUserIds ?? new List<string>(),
                AssignedUserNames = nc.AssignedUserNames ?? new List<string>(),
                InternalMessage = nc.InternalMessage,
                InternalDueDate = nc.InternalDueDate,
                // Current User Access
                IsCurrentUserAssigned = isCurrentUserAssigned,
                CanReviewEvidence = isCurrentUserAssigned || hasAdminPermission,
                // Root Cause
                RequiresRootCause = nc.RequiresRootCause,
                RootCauseStatus = GetRootCauseStatusText(nc.RootCauseStatus)
            };

            return View(viewModel);
        }

        /// <summary>
        /// Returns the NC Details modal partial view
        /// </summary>
        [AbpMvcAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<PartialViewResult> NcDetailsModal(int inspectionId, string ncId)
        {
            var inspection = await _inspectionsAppService.GetInspectionForEdit(new Abp.Application.Services.Dto.EntityDto { Id = inspectionId });
            var ncList = await _inspectionsAppService.GetNonConformitiesList(inspectionId);
            var nc = ncList?.FirstOrDefault(n => n.NcId == ncId);

            if (nc == null)
            {
                throw new Abp.UI.UserFriendlyException(L("NonConformityNotFound"));
            }

            // Check if current user is assigned to this NC
            var currentUserId = AbpSession.UserId?.ToString() ?? "";
            var isCurrentUserAssigned = nc.AssignedUserIds?.Contains(currentUserId) == true;
            var hasAdminPermission = await IsGrantedAsync(AppPermissions.Pages_Administration);

            var viewModel = new NcDetailsViewModel
            {
                InspectionId = inspectionId,
                InspectionTitle = inspection.Inspection.Title,
                NcId = ncId,
                NcTitle = nc.Title,  // NC Title (editable)
                NcDescription = nc.Description,  // NC Description (editable)
                NcStatus = nc.Status,
                NcStatusText = GetNcStatusText(nc.Status),
                QuestionId = nc.QuestionId,
                QuestionText = nc.QuestionText ?? nc.Title,  // Actual question text
                QuestionLocation = nc.Location,
                ReportedBy = nc.ReportedBy,
                ReportedAt = nc.ReportedAt,
                // External Access
                HasExternalAccess = nc.HasExternalAccess,
                VendorName = nc.VendorName,
                ExternalMessage = nc.ExternalMessage,
                ExternalDueDate = nc.ExternalDueDate,
                // Internal Access
                HasInternalAccess = nc.HasInternalAccess,
                AssignedUserIds = nc.AssignedUserIds ?? new List<string>(),
                AssignedUserNames = nc.AssignedUserNames ?? new List<string>(),
                InternalMessage = nc.InternalMessage,
                InternalDueDate = nc.InternalDueDate,
                // Current User Access
                IsCurrentUserAssigned = isCurrentUserAssigned,
                CanReviewEvidence = isCurrentUserAssigned || hasAdminPermission,
                // Root Cause
                RequiresRootCause = nc.RequiresRootCause,
                RootCauseStatus = GetRootCauseStatusText(nc.RootCauseStatus)
            };

            return PartialView("_NcDetailsModal", viewModel);
        }

        private string GetNcStatusText(int status)
        {
            return status switch
            {
                1 => L("Open"),
                2 => L("InProgress"),
                3 => L("Closed"),
                _ => "-"
            };
        }

        private string GetRootCauseStatusText(int status)
        {
            return status switch
            {
                0 => L("NotStarted"),
                1 => L("PendingReview"),
                2 => L("Approved"),
                3 => L("Rejected"),
                _ => L("NotStarted")
            };
        }

        [HttpPost]
        [AbpMvcAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<JsonResult> SendMessageWithFile()
        {
            try
            {
                var inspectionId = int.Parse(Request.Form["inspectionId"]);
                var ncId = Request.Form["ncId"].ToString();
                var message = Request.Form["message"].ToString();
                var file = Request.Form.Files.Count > 0 ? Request.Form.Files[0] : null;

                // First upload the file if provided
                string fileId = null;
                if (file != null)
                {
                    using (var stream = file.OpenReadStream())
                    {
                        var buffer = new byte[file.Length];
                        await stream.ReadAsync(buffer, 0, (int)file.Length);

                        var uploadResult = await _inspectionsAppService.UploadEvidence(new UploadEvidenceInput
                        {
                            InspectionId = inspectionId,
                            NcId = ncId,
                            FileName = file.FileName,
                            ContentType = file.ContentType,
                            FileContent = buffer,
                            UploadedByExternal = false
                        });

                        fileId = uploadResult?.Id;
                    }
                }

                // Add the communication with file reference
                var attachmentIds = !string.IsNullOrEmpty(fileId) ? new List<string> { fileId } : new List<string>();

                await _inspectionsAppService.AddCommunication(new AddCommunicationInput
                {
                    InspectionId = inspectionId,
                    NcId = ncId,
                    Message = message ?? "",
                    IsExternal = false,
                    AttachmentIds = attachmentIds
                });

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [AbpMvcAuthorize(AppPermissions.Pages_Inspections)]
        public async Task<JsonResult> UploadFile()
        {
            try
            {
                var inspectionId = int.Parse(Request.Form["inspectionId"]);
                var ncId = Request.Form["ncId"].ToString();
                var file = Request.Form.Files.Count > 0 ? Request.Form.Files[0] : null;

                if (file == null)
                {
                    return Json(new { success = false, message = L("PleaseSelectFile") });
                }

                using (var stream = file.OpenReadStream())
                {
                    var buffer = new byte[file.Length];
                    await stream.ReadAsync(buffer, 0, (int)file.Length);

                    var uploadResult = await _inspectionsAppService.UploadEvidence(new UploadEvidenceInput
                    {
                        InspectionId = inspectionId,
                        NcId = ncId,
                        FileName = file.FileName,
                        ContentType = file.ContentType,
                        FileContent = buffer,
                        UploadedByExternal = false
                    });

                    return Json(new { success = true, file = uploadResult });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        #region Response Image Upload

        [HttpPost]
        public async Task<JsonResult> UploadResponseImage()
        {
            try
            {
                var inspectionId = int.Parse(Request.Form["inspectionId"]);
                var checklistId = int.TryParse(Request.Form["checklistId"], out var cid) ? cid : 0;
                var questionId = Request.Form["questionId"].ToString();
                var imageType = Request.Form["imageType"].ToString();
                var file = Request.Form.Files.Count > 0 ? Request.Form.Files[0] : null;

                if (file == null || file.Length == 0)
                {
                    return Json(new { success = false, message = "No file provided" });
                }

                using (var memoryStream = new System.IO.MemoryStream())
                {
                    await file.CopyToAsync(memoryStream);
                    var buffer = memoryStream.ToArray();
                    var base64 = Convert.ToBase64String(buffer);
                    var dataUrl = $"data:{file.ContentType};base64,{base64}";

                    var blobUrl = await _inspectionsAppService.UploadResponseImage(
                        dataUrl, inspectionId, checklistId, questionId, imageType);

                    return Json(new { success = true, url = blobUrl });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Add communication with file attachments (uploaded via FormData).
        /// Files are uploaded to Azure Blob, then stored as file references in the communication JSON.
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> AddCommunicationWithFiles()
        {
            try
            {
                var inspectionId = int.Parse(Request.Form["inspectionId"]);
                var checklistId = int.TryParse(Request.Form["checklistId"], out var cid) ? cid : 0;
                var questionId = Request.Form["questionId"].ToString();
                var message = Request.Form["message"].ToString();
                var isExternal = bool.TryParse(Request.Form["isExternal"], out var ext) && ext;

                // Collect userIds from form (userIds[0], userIds[1], ...)
                var userIds = new System.Collections.Generic.List<long>();
                foreach (var key in Request.Form.Keys)
                {
                    if (key.StartsWith("userIds["))
                    {
                        if (long.TryParse(Request.Form[key], out var uid))
                            userIds.Add(uid);
                    }
                }

                // Upload files to Azure Blob storage (handled here in controller, not in AppService)
                var fileRefs = new System.Collections.Generic.List<GRC.Inpection.Dtos.CommFileDto>();
                if (Request.Form.Files.Count > 0)
                {
                    foreach (var file in Request.Form.Files)
                    {
                        using (var memoryStream = new System.IO.MemoryStream())
                        {
                            await file.CopyToAsync(memoryStream);
                            var buffer = memoryStream.ToArray();
                            var base64 = Convert.ToBase64String(buffer);
                            var dataUrl = $"data:{file.ContentType};base64,{base64}";

                            var blobUrl = await _inspectionsAppService.UploadResponseImage(
                                dataUrl, inspectionId, checklistId, questionId, "comm-file");

                            fileRefs.Add(new GRC.Inpection.Dtos.CommFileDto
                            {
                                FileName = file.FileName,
                                FilePath = blobUrl,
                                FileExtension = System.IO.Path.GetExtension(file.FileName),
                                FileSize = file.Length
                            });
                        }
                    }
                }

                // Parse optional vendorId for per-vendor thread
                int? vendorId = null;
                if (int.TryParse(Request.Form["vendorId"], out var vid) && vid > 0)
                    vendorId = vid;

                // Add communication with file references via regular AddCommunication
                await _inspectionsAppService.AddCommunication(
                    new GRC.Inpection.Dtos.AddCommunicationInput
                    {
                        InspectionId = inspectionId,
                        QuestionId = questionId,
                        Message = message,
                        IsExternal = isExternal,
                        UserIds = userIds,
                        VendorId = vendorId,
                        Files = fileRefs
                    });

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        #endregion

        #region Inspection Files (General)

        [HttpPost]
        [AbpMvcAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task<JsonResult> UploadInspectionFile(int inspectionId)
        {
            try
            {
                var file = Request.Form.Files.FirstOrDefault();
                if (file == null || file.Length == 0)
                {
                    return Json(new { success = false, message = "No file provided" });
                }

                using (var memoryStream = new System.IO.MemoryStream())
                {
                    await file.CopyToAsync(memoryStream);
                    var buffer = memoryStream.ToArray();

                    var uploadResult = await _inspectionsAppService.UploadInspectionFile(new UploadInspectionFileInput
                    {
                        InspectionId = inspectionId,
                        FileName = file.FileName,
                        FileType = file.ContentType,
                        FileContent = buffer
                    });

                    return Json(new { success = true, file = uploadResult });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetInspectionFiles(int inspectionId)
        {
            try
            {
                var files = await _inspectionsAppService.GetInspectionFiles(inspectionId);
                return Json(new { success = true, files = files });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [AbpMvcAuthorize(AppPermissions.Pages_Inspections_Edit)]
        public async Task<JsonResult> DeleteInspectionFile(int inspectionId, string fileName)
        {
            try
            {
                await _inspectionsAppService.DeleteInspectionFile(new DeleteInspectionFileInput
                {
                    InspectionId = inspectionId,
                    FileName = fileName
                });

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        #endregion

        #region AI Checklist Generation

        /// <summary>
        /// Show AI Generate Checklist Modal
        /// </summary>
        public PartialViewResult AIGenerateChecklistModal()
        {
            var model = new AIGenerateChecklistViewModel
            {
                Industries = GetIndustryList(),
                Languages = GetLanguageList()
            };
            return PartialView("_AIGenerateChecklistModal", model);
        }

        /// <summary>
        /// Generate checklist with AI
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> GenerateChecklistWithAI([FromBody] AIGenerateChecklistInput input)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(input?.Description) || input.Description.Length < 10)
                {
                    return Json(new { success = false, message = L("PleaseProvideDescription") });
                }

                string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
                string key = _appConfiguration["AzureOpenAI:Key"];
                string deploymentName = _appConfiguration["AzureOpenAI:DeploymentName"] ?? "MyNextLevelAIDeployment";

                if (string.IsNullOrEmpty(endpoint) || string.IsNullOrEmpty(key))
                {
                    return Json(new { success = false, message = "Azure OpenAI is not configured" });
                }

                var chatClient = new ChatClient(
                    credential: new ApiKeyCredential(key),
                    model: deploymentName,
                    options: new OpenAIClientOptions
                    {
                        Endpoint = new Uri(endpoint),
                        NetworkTimeout = TimeSpan.FromMinutes(25)
                    });

                var systemPrompt = BuildChecklistSystemPrompt();
                var userPrompt = BuildChecklistUserPrompt(input);

                var messages = new ChatMessage[]
                {
                    new SystemChatMessage(systemPrompt),
                    new UserChatMessage(userPrompt)
                };

                // Simple API call without options (C# 8.0 compatibility)
                ChatCompletion completion = await chatClient.CompleteChatAsync(messages);

                if (completion?.Content == null || completion.Content.Count == 0)
                {
                    return Json(new { success = false, message = "No response from AI" });
                }

                var responseJson = completion.Content[0].Text;

                // Log raw response for debugging
                Logger.Debug($"AI Raw Response: {responseJson?.Substring(0, Math.Min(500, responseJson?.Length ?? 0))}...");

                responseJson = ExtractJsonFromResponse(responseJson);

                var result = JsonSerializer.Deserialize<AIGenerateChecklistOutput>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                // Post-process to ensure proper structure
                result = PostProcessGeneratedChecklist(result);

                return Json(new { success = true, result = result });
            }
            catch (JsonException jsonEx)
            {
                Logger.Error($"JSON Parse Error: {jsonEx.Message}");
                return Json(new { success = false, message = $"Failed to parse AI response: {jsonEx.Message}" });
            }
            catch (RequestFailedException rfEx)
            {
                Logger.Error($"Azure OpenAI Error: {rfEx.Message}");
                return Json(new { success = false, message = $"Azure OpenAI Error: {rfEx.Message}" });
            }
            catch (Exception ex)
            {
                Logger.Error($"AI Generation Error: {ex.Message}", ex);
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        /// <summary>
        /// Suggest questions with AI for a section
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> SuggestQuestionsWithAI([FromBody] AISuggestQuestionsInput input)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(input?.SectionTitle))
                {
                    return Json(new { success = false, message = L("SectionTitleRequired") });
                }

                string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
                string key = _appConfiguration["AzureOpenAI:Key"];
                string deploymentName = _appConfiguration["AzureOpenAI:DeploymentName"] ?? "MyNextLevelAIDeployment";

                if (string.IsNullOrEmpty(endpoint) || string.IsNullOrEmpty(key))
                {
                    return Json(new { success = false, message = "Azure OpenAI is not configured" });
                }

                var chatClient = new ChatClient(
                    credential: new ApiKeyCredential(key),
                    model: deploymentName,
                    options: new OpenAIClientOptions
                    {
                        Endpoint = new Uri(endpoint),
                        NetworkTimeout = TimeSpan.FromMinutes(25)
                    });

                var systemPrompt = BuildSuggestQuestionsSystemPrompt();
                var userPrompt = BuildSuggestQuestionsUserPrompt(input);

                var messages = new ChatMessage[]
                {
                    new SystemChatMessage(systemPrompt),
                    new UserChatMessage(userPrompt)
                };

                // Simple API call without options (C# 8.0 compatibility)
                ChatCompletion completion = await chatClient.CompleteChatAsync(messages);

                if (completion?.Content == null || completion.Content.Count == 0)
                {
                    return Json(new { success = false, message = "No response from AI" });
                }

                var responseJson = completion.Content[0].Text;

                // Log raw response for debugging
                Logger.Debug($"AI Suggest Raw Response: {responseJson?.Substring(0, Math.Min(500, responseJson?.Length ?? 0))}...");

                responseJson = ExtractJsonFromResponse(responseJson);

                var result = JsonSerializer.Deserialize<AISuggestQuestionsOutput>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return Json(new { success = true, result = result });
            }
            catch (JsonException jsonEx)
            {
                Logger.Error($"JSON Parse Error in SuggestQuestions: {jsonEx.Message}");
                return Json(new { success = false, message = $"Failed to parse AI response: {jsonEx.Message}" });
            }
            catch (RequestFailedException rfEx)
            {
                Logger.Error($"Azure OpenAI Error in SuggestQuestions: {rfEx.Message}");
                return Json(new { success = false, message = $"Azure OpenAI Error: {rfEx.Message}" });
            }
            catch (Exception ex)
            {
                Logger.Error($"AI Suggest Error: {ex.Message}", ex);
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        #region AI Helper Methods

        private string BuildChecklistSystemPrompt()
        {
            return @"You are an expert safety and compliance checklist creator. Generate comprehensive inspection checklists based on user requirements.

RESPONSE TYPES (use appropriate type for each question):
- 'yesnona' for Yes/No/N/A questions (most common)
- 'safeunsafe' for safety assessments
- 'passfail' for equipment checks
- 'compliant' for compliance questions
- 'text' for open-ended observations
- 'number' for measurements (include unit, min, max)
- 'media' for photo/video capture
- 'signature' for sign-offs
- 'location' for GPS
- 'datetime' for date/time

STRUCTURE:
- Start with Title Page (isTitlePage: true) with fields: site, inspectiondate, person
- Group questions into logical sections
- Order from most critical to least critical

OPTIONS FORMAT (for multiple choice):
- Positive: {""text"": ""Yes"", ""color"": ""#28a745"", ""score"": 1, ""flagged"": false}
- Negative: {""text"": ""No"", ""color"": ""#dc3545"", ""score"": 0, ""flagged"": true}
- Neutral: {""text"": ""N/A"", ""color"": ""#6c757d"", ""score"": null, ""flagged"": false}

Return ONLY valid JSON:
{
  ""checklistName"": ""string"",
  ""description"": ""string"",
  ""pages"": [{
    ""title"": ""string"",
    ""description"": ""string"",
    ""isTitlePage"": boolean,
    ""items"": [{
      ""type"": ""section"",
      ""subtitle"": ""string"",
      ""isRepeat"": false,
      ""questions"": [{
        ""question"": ""string"",
        ""responseType"": ""string"",
        ""required"": boolean,
        ""isTitleField"": boolean,
        ""options"": [],
        ""settings"": {},
        ""rationale"": ""string"",
        ""complianceReference"": ""string""
      }]
    }]
  }],
  ""metadata"": {
    ""totalPages"": number,
    ""totalSections"": number,
    ""totalQuestions"": number,
    ""complianceStandards"": []
  }
}";
        }

        private string BuildChecklistUserPrompt(AIGenerateChecklistInput input)
        {
            var prompt = $"Create inspection checklist for: {input.Description}\n";

            if (!string.IsNullOrEmpty(input.Industry))
                prompt += $"Industry: {input.Industry}\n";

            if (!string.IsNullOrEmpty(input.Language) && input.Language != "en")
                prompt += $"Generate in: {GetLanguageName(input.Language)}\n";

            if (input.IncludeComplianceStandards)
                prompt += "Include compliance standards (OSHA, ISO, etc.)\n";

            if (input.IncludeScoring)
                prompt += "Add scoring to questions\n";

            if (input.IncludeMediaCapture)
                prompt += "Include photo requirements where appropriate\n";

            if (input.TargetQuestionCount.HasValue)
                prompt += $"Target ~{input.TargetQuestionCount} questions\n";

            prompt += "\nReturn ONLY valid JSON.";
            return prompt;
        }

        private string BuildSuggestQuestionsSystemPrompt()
        {
            return @"Suggest inspection questions for a section. Return unique, actionable questions.

Return ONLY this JSON:
{
  ""suggestions"": [{
    ""question"": ""string"",
    ""responseType"": ""yesnona"",
    ""required"": true,
    ""options"": [
      {""text"": ""Yes"", ""color"": ""#28a745"", ""score"": 1, ""flagged"": false},
      {""text"": ""No"", ""color"": ""#dc3545"", ""score"": 0, ""flagged"": true},
      {""text"": ""N/A"", ""color"": ""#6c757d"", ""score"": null, ""flagged"": false}
    ],
    ""rationale"": ""string"",
    ""complianceReference"": ""string""
  }]
}";
        }

        private string BuildSuggestQuestionsUserPrompt(AISuggestQuestionsInput input)
        {
            var prompt = $"Section: {input.SectionTitle}\n";

            if (!string.IsNullOrEmpty(input.ChecklistContext))
                prompt += $"Context: {input.ChecklistContext}\n";

            if (!string.IsNullOrEmpty(input.Industry))
                prompt += $"Industry: {input.Industry}\n";

            if (input.ExistingQuestions?.Any() == true)
            {
                prompt += "Existing questions (don't duplicate):\n";
                foreach (var q in input.ExistingQuestions)
                    prompt += $"- {q}\n";
            }

            prompt += $"\nSuggest {input.SuggestionCount} new questions. Return ONLY JSON.";
            return prompt;
        }

        private string ExtractJsonFromResponse(string response)
        {
            if (string.IsNullOrEmpty(response)) return response;

            var trimmed = response.Trim();

            if (trimmed.StartsWith("```json"))
            {
                var endIndex = trimmed.LastIndexOf("```");
                if (endIndex > 7)
                    return trimmed.Substring(7, endIndex - 7).Trim();
            }
            else if (trimmed.StartsWith("```"))
            {
                var firstNewline = trimmed.IndexOf('\n');
                var endIndex = trimmed.LastIndexOf("```");
                if (firstNewline > 0 && endIndex > firstNewline)
                    return trimmed.Substring(firstNewline + 1, endIndex - firstNewline - 1).Trim();
            }

            return trimmed;
        }

        private AIGenerateChecklistOutput PostProcessGeneratedChecklist(AIGenerateChecklistOutput result)
        {
            if (result == null) return new AIGenerateChecklistOutput();

            result.Pages ??= new List<AIGeneratedPage>();

            foreach (var page in result.Pages)
            {
                page.Items ??= new List<AIGeneratedItem>();
                foreach (var item in page.Items)
                {
                    if (item.Type == "section" && item.Questions != null)
                    {
                        foreach (var q in item.Questions)
                        {
                            EnsureOptionColors(q.Options);
                            if (page.IsTitlePage && IsTitleFieldType(q.ResponseType))
                                q.IsTitleField = true;
                        }
                    }
                }
            }

            // Calculate metadata
            result.Metadata ??= new AIGenerationMetadata();
            result.Metadata.TotalPages = result.Pages.Count;
            result.Metadata.TotalSections = result.Pages.SelectMany(p => p.Items ?? new List<AIGeneratedItem>()).Count(i => i.Type == "section");
            result.Metadata.TotalQuestions = result.Pages
                .SelectMany(p => p.Items ?? new List<AIGeneratedItem>())
                .Where(i => i.Type == "section")
                .SelectMany(i => i.Questions ?? new List<AIGeneratedQuestion>())
                .Count();
            result.Metadata.GeneratedAt = DateTime.UtcNow;

            return result;
        }

        private bool IsTitleFieldType(string responseType)
        {
            var types = new[] { "site", "inspectiondate", "person", "inspectionlocation", "documentnumber", "asset", "company" };
            return types.Contains(responseType?.ToLower());
        }

        private void EnsureOptionColors(List<AIGeneratedOption> options)
        {
            if (options == null) return;

            foreach (var opt in options)
            {
                if (!string.IsNullOrEmpty(opt.Color) && opt.Color.StartsWith("#")) continue;

                var text = opt.Text?.ToLower() ?? "";
                if (text == "yes" || text == "pass" || text == "safe" || text == "compliant")
                {
                    opt.Color = "#28a745";
                    opt.Score = opt.Score ?? 1;
                }
                else if (text == "no" || text == "fail" || text == "unsafe" || text.Contains("non-compliant"))
                {
                    opt.Color = "#dc3545";
                    opt.Score = opt.Score ?? 0;
                    opt.Flagged = true;
                }
                else
                {
                    opt.Color = "#6c757d";
                }
            }
        }

        private string GetLanguageName(string code)
        {
            return code?.ToLower() switch
            {
                "ar" => "Arabic",
                "es" => "Spanish",
                "fr" => "French",
                "de" => "German",
                _ => "English"
            };
        }

        private List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> GetIndustryList()
        {
            return new List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>
            {
                new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = "", Text = L("SelectIndustry") },
                new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = "Manufacturing", Text = L("Manufacturing") },
                new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = "Construction", Text = L("Construction") },
                new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = "Healthcare", Text = L("Healthcare") },
                new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = "Oil & Gas", Text = L("OilAndGas") },
                new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = "Food & Beverage", Text = L("FoodAndBeverage") },
                new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = "Retail", Text = L("Retail") },
                new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = "Transportation", Text = L("Transportation") },
                new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = "Hospitality", Text = L("Hospitality") },
                new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = "Education", Text = L("Education") },
                new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = "Other", Text = L("Other") }
            };
        }

        private List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> GetLanguageList()
        {
            return new List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>
            {
                new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = "en", Text = "English" },
                new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = "ar", Text = "العربية" }
            };
        }

        #endregion

        #endregion

    }
}