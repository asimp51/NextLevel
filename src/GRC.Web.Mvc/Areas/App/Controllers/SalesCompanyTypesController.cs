using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dto;
using GRC.Web.Controllers;

namespace GRC.Web.Areas.App.Controllers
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
                var companyType = await _salesCompanyTypesAppService.GetSalesCompanyTypeForEdit(new EntityDto(id.Value));
                model.SalesCompanyType = new CreateOrEditSalesCompanyTypeDto
                {
                    Id = companyType.Id,
                    Name = companyType.Name,
                    Description = companyType.Description,
                    IsActive = companyType.IsActive
                };
            }
            else
            {
                model.SalesCompanyType = new CreateOrEditSalesCompanyTypeDto
                {
                    IsActive = true
                };
            }

            return PartialView("_CreateOrEditModal", model);
        }

        public async Task<IActionResult> ViewModal(int id)
        {
            var companyType = await _salesCompanyTypesAppService.GetSalesCompanyTypeForView(id);
            return PartialView("_ViewModal", companyType);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrEdit(CreateOrEditSalesCompanyTypeDto input)
        {
            await _salesCompanyTypesAppService.CreateOrEdit(input);
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _salesCompanyTypesAppService.Delete(new EntityDto(id));
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> GetSalesCompanyTypes(GetAllSalesCompanyTypesInput input)
        {
            var result = await _salesCompanyTypesAppService.GetAll(input);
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
        public CreateOrEditSalesCompanyTypeDto SalesCompanyType { get; set; }
    }
}