using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using GRC.Web.Controllers;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dto;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize]
    public class SalesServicesController : GRCControllerBase
    {
        private readonly ISalesServicesAppService _salesServicesAppService;

        public SalesServicesController(ISalesServicesAppService salesServicesAppService)
        {
            _salesServicesAppService = salesServicesAppService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> CreateOrEditModal(int? id)
        {
            var model = new CreateOrEditSalesServiceModalViewModel();
            
            if (id.HasValue)
            {
                var service = await _salesServicesAppService.GetSalesServiceForEdit(new EntityDto(id.Value));
                model.SalesService = new CreateOrEditSalesServiceDto
                {
                    Id = service.Id,
                    Name = service.Name,
                    Description = service.Description,
                    Category = service.Category,
                    IsActive = service.IsActive
                };
            }
            else
            {
                model.SalesService = new CreateOrEditSalesServiceDto
                {
                    IsActive = true
                };
            }

            return PartialView("_CreateOrEditModal", model);
        }

        public async Task<IActionResult> ViewModal(int id)
        {
            var service = await _salesServicesAppService.GetSalesServiceForView(id);
            return PartialView("_ViewModal", service);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrEdit(CreateOrEditSalesServiceDto input)
        {
            await _salesServicesAppService.CreateOrEdit(input);
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _salesServicesAppService.Delete(new EntityDto(id));
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> GetSalesServices(GetAllSalesServicesInput input)
        {
            var result = await _salesServicesAppService.GetAll(input);
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetSalesServicesLookup()
        {
            var result = await _salesServicesAppService.GetSalesServicesLookup();
            return Json(result);
        }
    }

    public class CreateOrEditSalesServiceModalViewModel
    {
        public CreateOrEditSalesServiceDto SalesService { get; set; }
    }
}