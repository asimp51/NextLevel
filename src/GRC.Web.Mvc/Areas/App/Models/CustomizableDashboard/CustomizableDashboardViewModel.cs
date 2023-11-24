using GRC.DashboardCustomization;
using GRC.DashboardCustomization.Dto;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.CustomizableDashboard
{
    public class CustomizableDashboardViewModel
    {
        public DashboardOutput DashboardOutput { get; }

        public Dashboard UserDashboard { get; }

        public List<WidgetOutput> Widgets { get; set; }
        public bool IsUser { get; set; }


        public CustomizableDashboardViewModel(
            DashboardOutput dashboardOutput,
            Dashboard userDashboard, List<WidgetOutput> widgets, bool isUser)
        {
            DashboardOutput = dashboardOutput;
            UserDashboard = userDashboard;
            Widgets = widgets;
            IsUser = isUser;
        }
    }
}