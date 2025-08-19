using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.SalesAreas;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_SalesAreas)]
    public class SalesAreasController : GRCControllerBase
    {
        private readonly ISalesAreasAppService _salesAreasAppService;

        public SalesAreasController(ISalesAreasAppService salesAreasAppService)
        {
            _salesAreasAppService = salesAreasAppService;

        }

        public ActionResult Index()
        {
            var model = new SalesAreasViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_SalesAreas_Create, AppPermissions.Pages_SalesAreas_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetSalesAreaForEditOutput getSalesAreaForEditOutput;

            if (id.HasValue)
            {
                getSalesAreaForEditOutput = await _salesAreasAppService.GetSalesAreaForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getSalesAreaForEditOutput = new GetSalesAreaForEditOutput
                {
                    SalesArea = new CreateOrEditSalesAreaDto()
                };
            }

            var viewModel = new CreateOrEditSalesAreaModalViewModel()
            {
                SalesArea = getSalesAreaForEditOutput.SalesArea,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}