using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Abp.AspNetCore.Mvc.Authorization;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dto;
using GRC.Web.Controllers;

namespace GRC.Web.Areas.App.Controllers.SalesVisitManager
{
    [Area("App")]
    [AbpMvcAuthorize]
    public class SalesDashboardController : GRCControllerBase
    {
        private readonly ISalesDashboardAppService _salesDashboardAppService;
        private readonly ISalesTeamsAppService _salesTeamsAppService;

        public SalesDashboardController(
            ISalesDashboardAppService salesDashboardAppService,
            ISalesTeamsAppService salesTeamsAppService)
        {
            _salesDashboardAppService = salesDashboardAppService;
            _salesTeamsAppService = salesTeamsAppService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ManagerView()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetSalesDashboard(DateTime? fromDate = null, DateTime? toDate = null)
        {
            var result = await _salesDashboardAppService.GetSalesDashboard(fromDate, toDate);
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetManagerDashboard(int? teamId = null, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var result = await _salesDashboardAppService.GetManagerDashboard(teamId, fromDate, toDate);
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetTeamsLookup()
        {
            var result = await _salesTeamsAppService.GetSalesTeamsLookup();
            return Json(result);
        }
    }
}