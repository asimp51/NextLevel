using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using GRC.RiskManagement;
using Abp.Localization;
using GRC.Web.Views;
using System.Threading.Tasks;

namespace GRC.Web.Areas.App.Views.Shared.Components.RiskHazardStatus
{
    /// <summary>
    /// ViewComponent for displaying RiskHazard status badges
    /// Usage:
    /// @await Component.InvokeAsync("RiskHazardStatus", new { status = 3, size = "badge" })
    /// </summary>
    public class RiskHazardStatusViewComponent : GRCViewComponent
    {
        private readonly ILocalizationManager _localizationManager;

        public RiskHazardStatusViewComponent(ILocalizationManager localizationManager)
        {
            _localizationManager = localizationManager;
        }

        public async Task<IViewComponentResult> InvokeAsync(int? status, string size = "badge")
        {
            var model = new RiskHazardStatusViewModel
            {
                Status = status ?? RiskHazardStatusConsts.New,
                Size = size,
                StatusName = GetLocalizedStatusName(status),
                StatusIcon = RiskHazardStatusConsts.GetStatusIcon(status),
                BadgeClass = RiskHazardStatusConsts.GetStatusBadgeClass(status),
                IsEscalated = RiskHazardStatusConsts.IsEscalated(status),
                IsActiveWork = RiskHazardStatusConsts.IsActiveWork(status),
                IsCompleted = RiskHazardStatusConsts.IsCompleted(status)
            };

            return View(model);
        }

        private string GetLocalizedStatusName(int? status)
        {
            var keyName = status switch
            {
                RiskHazardStatusConsts.New => "RiskStatus_New",
                RiskHazardStatusConsts.UnderAssessment => "RiskStatus_UnderAssessment",
                RiskHazardStatusConsts.InMitigation => "RiskStatus_InMitigation",
                RiskHazardStatusConsts.Mitigated => "RiskStatus_Mitigated",
                RiskHazardStatusConsts.Avoided => "RiskStatus_Avoided",
                RiskHazardStatusConsts.Transferred => "RiskStatus_Transferred",
                RiskHazardStatusConsts.EscalatedForReview => "RiskStatus_EscalatedForReview",
                RiskHazardStatusConsts.EscalatedEnterpriseRisk => "RiskStatus_EscalatedEnterpriseRisk",
                RiskHazardStatusConsts.ActiveMonitoring => "RiskStatus_ActiveMonitoring",
                _ => "Unknown"
            };

            return L(keyName);
        }
    }

    /// <summary>
    /// ViewModel for RiskHazardStatus ViewComponent
    /// </summary>
    public class RiskHazardStatusViewModel
    {
        public int Status { get; set; }
        public string Size { get; set; } // "badge", "ribbon", "ball", "default"
        public string StatusName { get; set; }
        public string StatusIcon { get; set; }
        public string BadgeClass { get; set; }
        public bool IsEscalated { get; set; }
        public bool IsActiveWork { get; set; }
        public bool IsCompleted { get; set; }
    }
}
