using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.SalesCompanyTypes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_SalesCompanyTypes)]
    public class SalesCompanyTypesController : GRCControllerBase
    {
        private readonly ISalesCompanyTypesAppService _salesCompanyTypesAppService;

        public SalesCompanyTypesController(ISalesCompanyTypesAppService salesCompanyTypesAppService)
        {
            _salesCompanyTypesAppService = salesCompanyTypesAppService;

        }

        public ActionResult Index()
        {
            var model = new SalesCompanyTypesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_SalesCompanyTypes_Create, AppPermissions.Pages_SalesCompanyTypes_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetSalesCompanyTypeForEditOutput getSalesCompanyTypeForEditOutput;

            if (id.HasValue)
            {
                getSalesCompanyTypeForEditOutput = await _salesCompanyTypesAppService.GetSalesCompanyTypeForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getSalesCompanyTypeForEditOutput = new GetSalesCompanyTypeForEditOutput
                {
                    SalesCompanyType = new CreateOrEditSalesCompanyTypeDto()
                };
            }

            var viewModel = new CreateOrEditSalesCompanyTypeModalViewModel()
            {
                SalesCompanyType = getSalesCompanyTypeForEditOutput.SalesCompanyType,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}