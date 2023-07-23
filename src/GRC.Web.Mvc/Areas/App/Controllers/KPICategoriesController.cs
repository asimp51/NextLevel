using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.KPICategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.KPIManagement;
using GRC.KPIManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_KPICategories)]
    public class KPICategoriesController : GRCControllerBase
    {
        private readonly IKPICategoriesAppService _kpiCategoriesAppService;

        public KPICategoriesController(IKPICategoriesAppService kpiCategoriesAppService)
        {
            _kpiCategoriesAppService = kpiCategoriesAppService;

        }

        public ActionResult Index()
        {
            var model = new KPICategoriesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_KPICategories_Create, AppPermissions.Pages_KPICategories_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetKPICategoryForEditOutput getKPICategoryForEditOutput;

            if (id.HasValue)
            {
                getKPICategoryForEditOutput = await _kpiCategoriesAppService.GetKPICategoryForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getKPICategoryForEditOutput = new GetKPICategoryForEditOutput
                {
                    KPICategory = new CreateOrEditKPICategoryDto()
                };
            }

            var viewModel = new CreateOrEditKPICategoryModalViewModel()
            {
                KPICategory = getKPICategoryForEditOutput.KPICategory,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewKPICategoryModal(int id)
        {
            var getKPICategoryForViewDto = await _kpiCategoriesAppService.GetKPICategoryForView(id);

            var model = new KPICategoryViewModel()
            {
                KPICategory = getKPICategoryForViewDto.KPICategory
            };

            return PartialView("_ViewKPICategoryModal", model);
        }

    }
}