using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.FormFiles;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.DocumentControl;
using GRC.DocumentControl.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_FormFiles)]
    public class FormFilesController : GRCControllerBase
    {
        private readonly IFormFilesAppService _formFilesAppService;

        public FormFilesController(IFormFilesAppService formFilesAppService)
        {
            _formFilesAppService = formFilesAppService;

        }

        public ActionResult Index()
        {
            var model = new FormFilesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_FormFiles_Create, AppPermissions.Pages_FormFiles_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetFormFileForEditOutput getFormFileForEditOutput;

            if (id.HasValue)
            {
                getFormFileForEditOutput = await _formFilesAppService.GetFormFileForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getFormFileForEditOutput = new GetFormFileForEditOutput
                {
                    FormFile = new CreateOrEditFormFileDto()
                };
            }

            var viewModel = new CreateOrEditFormFileModalViewModel()
            {
                FormFile = getFormFileForEditOutput.FormFile,
                FormEntryFormName = getFormFileForEditOutput.FormEntryFormName,
                FormFileFormEntryList = await _formFilesAppService.GetAllFormEntryForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewFormFileModal(int id)
        {
            var getFormFileForViewDto = await _formFilesAppService.GetFormFileForView(id);

            var model = new FormFileViewModel()
            {
                FormFile = getFormFileForViewDto.FormFile
                ,
                FormEntryFormName = getFormFileForViewDto.FormEntryFormName

            };

            return PartialView("_ViewFormFileModal", model);
        }

    }
}