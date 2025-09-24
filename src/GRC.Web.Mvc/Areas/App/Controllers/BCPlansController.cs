using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.BCPlans;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.BCM;
using GRC.BCM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.IO;
using GRC.MultiTenancy;
using Microsoft.Extensions.Hosting;
using GRC.WorkManagement;
using Microsoft.AspNetCore.Http;
using Abp.UI;
using Abp.Runtime.Security;
using Abp.Domain.Repositories;
using Abp.Runtime.Session;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_BCPlans)]
    public class BCPlansController : GRCControllerBase
    {
        private readonly IBCPlansAppService _bcPlansAppService;
        private readonly TenantManager _tenantManager;
        private readonly IHostEnvironment _env;
        private readonly IRepository<ProjectFile> _projectFileRepository;
        private readonly IRepository<Project> _projectRepository;

        public BCPlansController(IBCPlansAppService bcPlansAppService, TenantManager tenantManager, IHostEnvironment env, IRepository<ProjectFile> projectFileRepository, IRepository<Project> projectRepository)
        {
            _bcPlansAppService = bcPlansAppService;
            _tenantManager = tenantManager;
            _env = env;
            _projectFileRepository = projectFileRepository;
            _projectRepository = projectRepository;
        }

        public ActionResult Index()
        {
            var model = new BCPlansViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_BCPlans_Create, AppPermissions.Pages_BCPlans_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetBCPlanForEditOutput getBCPlanForEditOutput;

            if (id.HasValue)
            {
                getBCPlanForEditOutput = await _bcPlansAppService.GetBCPlanForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getBCPlanForEditOutput = new GetBCPlanForEditOutput
                {
                    BCPlan = new CreateOrEditBCPlanDto()
                };
            }

            var viewModel = new CreateOrEditBCPlanModalViewModel()
            {
                BCPlan = getBCPlanForEditOutput.BCPlan,
                TblTeamTeamName = getBCPlanForEditOutput.TblTeamTeamName,
                BCRevoveryStrategyTitle = getBCPlanForEditOutput.BCRevoveryStrategyTitle,
                BIProcessTitle = getBCPlanForEditOutput.BIProcessTitle,
                BCPlanTblTeamList = await _bcPlansAppService.GetAllTblTeamForTableDropdown(),
                BCPlanBCRevoveryStrategyList = await _bcPlansAppService.GetAllBCRevoveryStrategyForTableDropdown(),
                BCPlanBIProcessList = await _bcPlansAppService.GetAllBIProcessForTableDropdown(),
                BCPlanBIProcessGroupedList = await _bcPlansAppService.GetAllBIProcessGroupedForTableDropdown(),
                UserList = await _bcPlansAppService.UserListWithDepartment(),
                BCPlanVendorList = await _bcPlansAppService.GetAllVendorForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<IActionResult> ViewFile(int id)
        {
            var getBCPlanForEditOutput = await _bcPlansAppService.GetBCPlanForEdit(new EntityDto { Id = (int)id });
            
            if (string.IsNullOrEmpty(getBCPlanForEditOutput.BCPlan.FilePath))
            {
                return NotFound("File not found");
            }

            var filePath = Path.Combine(_env.ContentRootPath, getBCPlanForEditOutput.BCPlan.FilePath.TrimStart('/').Replace('/', '\\'));
            
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("File not found");
            }

            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            var contentType = GetContentType(getBCPlanForEditOutput.BCPlan.FileExtension);
            
            if (getBCPlanForEditOutput.BCPlan.FileExtension == ".docx" || getBCPlanForEditOutput.BCPlan.FileExtension == ".xlsx" || getBCPlanForEditOutput.BCPlan.FileExtension == ".pptx")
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
                string tempFilePath = Path.Combine(dir, (getBCPlanForEditOutput.BCPlan.FileName + getBCPlanForEditOutput.BCPlan.FileExtension));
                using var stream = System.IO.File.Create(tempFilePath);
                stream.Write(fileBytes, 0, fileBytes.Length);

                string url = "https://mynextlevel.online/Clients/" + $"{tenant}/{getBCPlanForEditOutput.BCPlan.FileName + getBCPlanForEditOutput.BCPlan.FileExtension}";
                return View(model: url);
            }
            else
            {
                return File(fileBytes, contentType);
            }
        }

        public async Task<IActionResult> DownloadFile(int id)
        {
            var getBCPlanForEditOutput = await _bcPlansAppService.GetBCPlanForEdit(new EntityDto { Id = (int)id });

            if (string.IsNullOrEmpty(getBCPlanForEditOutput.BCPlan.FilePath))
            {
                return NotFound("File not found");
            }

            var filePath = Path.Combine(_env.ContentRootPath, getBCPlanForEditOutput.BCPlan.FilePath.TrimStart('/').Replace('/', '\\'));
            
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("File not found");
            }

            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            var contentType = GetContentType(getBCPlanForEditOutput.BCPlan.FileExtension);

            return File(fileBytes, contentType, getBCPlanForEditOutput.BCPlan.FileName + getBCPlanForEditOutput.BCPlan.FileExtension);
        }

        private string GetContentType(string fileExtension)
        {
            return fileExtension?.ToLower() switch
            {
                ".pdf" => "application/pdf",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                _ => "application/octet-stream"
            };
        }

        public async Task<ActionResult> AddFile(CreateOrEditBCPlanDto obj)
        {
            var id = await _bcPlansAppService.CreateOrEdit(obj);

            if (Request.Form.Files.Count > 0)
            {
                foreach (var itm in Request.Form.Files)
                {
                    ProjectFile Pf = new ProjectFile();
                    var file = itm;

                    if (file == null)
                    {
                        throw new UserFriendlyException(L("File_Empty_Error"));
                    }

                    if (file.Length > 10000000) //10MB
                    {
                        throw new UserFriendlyException(L("File_SizeLimit_Error"));
                    }

                    var URL = await _bcPlansAppService.UploadDocument(file, "BCPlan/" + id);

                    Pf.FileExtension = Path.GetExtension(file.FileName);
                    Pf.FilePath = SimpleStringCipher.Instance.Encrypt(URL);
                    Pf.ContentType = file.ContentType;
                    Pf.FileName = Path.GetFileNameWithoutExtension(file.FileName);
                    Pf.DocumentName = Path.GetFileNameWithoutExtension(file.FileName);
                    Pf.FileSize = file.Length;
                    Pf.RecordId = (int)id;
                    Pf.ModuleId = 8; // BCM Module ID
                    Pf.Hierarchy = "BCPlan >";
                    Pf.ActiveFile = true;
                    Pf.CurrentFile = false;
                    Pf.RetentionType = 1;
                    Pf.ResolutionStatus = 4;

                    await _projectFileRepository.InsertAsync(Pf);
                }
            }

            return Json(new { success = true, message = "Files uploaded successfully", id = id });
        }

        [HttpPost]
        public async Task<JsonResult> GetTeamDetails(int[] teamIds)
        {
            try
            {
                var teamDetails = await _bcPlansAppService.GetTeamDetails(teamIds);
                return Json(new { success = true, data = teamDetails });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> GetVendorDetails(int[] vendorIds)
        {
            try
            {
                var vendorDetails = await _bcPlansAppService.GetVendorDetails(vendorIds);
                return Json(new { success = true, data = vendorDetails });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

    }
}