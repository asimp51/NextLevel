using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.KPIDashboardFilters;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.KPIManagement;
using GRC.KPIManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_KPIDashboardFilters)]
    public class KPIDashboardFiltersController : GRCControllerBase
    {
        private readonly IKPIDashboardFiltersAppService _kpiDashboardFiltersAppService;

        public KPIDashboardFiltersController(IKPIDashboardFiltersAppService kpiDashboardFiltersAppService)
        {
            _kpiDashboardFiltersAppService = kpiDashboardFiltersAppService;

        }

        public ActionResult Index()
        {
            var model = new KPIDashboardFiltersViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_KPIDashboardFilters_Create, AppPermissions.Pages_KPIDashboardFilters_Edit)]
        //public async Task<PartialViewResult> CreateOrEditModal(int? id)
        //{
        //    GetKPIDashboardFilterForEditOutput getKPIDashboardFilterForEditOutput;

        //    if (id.HasValue)
        //    {
        //        getKPIDashboardFilterForEditOutput = await _kpiDashboardFiltersAppService.GetKPIDashboardFilterForEdit(new EntityDto { Id = (int)id });
        //    }
        //    else
        //    {
        //        getKPIDashboardFilterForEditOutput = new GetKPIDashboardFilterForEditOutput
        //        {
        //            KPIDashboardFilter = new CreateOrEditKPIDashboardFilterDto()
        //        };
        //        getKPIDashboardFilterForEditOutput.KPIDashboardFilter.FirstStartDate = DateTime.Now;
        //        getKPIDashboardFilterForEditOutput.KPIDashboardFilter.SecondStartDate = DateTime.Now;
        //        getKPIDashboardFilterForEditOutput.KPIDashboardFilter.FirstEndDate = DateTime.Now;
        //        getKPIDashboardFilterForEditOutput.KPIDashboardFilter.SecondEndDate = DateTime.Now;
        //    }

        //    var viewModel = new CreateOrEditKPIDashboardFilterModalViewModel()
        //    {
        //        KPIDashboardFilter = getKPIDashboardFilterForEditOutput.KPIDashboardFilter,

        //    };

        //    return PartialView("_CreateOrEditModal", viewModel);
        //}

        public async Task<PartialViewResult> ViewKPIDashboardFilterModal(int id)
        {
            var getKPIDashboardFilterForViewDto = await _kpiDashboardFiltersAppService.GetKPIDashboardFilterForView(id);

            var model = new KPIDashboardFilterViewModel()
            {
                KPIDashboardFilter = getKPIDashboardFilterForViewDto.KPIDashboardFilter
            };

            return PartialView("_ViewKPIDashboardFilterModal", model);
        }

    }
}