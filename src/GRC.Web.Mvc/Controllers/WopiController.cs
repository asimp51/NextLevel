using System;
using System.IO;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.WorkManagement;
using GRC.Wopi.Dtos;
using Microsoft.AspNetCore.Authorization;
using Abp.Authorization;

namespace GRC.Web.Controllers
{
    /// <summary>
    /// WOPI Controller for ONLYOFFICE Document Server integration
    /// Implements WOPI protocol endpoints: CheckFileInfo, GetFile, PutFile
    /// </summary>
    [Route("wopi")]
    public class WopiController : GRCControllerBase
    {
        private readonly IProjectFilesAppService _projectFilesAppService;

        public WopiController(IProjectFilesAppService projectFilesAppService)
        {
            _projectFilesAppService = projectFilesAppService;
        }

        #region WOPI Protocol Endpoints

        /// <summary>
        /// WOPI CheckFileInfo - Returns file metadata
        /// GET /wopi/files/{fileId}
        /// </summary>
        [HttpGet("files/{fileId}")]
        [AbpAuthorize]
        public async Task<IActionResult> CheckFileInfo(int fileId)
        {
            try
            {
                var fileInfo = await _projectFilesAppService.GetWopiFileInfoAsync(fileId);
                return Json(fileInfo);
            }
            catch (Exception ex)
            {
                Logger.Error($"WOPI CheckFileInfo error for file {fileId}: {ex.Message}", ex);
                return NotFound();
            }
        }

        /// <summary>
        /// WOPI GetFile - Returns file content
        /// GET /wopi/files/{fileId}/contents
        /// </summary>
        [HttpGet("files/{fileId}/contents")]
        [AbpAuthorize]
        public async Task<IActionResult> GetFile(int fileId)
        {
            try
            {
                var content = await _projectFilesAppService.GetWopiFileContentAsync(fileId);
                return File(content, "application/octet-stream");
            }
            catch (Exception ex)
            {
                Logger.Error($"WOPI GetFile error for file {fileId}: {ex.Message}", ex);
                return NotFound();
            }
        }

        /// <summary>
        /// WOPI PutFile - Updates file content
        /// POST /wopi/files/{fileId}/contents
        /// </summary>
        [HttpPost("files/{fileId}/contents")]
        [AbpAuthorize]
        public async Task<IActionResult> PutFile(int fileId)
        {
            try
            {
                using (var ms = new MemoryStream())
                {
                    await Request.Body.CopyToAsync(ms);
                    var content = ms.ToArray();

                    await _projectFilesAppService.UpdateWopiFileContentAsync(fileId, content);
                }

                return Json(new { });
            }
            catch (Exception ex)
            {
                Logger.Error($"WOPI PutFile error for file {fileId}: {ex.Message}", ex);
                return StatusCode(500);
            }
        }

        #endregion

        #region ONLYOFFICE Specific Endpoints

        /// <summary>
        /// ONLYOFFICE callback endpoint - Called when document is saved
        /// POST /wopi/callback/{fileId}
        /// </summary>
        [HttpPost("callback/{fileId}")]
        [AllowAnonymous] // ONLYOFFICE server calls this endpoint
        public async Task<IActionResult> OnlyOfficeCallback(int fileId, [FromBody] OnlyOfficeCallbackDto callback)
        {
            try
            {
                Logger.Info($"ONLYOFFICE callback received for file {fileId}, status: {callback?.Status}");

                var result = await _projectFilesAppService.HandleOnlyOfficeCallbackAsync(fileId, callback);
                return Json(result);
            }
            catch (Exception ex)
            {
                Logger.Error($"ONLYOFFICE callback error for file {fileId}: {ex.Message}", ex);
                return Json(new OnlyOfficeCallbackResponseDto { Error = 1 });
            }
        }

        /// <summary>
        /// Get editor configuration for ONLYOFFICE
        /// GET /wopi/editor-config/{fileId}
        /// </summary>
        [HttpGet("editor-config/{fileId}")]
        [AbpAuthorize]
        public async Task<IActionResult> GetEditorConfig(int fileId)
        {
            try
            {
                var config = await _projectFilesAppService.GetOnlyOfficeEditorConfigAsync(fileId);
                return Json(config);
            }
            catch (Exception ex)
            {
                Logger.Error($"Get editor config error for file {fileId}: {ex.Message}", ex);
                return NotFound();
            }
        }

        /// <summary>
        /// Download file for ONLYOFFICE (public URL for document server)
        /// GET /wopi/download/{fileId}
        /// </summary>
        [HttpGet("download/{fileId}")]
        [AllowAnonymous] // ONLYOFFICE server needs to download the file
        public async Task<IActionResult> DownloadForEditor(int fileId, [FromQuery] string token)
        {
            try
            {
                // TODO: Validate token for security
                // For now, we'll rely on the document key validation

                var content = await _projectFilesAppService.GetWopiFileContentAsync(fileId);
                var fileInfo = await _projectFilesAppService.GetWopiFileInfoAsync(fileId);

                return File(content, "application/octet-stream", fileInfo.BaseFileName);
            }
            catch (Exception ex)
            {
                Logger.Error($"Download for editor error for file {fileId}: {ex.Message}", ex);
                return NotFound();
            }
        }

        #endregion
    }
}
