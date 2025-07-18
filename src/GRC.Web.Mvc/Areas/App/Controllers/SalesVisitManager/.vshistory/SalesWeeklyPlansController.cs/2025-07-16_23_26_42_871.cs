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
    public class SalesWeeklyPlansController : GRCControllerBase
    {
        private readonly ISalesWeeklyPlansAppService _salesWeeklyPlansAppService;
        private readonly ISalesCompaniesAppService _salesCompaniesAppService;
        private readonly ISalesAreasAppService _salesAreasAppService;
        private readonly ISalesCompanyTypesAppService _salesCompanyTypesAppService;

        public SalesWeeklyPlansController(
            ISalesWeeklyPlansAppService salesWeeklyPlansAppService,
            ISalesCompaniesAppService salesCompaniesAppService,
            ISalesAreasAppService salesAreasAppService,
            ISalesCompanyTypesAppService salesCompanyTypesAppService)
        {
            _salesWeeklyPlansAppService = salesWeeklyPlansAppService;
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
            var model = new CreateOrEditSalesWeeklyPlanModalViewModel();
            
            if (id.HasValue)
            {
                model.SalesWeeklyPlan = await _salesWeeklyPlansAppService.GetSalesWeeklyPlan(id.Value);
            }
            else
            {
                model.SalesWeeklyPlan = new SalesWeeklyPlanDto
                {
                    WeekStartDate = System.DateTime.Now.Date,
                    WeekEndDate = System.DateTime.Now.Date.AddDays(6),
                    DailyVisitTarget = 3,
                    NewVisitRatio = 60,
                    OptimizeRoute = true,
                    Status = "Draft"
                };
            }

            model.SalesCompanies = await _salesCompaniesAppService.GetSalesCompaniesLookup();
            model.SalesAreas = await _salesAreasAppService.GetSalesAreasLookup();
            model.SalesCompanyTypes = await _salesCompanyTypesAppService.GetSalesCompanyTypesLookup();

            return PartialView("_CreateOrEditModal", model);
        }

        public async Task<IActionResult> GeneratePlanModal()
        {
            var model = new GenerateWeeklyPlanModalViewModel();
            
            model.SalesAreas = await _salesAreasAppService.GetSalesAreasLookup();
            model.SalesCompanyTypes = await _salesCompanyTypesAppService.GetSalesCompanyTypesLookup();
            
            model.Input = new GenerateWeeklyPlanInput
            {
                WeekStartDate = System.DateTime.Now.Date,
                DailyVisitTarget = 3,
                NewVisitRatio = 60,
                OptimizeRoute = true
            };

            return PartialView("_GeneratePlanModal", model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrEdit(SalesWeeklyPlanDto input)
        {
            if (input.Id == 0)
            {
                await _salesWeeklyPlansAppService.CreateSalesWeeklyPlan(input);
            }
            else
            {
                await _salesWeeklyPlansAppService.UpdateSalesWeeklyPlan(input);
            }

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> GeneratePlan(GenerateWeeklyPlanInput input)
        {
            var result = await _salesWeeklyPlansAppService.GenerateWeeklyPlan(input);
            return Json(new { success = true, data = result });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _salesWeeklyPlansAppService.DeleteSalesWeeklyPlan(id);
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> GetSalesWeeklyPlans(PagedAndSortedResultRequestDto input)
        {
            var result = await _salesWeeklyPlansAppService.GetSalesWeeklyPlans(input);
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetCurrentWeekPlan()
        {
            var result = await _salesWeeklyPlansAppService.GetCurrentWeekPlan();
            return Json(result);
        }

        public async Task<IActionResult> ViewModal(int id)
        {
            var model = await _salesWeeklyPlansAppService.GetSalesWeeklyPlan(id);
            return PartialView("_ViewModal", model);
        }
    }

    public class CreateOrEditSalesWeeklyPlanModalViewModel
    {
        public SalesWeeklyPlanDto SalesWeeklyPlan { get; set; }
        public ListResultDto<SalesCompanyDto> SalesCompanies { get; set; }
        public ListResultDto<SalesAreaDto> SalesAreas { get; set; }
        public ListResultDto<SalesCompanyTypeDto> SalesCompanyTypes { get; set; }
    }

    public class GenerateWeeklyPlanModalViewModel
    {
        public GenerateWeeklyPlanInput Input { get; set; }
        public ListResultDto<SalesAreaDto> SalesAreas { get; set; }
        public ListResultDto<SalesCompanyTypeDto> SalesCompanyTypes { get; set; }
    }
}