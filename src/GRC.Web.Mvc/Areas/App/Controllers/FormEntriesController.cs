using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.FormEntries;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.DocumentControl;
using GRC.DocumentControl.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_FormEntries)]
    public class FormEntriesController : GRCControllerBase
    {
        private readonly IFormEntriesAppService _formEntriesAppService;

        public FormEntriesController(IFormEntriesAppService formEntriesAppService)
        {
            _formEntriesAppService = formEntriesAppService;

        }

        public ActionResult Index()
        {
            var model = new FormEntriesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_FormEntries_Create, AppPermissions.Pages_FormEntries_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id,bool isView=false)
        {
            GetFormEntryForEditOutput getFormEntryForEditOutput;

            if (id.HasValue)
            {
                getFormEntryForEditOutput = await _formEntriesAppService.GetFormEntryForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getFormEntryForEditOutput = new GetFormEntryForEditOutput
                {
                    FormEntry = new CreateOrEditFormEntryDto()
                };
            }

            var viewModel = new CreateOrEditFormEntryModalViewModel()
            {
                FormEntry = getFormEntryForEditOutput.FormEntry,
                FormBuilderFormName = getFormEntryForEditOutput.FormBuilderFormName,
                FormEntryFormBuilderList = await _formEntriesAppService.GetAllFormBuilderForTableDropdown(),
                FormFileList = await _formEntriesAppService.GetAllFormFiles(id),
                IsView=isView
			};

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewFormEntryModal(int id)
        {
            var getFormEntryForViewDto = await _formEntriesAppService.GetFormEntryForView(id);

            var model = new FormEntryViewModel()
            {
                FormEntry = getFormEntryForViewDto.FormEntry
                ,
                FormBuilderFormName = getFormEntryForViewDto.FormBuilderFormName

            };

            return PartialView("_ViewFormEntryModal", model);
        }

    }
}