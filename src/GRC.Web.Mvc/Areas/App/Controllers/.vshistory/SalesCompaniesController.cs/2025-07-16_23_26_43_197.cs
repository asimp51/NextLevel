using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dto;
using GRC.Web.Controllers;

namespace GRC.Web.Areas.App.Controllers.SalesVisitManager
{
    [Area("App")]
    [AbpMvcAuthorize]
    public class SalesCompaniesController : GRCControllerBase
    {
        private readonly ISalesCompaniesAppService _salesCompaniesAppService;
        private readonly ISalesAreasAppService _salesAreasAppService;
        private readonly ISalesCompanyTypesAppService _salesCompanyTypesAppService;

        public SalesCompaniesController(
            ISalesCompaniesAppService salesCompaniesAppService,
            ISalesAreasAppService salesAreasAppService,
            ISalesCompanyTypesAppService salesCompanyTypesAppService)
        {
            _salesCompaniesAppService = salesCompaniesAppService;
            _salesAreasAppService = salesAreasAppService;
            _salesCompanyTypesAppService = salesCompanyTypesAppService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> CreateOrEditModal(int? id)
        {
            var model = new CreateOrEditSalesCompanyModalViewModel();
            
            if (id.HasValue)
            {
                model.SalesCompany = await _salesCompaniesAppService.GetSalesCompany(id.Value);
            }
            else
            {
                model.SalesCompany = new SalesCompanyDto();
            }

            model.SalesAreas = await _salesAreasAppService.GetSalesAreasLookup();
            model.SalesCompanyTypes = await _salesCompanyTypesAppService.GetSalesCompanyTypesLookup();

            return PartialView("_CreateOrEditModal", model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrEdit(SalesCompanyDto input)
        {
            if (input.Id == 0)
            {
                await _salesCompaniesAppService.CreateSalesCompany(input);
            }
            else
            {
                await _salesCompaniesAppService.UpdateSalesCompany(input);
            }

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _salesCompaniesAppService.DeleteSalesCompany(id);
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> GetSalesCompanies(PagedAndSortedResultRequestDto input)
        {
            var result = await _salesCompaniesAppService.GetSalesCompanies(input);
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetSalesCompaniesLookup()
        {
            var result = await _salesCompaniesAppService.GetSalesCompaniesLookup();
            return Json(result);
        }

        public async Task<IActionResult> ViewModal(int id)
        {
            var model = await _salesCompaniesAppService.GetSalesCompany(id);
            return PartialView("_ViewModal", model);
        }
    }

    public class CreateOrEditSalesCompanyModalViewModel
    {
        public SalesCompanyDto SalesCompany { get; set; }
        public ListResultDto<SalesAreaDto> SalesAreas { get; set; }
        public ListResultDto<SalesCompanyTypeDto> SalesCompanyTypes { get; set; }
    }
}