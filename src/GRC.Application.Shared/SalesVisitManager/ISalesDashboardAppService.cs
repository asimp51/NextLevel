using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using GRC.SalesVisitManager.Dtos;

namespace GRC.SalesVisitManager
{
    public interface ISalesDashboardAppService : IApplicationService
    {
        Task<SalesDashboardDto> GetSalesDashboard();
        Task<ManagerDashboardDto> GetManagerDashboard();
        Task<RepDrillDownDto> GetRepDrillDown(long userId);
        Task<bool> IsCurrentUserManager();
        Task<DailyVisitPerformanceDto> GetDailyVisitPerformance(DateTime date, long? userId);
    }
}
