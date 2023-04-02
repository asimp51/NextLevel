using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.RiskCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MOC;
using GRC.MOC.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_RiskCategories)]
    public class RiskCategoriesController : GRCControllerBase
    {
        private readonly IRiskCategoriesAppService _riskCategoriesAppService;

        public RiskCategoriesController(IRiskCategoriesAppService riskCategoriesAppService)
        {
            _riskCategoriesAppService = riskCategoriesAppService;

        }

        public ActionResult Index()
        {
            var model = new RiskCategoriesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_RiskCategories_Create, AppPermissions.Pages_RiskCategories_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetRiskCategoryForEditOutput getRiskCategoryForEditOutput;

            if (id.HasValue)
            {
                getRiskCategoryForEditOutput = await _riskCategoriesAppService.GetRiskCategoryForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getRiskCategoryForEditOutput = new GetRiskCategoryForEditOutput
                {
                    RiskCategory = new CreateOrEditRiskCategoryDto()
                };
            }

            var viewModel = new CreateOrEditRiskCategoryModalViewModel()
            {
                RiskCategory = getRiskCategoryForEditOutput.RiskCategory,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewRiskCategoryModal(int id)
        {
            var getRiskCategoryForViewDto = await _riskCategoriesAppService.GetRiskCategoryForView(id);

            var model = new RiskCategoryViewModel()
            {
                RiskCategory = getRiskCategoryForViewDto.RiskCategory
            };

            return PartialView("_ViewRiskCategoryModal", model);
        }

    }
}