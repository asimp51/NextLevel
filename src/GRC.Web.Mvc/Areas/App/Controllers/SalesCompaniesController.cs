using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.SalesCompanies;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_SalesCompanies)]
    public class SalesCompaniesController : GRCControllerBase
    {
        private readonly ISalesCompaniesAppService _salesCompaniesAppService;

        public SalesCompaniesController(ISalesCompaniesAppService salesCompaniesAppService)
        {
            _salesCompaniesAppService = salesCompaniesAppService;

        }

        public ActionResult Index()
        {
            var model = new SalesCompaniesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_SalesCompanies_Create, AppPermissions.Pages_SalesCompanies_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetSalesCompanyForEditOutput getSalesCompanyForEditOutput;

            if (id.HasValue)
            {
                getSalesCompanyForEditOutput = await _salesCompaniesAppService.GetSalesCompanyForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getSalesCompanyForEditOutput = new GetSalesCompanyForEditOutput
                {
                    SalesCompany = new CreateOrEditSalesCompanyDto()
                };
                getSalesCompanyForEditOutput.SalesCompany.LastVisitDate = DateTime.Now;
            }

            var viewModel = new CreateOrEditSalesCompanyModalViewModel()
            {
                SalesCompany = getSalesCompanyForEditOutput.SalesCompany,
                SalesAreaName = getSalesCompanyForEditOutput.SalesAreaName,
                SalesCompanyTypeName = getSalesCompanyForEditOutput.SalesCompanyTypeName,
                SalesCompanySalesAreaList = await _salesCompaniesAppService.GetAllSalesAreaForTableDropdown(),
                SalesCompanySalesCompanyTypeList = await _salesCompaniesAppService.GetAllSalesCompanyTypeForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}