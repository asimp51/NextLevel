using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.MOCSubCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MOC;
using GRC.MOC.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_MOCSubCategories)]
    public class MOCSubCategoriesController : GRCControllerBase
    {
        private readonly IMOCSubCategoriesAppService _mocSubCategoriesAppService;

        public MOCSubCategoriesController(IMOCSubCategoriesAppService mocSubCategoriesAppService)
        {
            _mocSubCategoriesAppService = mocSubCategoriesAppService;

        }

        public ActionResult Index()
        {
            var model = new MOCSubCategoriesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_MOCSubCategories_Create, AppPermissions.Pages_MOCSubCategories_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetMOCSubCategoryForEditOutput getMOCSubCategoryForEditOutput;

            if (id.HasValue)
            {
                getMOCSubCategoryForEditOutput = await _mocSubCategoriesAppService.GetMOCSubCategoryForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getMOCSubCategoryForEditOutput = new GetMOCSubCategoryForEditOutput
                {
                    MOCSubCategory = new CreateOrEditMOCSubCategoryDto()
                };
            }

            var viewModel = new CreateOrEditMOCSubCategoryModalViewModel()
            {
                MOCSubCategory = getMOCSubCategoryForEditOutput.MOCSubCategory,
                MOCCategoryTitle = getMOCSubCategoryForEditOutput.MOCCategoryTitle,
                MOCSubCategoryMOCCategoryList = await _mocSubCategoriesAppService.GetAllMOCCategoryForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}