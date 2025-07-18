using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using GRC.Controllers;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dto;
using GRC.Web.Controllers;

namespace GRC.Web.Areas.App.Controllers.SalesVisitManager
{
    [Area("App")]
    [AbpMvcAuthorize]
    public class SalesCompanyTypesController : GRCControllerBase
    {
        private readonly ISalesCompanyTypesAppService _salesCompanyTypesAppService;

        public SalesCompanyTypesController(ISalesCompanyTypesAppService salesCompanyTypesAppService)
        {
            _salesCompanyTypesAppService = salesCompanyTypesAppService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> CreateOrEditModal(int? id)
        {
            var model = new CreateOrEditSalesCompanyTypeModalViewModel();
            
            if (id.HasValue)
            {
                model.SalesCompanyType = await _salesCompanyTypesAppService.GetSalesCompanyType(id.Value);
            }
            else
            {
                model.SalesCompanyType = new SalesCompanyTypeDto
                {
                    IsActive = true
                };
            }

            return PartialView("_CreateOrEditModal", model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrEdit(SalesCompanyTypeDto input)
        {
            if (input.Id == 0)
            {
                await _salesCompanyTypesAppService.CreateSalesCompanyType(input);
            }
            else
            {
                await _salesCompanyTypesAppService.UpdateSalesCompanyType(input);
            }

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _salesCompanyTypesAppService.DeleteSalesCompanyType(id);
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> GetSalesCompanyTypes(PagedAndSortedResultRequestDto input)
        {
            var result = await _salesCompanyTypesAppService.GetSalesCompanyTypes(input);
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetSalesCompanyTypesLookup()
        {
            var result = await _salesCompanyTypesAppService.GetSalesCompanyTypesLookup();
            return Json(result);
        }
    }

    public class CreateOrEditSalesCompanyTypeModalViewModel
    {
        public SalesCompanyTypeDto SalesCompanyType { get; set; }
    }
}