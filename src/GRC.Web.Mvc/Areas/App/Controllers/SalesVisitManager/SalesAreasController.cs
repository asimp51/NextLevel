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
    public class SalesAreasController : GRCControllerBase
    {
        private readonly ISalesAreasAppService _salesAreasAppService;

        public SalesAreasController(ISalesAreasAppService salesAreasAppService)
        {
            _salesAreasAppService = salesAreasAppService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> CreateOrEditModal(int? id)
        {
            var model = new CreateOrEditSalesAreaModalViewModel();
            
            if (id.HasValue)
            {
                model.SalesArea = await _salesAreasAppService.GetSalesArea(id.Value);
            }
            else
            {
                model.SalesArea = new SalesAreaDto();
            }

            return PartialView("_CreateOrEditModal", model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrEdit(SalesAreaDto input)
        {
            if (input.Id == 0)
            {
                await _salesAreasAppService.CreateSalesArea(input);
            }
            else
            {
                await _salesAreasAppService.UpdateSalesArea(input);
            }

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _salesAreasAppService.DeleteSalesArea(id);
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> GetSalesAreas(PagedAndSortedResultRequestDto input)
        {
            var result = await _salesAreasAppService.GetSalesAreas(input);
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetSalesAreasLookup()
        {
            var result = await _salesAreasAppService.GetSalesAreasLookup();
            return Json(result);
        }
    }

    public class CreateOrEditSalesAreaModalViewModel
    {
        public SalesAreaDto SalesArea { get; set; }
    }
}