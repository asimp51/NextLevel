using Abp.Dependency;
using Abp.RealTime;
using GRC.Web.KPI;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace GRC.KPIManagement.Services
{
    /// <summary>
    /// Service for sending real-time KPI updates via SignalR
    /// </summary>
    public interface IKPISignalRService
    {
        Task SendKPIUpdate(int kpiId, object kpiData);
        Task SendKPIAlert(int kpiId, string alertType, string message);
        Task SendOrganizationKPIUpdate(long organizationUnitId, object kpiData);
        Task SendDashboardUpdate(object dashboardData);
    }

    public class KPISignalRService : IKPISignalRService, ITransientDependency
    {
        private readonly IHubContext<KPIHub> _hubContext;

        public KPISignalRService(IHubContext<KPIHub> hubContext)
        {
            _hubContext = hubContext;
        }

        /// <summary>
        /// Send KPI value update to specific KPI subscribers
        /// </summary>
        public async Task SendKPIUpdate(int kpiId, object kpiData)
        {
            await _hubContext.Clients.Group($"KPI_{kpiId}")
                .SendAsync("UpdateKPI", kpiId, kpiData);
        }

        /// <summary>
        /// Send KPI alert (threshold breach, calculation error, etc.)
        /// </summary>
        public async Task SendKPIAlert(int kpiId, string alertType, string message)
        {
            var alertData = new
            {
                KPIId = kpiId,
                AlertType = alertType,
                Message = message,
                Timestamp = System.DateTime.Now
            };

            await _hubContext.Clients.Group($"KPI_{kpiId}")
                .SendAsync("KPIAlert", alertData);
        }

        /// <summary>
        /// Send KPI updates to all subscribers of an organization unit
        /// </summary>
        public async Task SendOrganizationKPIUpdate(long organizationUnitId, object kpiData)
        {
            await _hubContext.Clients.Group($"ORG_{organizationUnitId}_KPIs")
                .SendAsync("OrganizationKPIUpdate", organizationUnitId, kpiData);
        }

        /// <summary>
        /// Send general dashboard updates
        /// </summary>
        public async Task SendDashboardUpdate(object dashboardData)
        {
            await _hubContext.Clients.Group("KPI_Dashboard")
                .SendAsync("DashboardUpdate", dashboardData);
        }
    }
}