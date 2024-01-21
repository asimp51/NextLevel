using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.SkillsetCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.TrainingManagement;
using GRC.TrainingManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_SkillsetCategories)]
    public class SkillsetCategoriesController : GRCControllerBase
    {
        private readonly ISkillsetCategoriesAppService _skillsetCategoriesAppService;

        public SkillsetCategoriesController(ISkillsetCategoriesAppService skillsetCategoriesAppService)
        {
            _skillsetCategoriesAppService = skillsetCategoriesAppService;

        }

        public ActionResult Index()
        {
            var model = new SkillsetCategoriesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_SkillsetCategories_Create, AppPermissions.Pages_SkillsetCategories_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetSkillsetCategoryForEditOutput getSkillsetCategoryForEditOutput;

            if (id.HasValue)
            {
                getSkillsetCategoryForEditOutput = await _skillsetCategoriesAppService.GetSkillsetCategoryForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getSkillsetCategoryForEditOutput = new GetSkillsetCategoryForEditOutput
                {
                    SkillsetCategory = new CreateOrEditSkillsetCategoryDto()
                };
            }

            var viewModel = new CreateOrEditSkillsetCategoryModalViewModel()
            {
                SkillsetCategory = getSkillsetCategoryForEditOutput.SkillsetCategory,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewSkillsetCategoryModal(int id)
        {
            var getSkillsetCategoryForViewDto = await _skillsetCategoriesAppService.GetSkillsetCategoryForView(id);

            var model = new SkillsetCategoryViewModel()
            {
                SkillsetCategory = getSkillsetCategoryForViewDto.SkillsetCategory
            };

            return PartialView("_ViewSkillsetCategoryModal", model);
        }

    }
}