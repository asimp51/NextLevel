using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.SalesServices;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_SalesServices)]
    public class SalesServicesController : GRCControllerBase
    {
        private readonly ISalesServicesAppService _salesServicesAppService;

        public SalesServicesController(ISalesServicesAppService salesServicesAppService)
        {
            _salesServicesAppService = salesServicesAppService;

        }

        public ActionResult Index()
        {
            var model = new SalesServicesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_SalesServices_Create, AppPermissions.Pages_SalesServices_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetSalesServiceForEditOutput getSalesServiceForEditOutput;

            if (id.HasValue)
            {
                getSalesServiceForEditOutput = await _salesServicesAppService.GetSalesServiceForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getSalesServiceForEditOutput = new GetSalesServiceForEditOutput
                {
                    SalesService = new CreateOrEditSalesServiceDto()
                };
            }

            var viewModel = new CreateOrEditSalesServiceModalViewModel()
            {
                SalesService = getSalesServiceForEditOutput.SalesService,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}