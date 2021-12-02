using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.HSESites;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE;
using GRC.HSE.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using GRC.Authorization.Users;
using Microsoft.Extensions.Hosting;
using GRC.MultiTenancy;
using Microsoft.AspNetCore.Http;
using Abp.Runtime.Session;
using System.IO;
using System.Linq;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_HSESites)]
    public class HSESitesController : GRCControllerBase
    {
        private readonly IHSESitesAppService _hseSitesAppService;
        private readonly UserManager _userManager;
        private readonly TenantManager _tenantManager;
        private readonly IHostEnvironment _env;

        public HSESitesController(TenantManager tenantManager, UserManager userManager, IHostEnvironment env,IHSESitesAppService hseSitesAppService)
        {
            _hseSitesAppService = hseSitesAppService;
            _env = env;
            _userManager = userManager;
            _tenantManager = tenantManager;
        }

        public ActionResult Index()
        {
            var model = new HSESitesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_HSESites_Create, AppPermissions.Pages_HSESites_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetHSESiteForEditOutput getHSESiteForEditOutput;

				if (id.HasValue){
					getHSESiteForEditOutput = await _hseSitesAppService.GetHSESiteForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getHSESiteForEditOutput = new GetHSESiteForEditOutput{
						HSESite = new CreateOrEditHSESiteDto()
					};
				}

				var viewModel = new CreateOrEditHSESiteModalViewModel()
				{
					HSESite = getHSESiteForEditOutput.HSESite,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}

        public async Task<ActionResult> AddFile(CreateOrEditHSESiteDto obj, IFormCollection Form)
        {


            ///////////////////   Non AjaxBased      /////////////////
            //var uniqueFileName = GetUniqueFileName(items.FileUpload.FileName);
            //var dir = Path.Combine(_env.ContentRootPath, "Images");
            //if (!Directory.Exists(dir))
            //{
            //    Directory.CreateDirectory(dir);
            //}
            //var filePath = Path.Combine(dir, uniqueFileName);
            //await items.FileUpload.CopyToAsync(new FileStream(filePath, FileMode.Create));

            ////////////////////// AjaxBased ///////////////////////////////
            var Username = _userManager.FindByIdAsync(AbpSession.GetUserId().ToString()).Result.FullName;

            string tenant = "Think ISO";

            if (AbpSession.TenantId != null)
            {
                tenant = _tenantManager.GetByIdAsync(AbpSession.GetTenantId()).Result.TenancyName;
            }

            string filePath = string.Empty;
            string DirPath = "/Clients/" + tenant + "/" + Username + "/Files/Sites";
            string DirPathWithFileName = string.Empty;
            string fileName = string.Empty;
            string fileNameWithExtension = string.Empty;
            string fileExt = string.Empty;
            var dir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant + "\\" + Username, "Files\\Sites");

         
                if (Request.Form.Files.Count > 0)
                {
                    var file = Request.Form.Files.First();
                var uniqueFileName = GetUniqueFileName(file.FileName);

                obj.FilePath = DirPath + uniqueFileName;
                DirPathWithFileName = Path.Combine(DirPath, uniqueFileName);
                obj.FileName = Path.GetFileName(DirPathWithFileName);
                obj.FileExtension = Path.GetExtension(DirPathWithFileName);
                obj.FileSize = (int)new System.IO.FileInfo(DirPathWithFileName).Length;
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                filePath = Path.Combine(dir, uniqueFileName);
                fileName = Path.GetFileNameWithoutExtension(file.FileName);
                fileExt = Path.GetExtension(file.FileName);
                await file.CopyToAsync(new FileStream(filePath, FileMode.Create));

            }

            
            await _hseSitesAppService.CreateOrEdit(obj);
            return Json(true);
        }


        public async Task<PartialViewResult> ViewHSESiteModal(int id)
        {
			var getHSESiteForViewDto = await _hseSitesAppService.GetHSESiteForView(id);

            var model = new HSESiteViewModel()
            {
                HSESite = getHSESiteForViewDto.HSESite
            };

            return PartialView("_ViewHSESiteModal", model);
        }
        private string GetUniqueFileName(string fileName)
        {
            fileName = Path.GetFileName(fileName);
            return Path.GetFileNameWithoutExtension(fileName)
                   + "_"
                   + Guid.NewGuid().ToString().Substring(0, 4)
                   + Path.GetExtension(fileName);
        }


    }
}