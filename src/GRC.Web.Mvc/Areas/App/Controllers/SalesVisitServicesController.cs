using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.SalesVisitServices;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_SalesVisitServices)]
    public class SalesVisitServicesController : GRCControllerBase
    {
        private readonly ISalesVisitServicesAppService _salesVisitServicesAppService;

        public SalesVisitServicesController(ISalesVisitServicesAppService salesVisitServicesAppService)
        {
            _salesVisitServicesAppService = salesVisitServicesAppService;

        }

        public ActionResult Index()
        {
            var model = new SalesVisitServicesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_SalesVisitServices_Create, AppPermissions.Pages_SalesVisitServices_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetSalesVisitServiceForEditOutput getSalesVisitServiceForEditOutput;

            if (id.HasValue)
            {
                getSalesVisitServiceForEditOutput = await _salesVisitServicesAppService.GetSalesVisitServiceForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getSalesVisitServiceForEditOutput = new GetSalesVisitServiceForEditOutput
                {
                    SalesVisitService = new CreateOrEditSalesVisitServiceDto()
                };
            }

            var viewModel = new CreateOrEditSalesVisitServiceModalViewModel()
            {
                SalesVisitService = getSalesVisitServiceForEditOutput.SalesVisitService,
                SalesVisitNotes = getSalesVisitServiceForEditOutput.SalesVisitNotes,
                SalesServiceName = getSalesVisitServiceForEditOutput.SalesServiceName,
                SalesVisitServiceSalesVisitList = await _salesVisitServicesAppService.GetAllSalesVisitForTableDropdown(),
                SalesVisitServiceSalesServiceList = await _salesVisitServicesAppService.GetAllSalesServiceForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}