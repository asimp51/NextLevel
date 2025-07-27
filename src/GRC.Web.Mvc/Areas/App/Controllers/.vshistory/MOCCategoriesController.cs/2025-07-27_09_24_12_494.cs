using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.MOCCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MOC;
using GRC.MOC.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_MOCCategories)]
    public class MOCCategoriesController : GRCControllerBase
    {
        private readonly IMOCCategoriesAppService _mocCategoriesAppService;

        public MOCCategoriesController(IMOCCategoriesAppService mocCategoriesAppService)
        {
            _mocCategoriesAppService = mocCategoriesAppService;

        }

        public ActionResult Index()
        {
            var model = new MOCCategoriesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_MOCCategories_Create, AppPermissions.Pages_MOCCategories_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetMOCCategoryForEditOutput getMOCCategoryForEditOutput;

            if (id.HasValue)
            {
                getMOCCategoryForEditOutput = await _mocCategoriesAppService.GetMOCCategoryForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getMOCCategoryForEditOutput = new GetMOCCategoryForEditOutput
                {
                    MOCCategory = new CreateOrEditMOCCategoryDto()
                };
            }

            var viewModel = new CreateOrEditMOCCategoryModalViewModel()
            {
                MOCCategory = getMOCCategoryForEditOutput.MOCCategory,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}