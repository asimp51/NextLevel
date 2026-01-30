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

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Inspections)]
    public class InspectionsController : GRCControllerBase
    {
        private readonly IInspectionsAppService _inspectionsAppService;
        private readonly IChecklistDetailsAppService _checklistDetailsAppService;

        public InspectionsController(
            IInspectionsAppService inspectionsAppService,
            IChecklistDetailsAppService checklistDetailsAppService)
        {
            _inspectionsAppService = inspectionsAppService;
            _checklistDetailsAppService = checklistDetailsAppService;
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
        public async Task<ActionResult> ExecuteChecklist(int inspectionId, int page = 1)
        {
            // First check if checklist is attached
            var inspectionWithChecklist = await _inspectionsAppService.GetInspectionWithChecklist(inspectionId);

            if (inspectionWithChecklist.Inspection.ChecklistId == null)
            {
                // No checklist attached, redirect back to index
                return RedirectToAction("Index");
            }

            // Get the checklist question for edit with pagination
            var model = await _inspectionsAppService.GetChecklistQuestionForEdit(new GetChecklistQuestionInput
            {
                InspectionId = inspectionId,
                PageNumber = page
            });

            return View(model);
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
                NcDescription = nc.Description,
                NcStatus = nc.Status,
                NcStatusText = GetNcStatusText(nc.Status),
                QuestionText = nc.Title,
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

    }
}