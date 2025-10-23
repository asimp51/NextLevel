using Microsoft.AspNetCore.Mvc;
using GRC.DashboardCustomization;
using GRC.DashboardCustomization.Dto;
using GRC.Web.Areas.App.Models.CustomizableDashboard;
using GRC.Web.Controllers;
using System.Linq;
using System.Threading.Tasks;
using GRC.Web.DashboardCustomization;
using System.Collections.Generic;
using GRC.DashboardCustomization.Definitions;
using DevExpress.DataAccess.Native;

namespace GRC.Web.Areas.App.Controllers
{
    public abstract class CustomizableDashboardControllerBase : GRCControllerBase
    {
        protected readonly IDashboardCustomizationAppService DashboardCustomizationAppService;
        protected readonly DashboardViewConfiguration DashboardViewConfiguration;

        protected CustomizableDashboardControllerBase(
            DashboardViewConfiguration dashboardViewConfiguration, 
            IDashboardCustomizationAppService dashboardCustomizationAppService)
        {
            DashboardViewConfiguration = dashboardViewConfiguration;
            DashboardCustomizationAppService = dashboardCustomizationAppService;
        }

        public async Task<PartialViewResult> AddWidgetModal(string dashboardName, string pageId)
        {
            var userDashboard = await DashboardCustomizationAppService.GetUserDashboard(
                new GetDashboardInput
                {
                    DashboardName = dashboardName,
                    Application = GRCDashboardCustomizationConsts.Applications.Mvc
                }
            );

            var page = userDashboard.Pages.ToList();//.Single(p => p.Id == pageId);

            var filteredWidgetsByPermission = DashboardCustomizationAppService.GetAllWidgetDefinitions(new GetDashboardInput() { DashboardName = dashboardName })
                .Where(widgetDef => page.All(c=>c.Widgets.All(widgetOnPage => widgetOnPage.WidgetId != widgetDef.Id)))
                .ToList();

            var viewModel = new AddWidgetViewModel
            {
                Widgets = filteredWidgetsByPermission,
                DashboardName = dashboardName,
                PageId = pageId
            };

            return PartialView("~/Areas/App/Views/Shared/Components/CustomizableDashboard/_AddWidgetModal.cshtml", viewModel);
        }

        protected async Task<ActionResult> GetView(string dashboardName)
        {
            if (dashboardName == "NoDashboard")
            {
                return View("~/Areas/App/Views/Shared/Components/CustomizableDashboard/Index.cshtml",
                new CustomizableDashboardViewModel(
                        null,
                        null, null, true)
                    );
            }
            else
            {
                var dashboardDefinition = DashboardCustomizationAppService.GetDashboardDefinition(
                    new GetDashboardInput
                    {
                        DashboardName = dashboardName,
                        Application = GRCDashboardCustomizationConsts.Applications.Mvc
                    }
                );

                var userDashboard = await DashboardCustomizationAppService.GetUserDashboard(new GetDashboardInput
                {
                    DashboardName = dashboardName,
                    Application = GRCDashboardCustomizationConsts.Applications.Mvc
                }
                );

                // Show only view defined widgets
                foreach (var userDashboardPage in userDashboard.Pages)
                {
                    userDashboardPage.Widgets = userDashboardPage.Widgets
                        .Where(w => DashboardViewConfiguration.WidgetViewDefinitions.ContainsKey(w.WidgetId)).ToList();
                }

                dashboardDefinition.Widgets = dashboardDefinition.Widgets.Where(dw => userDashboard.Pages.Any(p => p.Widgets.Select(w => w.WidgetId).Contains(dw.Id))).ToList();

                return View("~/Areas/App/Views/Shared/Components/CustomizableDashboard/Index.cshtml",
                    new CustomizableDashboardViewModel(
                        dashboardDefinition,
                        userDashboard, null, false)
                    );
            }
        }


        protected async Task<PartialViewResult> GetPartialView(string dashboardName)
        {
            var dashboardDefinition = DashboardCustomizationAppService.GetDashboardDefinition(
                new GetDashboardInput
                {
                    DashboardName = dashboardName,
                    Application = GRCDashboardCustomizationConsts.Applications.Mvc
                }
            );

            var userDashboard = await DashboardCustomizationAppService.GetUserDashboard(new GetDashboardInput
            {
                DashboardName = dashboardName,
                Application = GRCDashboardCustomizationConsts.Applications.Mvc
            }
            );

            // Show only view defined widgets
            foreach (var userDashboardPage in userDashboard.Pages)
            {
                userDashboardPage.Widgets = userDashboardPage.Widgets
                    .Where(w => DashboardViewConfiguration.WidgetViewDefinitions.ContainsKey(w.WidgetId)).ToList();
            }

            // Create widget outputs for each user widget instance using LINQ
            // This allows the same widget type to be added multiple times with different GUIDs
            var userWidgetOutputs = userDashboard.Pages
                .SelectMany(page => page.Widgets)
                .Where(userWidget => dashboardDefinition.Widgets.Any(def => def.Id == userWidget.WidgetId))
                .Select(userWidget => new WidgetOutput(userWidget.Guid, userWidget.WidgetId, string.Empty, string.Empty))
                .ToList();

            dashboardDefinition.Widgets.AddRange(userWidgetOutputs);
            var filteredWidgetsByPermission = DashboardCustomizationAppService.GetAllWidgetDefinitions(new GetDashboardInput() { DashboardName = dashboardName }).ToList();

            return PartialView("_GetDashboard",
                new CustomizableDashboardViewModel(
                    dashboardDefinition,
                    userDashboard, filteredWidgetsByPermission,false)
                );
        }

    }
}