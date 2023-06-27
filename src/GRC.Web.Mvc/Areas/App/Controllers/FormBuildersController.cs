using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.FormBuilders;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.DocumentControl;
using GRC.DocumentControl.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_FormBuilders)]
    public class FormBuildersController : GRCControllerBase
    {
        private readonly IFormBuildersAppService _formBuildersAppService;

        public FormBuildersController(IFormBuildersAppService formBuildersAppService)
        {
            _formBuildersAppService = formBuildersAppService;

        }

        public ActionResult Index()
        {
            var model = new FormBuildersViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_FormBuilders_Create, AppPermissions.Pages_FormBuilders_Edit)]
        public async Task<ActionResult> CreateOrEdit(int? id)
        {
            GetFormBuilderForEditOutput getFormBuilderForEditOutput;

            if (id.HasValue)
            {
                getFormBuilderForEditOutput = await _formBuildersAppService.GetFormBuilderForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getFormBuilderForEditOutput = new GetFormBuilderForEditOutput
                {
                    FormBuilder = new CreateOrEditFormBuilderDto()
                };
            }

            var viewModel = new CreateOrEditFormBuilderViewModel()
            {
                FormBuilder = getFormBuilderForEditOutput.FormBuilder,
                OrganizationUnitDisplayName = getFormBuilderForEditOutput.OrganizationUnitDisplayName,
                FormBuilderOrganizationUnitList = await _formBuildersAppService.GetAllOrganizationUnitForTableDropdown(),
            };

            return View(viewModel);
        }

        public async Task<ActionResult> ViewFormBuilder(int id)
        {
            var getFormBuilderForViewDto = await _formBuildersAppService.GetFormBuilderForView(id);

            var model = new FormBuilderViewModel()
            {
                FormBuilder = getFormBuilderForViewDto.FormBuilder
                ,
                OrganizationUnitDisplayName = getFormBuilderForViewDto.OrganizationUnitDisplayName

            };

            return View(model);
        }
		public async Task<PartialViewResult> ViewformBuilderModal(int id)
		{
			var getFormBuilderForViewDto = await _formBuildersAppService.GetFormBuilderForView(id);

			var model = new FormBuilderViewModel()
			{
				FormBuilder = getFormBuilderForViewDto.FormBuilder
				,
				OrganizationUnitDisplayName = getFormBuilderForViewDto.OrganizationUnitDisplayName
            };

            return PartialView("_ViewformBuilderModal", model);
        }

		public async Task<PartialViewResult> FillformBuilderModal(int id)
		{
			var getFormBuilderForViewDto = await _formBuildersAppService.GetFormBuilderForView(id);

			var model = new FormBuilderViewModel()
			{
				FormBuilder = getFormBuilderForViewDto.FormBuilder
				,
				OrganizationUnitDisplayName = getFormBuilderForViewDto.OrganizationUnitDisplayName
			};

			return PartialView("_FillformBuilderModal", model);
		}

        public async Task<PartialViewResult> GetFilledForm(int id)
        {

            ViewBag.FormBuilderId = id;
            return PartialView("_GetFilledForm");
        }

    }
}