using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ApplicationCommentses;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Common;
using GRC.Common.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using Abp.UI;
using System.Linq;
using Abp.IO.Extensions;
using Abp.Web.Models;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class ApplicationCommentsesController : GRCControllerBase
    {
        private readonly IApplicationCommentsesAppService _applicationCommentsesAppService;

        public ApplicationCommentsesController(IApplicationCommentsesAppService applicationCommentsesAppService)
        {
            _applicationCommentsesAppService = applicationCommentsesAppService;
        }

        [HttpPost]
        [AbpMvcAuthorize]
        public async Task<JsonResult> UploadFile(ApplicationCommentsDto input)
        {
            

            try
            {
                var file = Request.Form.Files.First();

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
                }

                var applicationComments = new CreateOrEditApplicationCommentsDto
                {
                MasterRecordId=input.MasterRecordId,
                ModuleId=input.ModuleId,
                Bytes= fileBytes,
                Comment=input.Comment,
                ContentType=file.ContentType,
                FileExtension= Path.GetExtension(file.FileName),
                FileName = file.FileName,
                FileSize = file.Length,
               
                };
               
                    await _applicationCommentsesAppService.CreateOrEdit(applicationComments);

                return Json(true);

            }
            catch (UserFriendlyException ex)
            {
                return Json(new AjaxResponse(new ErrorInfo(ex.Message)));
            }
        }
        public ActionResult Index()
        {
            var model = new ApplicationCommentsesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_ApplicationCommentses_Create, AppPermissions.Pages_ApplicationCommentses_Edit)]
        public async Task<ActionResult> CreateOrEdit(int? id)
        {
            GetApplicationCommentsForEditOutput getApplicationCommentsForEditOutput;

            if (id.HasValue)
            {
                getApplicationCommentsForEditOutput = await _applicationCommentsesAppService.GetApplicationCommentsForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getApplicationCommentsForEditOutput = new GetApplicationCommentsForEditOutput
                {
                    ApplicationComments = new CreateOrEditApplicationCommentsDto()
                };
            }

            var viewModel = new CreateOrEditApplicationCommentsViewModel()
            {
                ApplicationComments = getApplicationCommentsForEditOutput.ApplicationComments,
                UserName = getApplicationCommentsForEditOutput.UserName,
                UserName2 = getApplicationCommentsForEditOutput.UserName2,
                ApplicationCommentsUserList = await _applicationCommentsesAppService.GetAllUserForTableDropdown(),
            };

            return View(viewModel);
        }


        public async Task<ActionResult> ViewApplicationComments(int id)
        {
            var getApplicationCommentsForViewDto = await _applicationCommentsesAppService.GetApplicationCommentsForView(id);

            var model = new ApplicationCommentsViewModel()
            {
                ApplicationComments = getApplicationCommentsForViewDto.ApplicationComments
                ,
                UserName = getApplicationCommentsForViewDto.UserName


            };

            return View(model);
        }



    }
}