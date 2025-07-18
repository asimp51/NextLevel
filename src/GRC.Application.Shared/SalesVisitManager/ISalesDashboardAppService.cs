using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using GRC.SalesVisitManager.Dto;

namespace GRC.SalesVisitManager
{
    public interface ISalesDashboardAppService : IApplicationService
    {
        Task<SalesDashboardDto> GetSalesDashboard(DateTime? fromDate = null, DateTime? toDate = null);
        Task<ManagerDashboardDto> GetManagerDashboard(int? teamId = null, DateTime? fromDate = null, DateTime? toDate = null);
    }
}