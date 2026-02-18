using System;
using System.Threading.Tasks;
using Abp.Authorization;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using GRC.Inpection;
using GRC.Inpection.Dtos;
using GRC.Web.Models.External;

namespace GRC.Web.Controllers
{
    public class ExternalInspectionController : GRCControllerBase
    {
        private readonly IInspectionsAppService _inspectionsAppService;

        public ExternalInspectionController(IInspectionsAppService inspectionsAppService)
        {
            _inspectionsAppService = inspectionsAppService;
        }

        [AbpAllowAnonymous]
        public async Task<ActionResult> Index(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return View("Error", new ExternalInspectionViewModel
                {
                    IsValid = false,
                    ErrorMessage = L("InvalidAccessToken")
                });
            }

            try
            {
                var result = await _inspectionsAppService.ValidateExternalAccess(token);

                // Record access for audit trail
                if (result.IsValid)
                {
                    var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
                    var userAgent = Request.Headers["User-Agent"].ToString();
                    await _inspectionsAppService.RecordExternalAccess(token, ipAddress, userAgent);
                }

                var viewModel = new ExternalInspectionViewModel
                {
                    AccessToken = token,
                    IsValid = result.IsValid,
                    IsExpired = result.IsExpired,
                    ErrorMessage = result.ErrorMessage,
                    InspectionId = result.InspectionId,
                    InspectionTitle = result.InspectionTitle,
                    NcId = result.NcId,
                    VendorName = result.VendorName,
                    ExpiresAt = result.ExpiresAt,
                    RequiresRootCause = result.RequiresRootCause,
                    IsQuestionLevel = result.IsQuestionLevel,
                    QuestionId = result.QuestionId,
                    QuestionText = result.QuestionText,
                    VendorId = result.VendorId
                };

                // Question-level external access
                if (result.IsQuestionLevel)
                {
                    viewModel.Message = result.Message;
                }
                // NC-level external access (existing flow)
                else if (result.NonConformity != null)
                {
                    viewModel.NcDescription = result.NonConformity.Description;
                    viewModel.NcStatus = result.NonConformity.Status.ToString();
                    viewModel.Message = result.NonConformity.ExternalAccess?.Message;
                    viewModel.DueDate = result.NonConformity.ExternalAccess?.DueDate;

                    // Map Root Cause if exists
                    if (result.NonConformity.RootCause != null)
                    {
                        viewModel.ImmediateCause = result.NonConformity.RootCause.ImmediateCause;
                        viewModel.UnderlyingCause = result.NonConformity.RootCause.UnderlyingCause;
                        viewModel.CorrectiveAction = result.NonConformity.RootCause.CorrectiveAction;
                        viewModel.PreventiveAction = result.NonConformity.RootCause.PreventiveAction;
                        viewModel.RootCauseStatus = result.NonConformity.RootCause.Status.ToString();
                    }
                }

                if (!result.IsValid)
                {
                    return View("Error", viewModel);
                }

                return View(viewModel);
            }
            catch (Exception ex)
            {
                Logger.Error("Error validating external access", ex);
                return View("Error", new ExternalInspectionViewModel
                {
                    IsValid = false,
                    ErrorMessage = L("AnErrorOccurred")
                });
            }
        }

        [AbpAllowAnonymous]
        [HttpPost]
        public async Task<JsonResult> SubmitRootCause([FromBody] ExternalRootCauseInput input)
        {
            try
            {
                var result = await _inspectionsAppService.ValidateExternalAccess(input.AccessToken);
                if (!result.IsValid)
                {
                    return Json(new { success = false, message = result.ErrorMessage });
                }

                await _inspectionsAppService.SubmitRootCause(new SubmitRootCauseInput
                {
                    InspectionId = result.InspectionId,
                    NcId = result.NcId,
                    ImmediateCause = input.ImmediateCause,
                    UnderlyingCause = input.UnderlyingCause,
                    CorrectiveAction = input.CorrectiveAction,
                    PreventiveAction = input.PreventiveAction,
                    IsExternalSubmission = true
                });

                return Json(new { success = true, message = L("RootCauseSubmittedSuccessfully") });
            }
            catch (Exception ex)
            {
                Logger.Error("Error submitting root cause", ex);
                return Json(new { success = false, message = ex.Message });
            }
        }

        [AbpAllowAnonymous]
        [HttpPost]
        public async Task<JsonResult> AddMessage([FromBody] ExternalMessageInput input)
        {
            try
            {
                var result = await _inspectionsAppService.ValidateExternalAccess(input.AccessToken);
                if (!result.IsValid)
                {
                    return Json(new { success = false, message = result.ErrorMessage });
                }

                if (result.IsQuestionLevel)
                {
                    // Question-level communication tagged with vendorId
                    await _inspectionsAppService.AddCommunication(new AddCommunicationInput
                    {
                        InspectionId = result.InspectionId,
                        QuestionId = result.QuestionId,
                        Message = input.Message,
                        IsExternal = true,
                        ExternalUserName = result.VendorName,
                        VendorId = result.VendorId
                    });
                }
                else
                {
                    // NC-level communication (existing flow)
                    await _inspectionsAppService.AddCommunication(new AddCommunicationInput
                    {
                        InspectionId = result.InspectionId,
                        NcId = result.NcId,
                        Message = input.Message,
                        IsExternal = true,
                        ExternalUserName = result.VendorName
                    });
                }

                return Json(new { success = true, message = L("MessageSentSuccessfully") });
            }
            catch (Exception ex)
            {
                Logger.Error("Error adding message", ex);
                return Json(new { success = false, message = ex.Message });
            }
        }

