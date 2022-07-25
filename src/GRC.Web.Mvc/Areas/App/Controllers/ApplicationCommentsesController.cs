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