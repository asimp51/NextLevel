using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using GRC.Web.Controllers;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dto;

namespace GRC.Web.Areas.App.Controllers.SalesVisitManager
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
                model.SalesService = await _salesServicesAppService.GetSalesService(id.Value);
            }
            else
            {
                model.SalesService = new SalesServiceDto
                {
                    IsActive = true
                };
            }

            return PartialView("_CreateOrEditModal", model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrEdit(SalesServiceDto input)
        {
            if (input.Id == 0)
            {
                await _salesServicesAppService.CreateSalesService(input);
            }
            else
            {
                await _salesServicesAppService.UpdateSalesService(input);
            }

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _salesServicesAppService.DeleteSalesService(id);
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> GetSalesServices(PagedAndSortedResultRequestDto input)
        {
            var result = await _salesServicesAppService.GetSalesServices(input);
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
        public SalesServiceDto SalesService { get; set; }
    }
}