        [AbpAllowAnonymous]
        [HttpPost]
        public async Task<JsonResult> DeleteMessage([FromBody] ExternalDeleteMessageInput input)
        {
            try
            {
                var result = await _inspectionsAppService.ValidateExternalAccess(input.AccessToken);
                if (!result.IsValid)
                {
                    return Json(new { success = false, message = result.ErrorMessage });
                }

                await _inspectionsAppService.DeleteCommunication(new DeleteCommunicationInput
                {
                    InspectionId = result.InspectionId,
                    NcId = result.NcId,
                    CommunicationId = input.CommunicationId,
                    IsExternal = true,
                    AccessToken = input.AccessToken
                });

                return Json(new { success = true, message = "Message deleted" });
            }
            catch (Exception ex)
            {
                Logger.Error("Error deleting message", ex);
                return Json(new { success = false, message = ex.Message });
            }
        }

        [AbpAllowAnonymous]
        [HttpPost]
        public async Task<JsonResult> UploadFile()
        {
            try
            {
                var accessToken = Request.Form["accessToken"].ToString();
                var file = Request.Form.Files.Count > 0 ? Request.Form.Files[0] : null;

                if (file == null)
                {
                    return Json(new { success = false, message = L("PleaseSelectFile") });
                }

                var result = await _inspectionsAppService.ValidateExternalAccess(accessToken);
                if (!result.IsValid)
                {
                    return Json(new { success = false, message = result.ErrorMessage });
                }

                using (var stream = file.OpenReadStream())
                {
                    var buffer = new byte[file.Length];
                    await stream.ReadAsync(buffer, 0, (int)file.Length);

                    var uploadResult = await _inspectionsAppService.UploadEvidence(new UploadEvidenceInput
                    {
                        InspectionId = result.InspectionId,
                        NcId = result.NcId,
                        FileName = file.FileName,
                        ContentType = file.ContentType,
                        FileContent = buffer,
                        UploadedByExternal = true,
                        ExternalUserName = result.VendorName
                    });

                    return Json(new { success = true, message = L("FileUploadedSuccessfully"), file = uploadResult });
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Error uploading file", ex);
                return Json(new { success = false, message = ex.Message });
            }
        }

        [AbpAllowAnonymous]
        [HttpGet]
        public async Task<JsonResult> GetCommunications(string token)
        {
            try
            {
                var result = await _inspectionsAppService.ValidateExternalAccess(token);
                if (!result.IsValid)
                {
                    return Json(new { success = false, message = result.ErrorMessage });
                }

                if (result.IsQuestionLevel)
                {
                    // Question-level: get only this vendor's communications
                    var communications = await _inspectionsAppService.GetQuestionCommunicationsForVendor(
                        result.InspectionId, result.QuestionId, result.VendorId ?? 0);
                    return Json(new { success = true, data = communications });
                }
                else
                {
                    var communications = await _inspectionsAppService.GetNcCommunications(result.InspectionId, result.NcId);
                    return Json(new { success = true, data = communications });
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Error getting communications", ex);
                return Json(new { success = false, message = ex.Message });
            }
        }

        [AbpAllowAnonymous]
        [HttpGet]
        public async Task<JsonResult> GetFiles(string token)
        {
            try
            {
                var result = await _inspectionsAppService.ValidateExternalAccess(token);
                if (!result.IsValid)
                {
                    return Json(new { success = false, message = result.ErrorMessage });
                }

                var files = await _inspectionsAppService.GetAllFiles(result.InspectionId);
                // Filter to only this NC's files
                var ncFiles = files.Files.FindAll(f => f.NcId == result.NcId);
                return Json(new { success = true, data = ncFiles });
            }
            catch (Exception ex)
            {
                Logger.Error("Error getting files", ex);
                return Json(new { success = false, message = ex.Message });
            }
        }
    }

    public class ExternalRootCauseInput
    {
        public string AccessToken { get; set; }
        public string ImmediateCause { get; set; }
        public string UnderlyingCause { get; set; }
        public string CorrectiveAction { get; set; }
        public string PreventiveAction { get; set; }
    }

    public class ExternalMessageInput
    {
        public string AccessToken { get; set; }
        public string Message { get; set; }
    }

    public class ExternalDeleteMessageInput
    {
        public string AccessToken { get; set; }
        public string CommunicationId { get; set; }
    }
}
