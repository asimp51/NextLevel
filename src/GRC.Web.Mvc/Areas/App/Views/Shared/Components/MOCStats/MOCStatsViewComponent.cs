using GRC.MOC;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GRC.Web.Areas.App.Views.Shared.Components.MOCStats
{
    public class MOCStatsViewComponent : GRCViewComponent
    {
        private readonly IManagementOfChangesAppService _managementOfChangesAppService;

        public MOCStatsViewComponent(IManagementOfChangesAppService managementOfChangesAppService)
        {
            _managementOfChangesAppService = managementOfChangesAppService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Initialize ViewBag defaults
            ViewBag.Total = 0;
            ViewBag.Approved = 0;
            ViewBag.Pending = 0;
            ViewBag.Rejected = 0;

            // Status counts
            var statusData = await _managementOfChangesAppService.MOCCountByStatus();
            if (statusData != null && statusData.Any())
            {
                ViewBag.Approved = statusData.Where(c => c.Status == "Approved").Sum(c => (int)c.Count);
                ViewBag.Pending = statusData.Where(c => c.Status == "Pending").Sum(c => (int)c.Count);
                ViewBag.Rejected = statusData.Where(c => c.Status == "Rejected").Sum(c => (int)c.Count);
                ViewBag.Total = statusData.Sum(c => (int)c.Count);

                ViewBag.ByStatusLabels = JsonConvert.SerializeObject(statusData.Select(c => c.Status).ToArray());
                ViewBag.ByStatusCounts = JsonConvert.SerializeObject(statusData.Select(c => c.Count).ToArray());
            }

            // Priority counts
            var priorityData = await _managementOfChangesAppService.MOCCountByPriority();
            if (priorityData != null && priorityData.Any())
            {
                ViewBag.ByPriorityLabels = JsonConvert.SerializeObject(priorityData.Select(c => c.Priority).ToArray());
                ViewBag.ByPriorityCounts = JsonConvert.SerializeObject(priorityData.Select(c => c.Count).ToArray());
            }

            // Department counts
            var departmentData = await _managementOfChangesAppService.MOCCountByDepartment();
            if (departmentData != null && departmentData.Any())
            {
                ViewBag.ByDepartmentLabels = JsonConvert.SerializeObject(departmentData.Select(c => c.Department).ToArray());
                ViewBag.ByDepartmentCounts = JsonConvert.SerializeObject(departmentData.Select(c => c.Count).ToArray());
            }

            // Type of Change counts
            var typeData = await _managementOfChangesAppService.MOCCountByTypeOfChange();
            if (typeData != null && typeData.Any())
            {
                ViewBag.ByTypeLabels = JsonConvert.SerializeObject(typeData.Select(c => c.TypeOfChange).ToArray());
                ViewBag.ByTypeCounts = JsonConvert.SerializeObject(typeData.Select(c => c.Count).ToArray());
            }

            // Monthly trend
            var trendData = await _managementOfChangesAppService.MOCTrendByMonth();
            if (trendData != null && trendData.Any())
            {
                ViewBag.ByMonthLabels = JsonConvert.SerializeObject(trendData.Select(c => GetMonthName((int)c.Month)).ToArray());
                ViewBag.ByMonthCounts = JsonConvert.SerializeObject(trendData.Select(c => c.Count).ToArray());
            }

            return await Task.FromResult((IViewComponentResult)View());
        }

        private string GetMonthName(int month)
        {
            return new System.DateTime(2000, month, 1).ToString("MMM");
        }
    }
}
