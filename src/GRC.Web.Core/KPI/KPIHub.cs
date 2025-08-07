using Abp.AspNetCore.SignalR.Hubs;
using Abp.Dependency;
using Abp.RealTime;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;

namespace GRC.Web.KPI
{
    /// <summary>
    /// SignalR Hub for real-time KPI updates
    /// Handles live KPI value changes, alerts, and dashboard updates
    /// </summary>
    public class KPIHub : AbpHubBase, ITransientDependency
    {
        //public KPIHub(IAbpSession abpSession) : base(abpSession)
        //{
        //}

        /// <summary>
        /// Client joins a specific KPI group to receive updates
        /// </summary>
        /// <param name="kpiId">KPI identifier</param>
        public async Task JoinKPIGroup(string kpiId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"KPI_{kpiId}");
        }

        /// <summary>
        /// Client leaves a specific KPI group
        /// </summary>
        /// <param name="kpiId">KPI identifier</param>
        public async Task LeaveKPIGroup(string kpiId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"KPI_{kpiId}");
        }

        /// <summary>
        /// Client joins organization unit group to receive all KPIs updates for that unit
        /// </summary>
        /// <param name="organizationUnitId">Organization unit identifier</param>
        public async Task JoinOrganizationKPIGroup(string organizationUnitId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"ORG_{organizationUnitId}_KPIs");
        }

        /// <summary>
        /// Client leaves organization unit KPI group
        /// </summary>
        /// <param name="organizationUnitId">Organization unit identifier</param>
        public async Task LeaveOrganizationKPIGroup(string organizationUnitId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"ORG_{organizationUnitId}_KPIs");
        }

        /// <summary>
        /// Join dashboard group for general KPI updates
        /// </summary>
        public async Task JoinDashboardGroup()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "KPI_Dashboard");
        }

        /// <summary>
        /// Leave dashboard group
        /// </summary>
        public async Task LeaveDashboardGroup()
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, "KPI_Dashboard");
        }

        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();
            
            // Auto-join dashboard group when connected
            await JoinDashboardGroup();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            await base.OnDisconnectedAsync(exception);
        }
    }
}