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
                var area = await _salesAreasAppService.GetSalesAreaForEdit(new EntityDto(id.Value));
                model.SalesArea = new CreateOrEditSalesAreaDto
                {
                    Id = area.Id,
                    Name = area.Name,
                    Description = area.Description,
                    IsActive = area.IsActive
                };
            }
            else
            {
                model.SalesArea = new CreateOrEditSalesAreaDto
                {
                    IsActive = true
                };
            }

            return PartialView("_CreateOrEditModal", model);
        }

        public async Task<IActionResult> ViewModal(int id)
        {
            var area = await _salesAreasAppService.GetSalesAreaForView(id);
            return PartialView("_ViewModal", area);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrEdit(CreateOrEditSalesAreaDto input)
        {
            await _salesAreasAppService.CreateOrEdit(input);
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _salesAreasAppService.Delete(new EntityDto(id));
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> GetSalesAreas(GetAllSalesAreasInput input)
        {
            var result = await _salesAreasAppService.GetAll(input);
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
        public CreateOrEditSalesAreaDto SalesArea { get; set; }
    }
}