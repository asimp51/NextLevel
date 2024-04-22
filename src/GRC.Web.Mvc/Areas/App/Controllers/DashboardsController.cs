using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Dashboards;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Common;
using GRC.Common.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using DevExpress.DashboardWeb;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class DashboardsController : GRCControllerBase
    {
        private readonly IDashboardsAppService _dashboardsAppService;

        public DashboardsController(IDashboardsAppService dashboardsAppService)
        {
            _dashboardsAppService = dashboardsAppService;

        }

        public ActionResult Index()
        {
            string workingModeString = Request.Query["mode"];
            var workingMode = !string.IsNullOrEmpty(workingModeString) && workingModeString == "designer" ? WorkingMode.Designer : WorkingMode.Viewer;
            return View(workingMode);
        }

        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetDashboardForEditOutput getDashboardForEditOutput;

            if (id.HasValue)
            {
                getDashboardForEditOutput = await _dashboardsAppService.GetDashboardForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getDashboardForEditOutput = new GetDashboardForEditOutput
                {
                    Dashboard = new CreateOrEditDashboardDto()
                };
            }

            var viewModel = new CreateOrEditDashboardModalViewModel()
            {
                Dashboard = getDashboardForEditOutput.Dashboard,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewDashboardModal(int id)
        {
            var getDashboardForViewDto = await _dashboardsAppService.GetDashboardForView(id);

            var model = new DashboardViewModel()
            {
                Dashboard = getDashboardForViewDto.Dashboard
            };

            return PartialView("_ViewDashboardModal", model);
        }

    }
}