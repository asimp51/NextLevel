using Abp.Application.Services;
using GRC.Tenants.Dashboard.Dto;

namespace GRC.Tenants.Dashboard
{
    public interface ITenantDashboardAppService : IApplicationService
    {
        GetMemberActivityOutput GetMemberActivity();

        GetDashboardDataOutput GetDashboardData(GetDashboardDataInput input);

        GetDailySalesOutput GetDailySales();

        GetProfitShareOutput GetProfitShare();

        GetSalesSummaryOutput GetSalesSummary(GetSalesSummaryInput input);

        GetTopStatsOutput GetTopStats();

        GetRegionalStatsOutput GetRegionalStats();

        GetGeneralStatsOutput GetGeneralStats();
        GetHelloWorldOutput GetHelloWorldData(GetHelloWorldInput input);

       
    }

    public class GetHelloWorldInput
    {
        public string Name { get; set; }
    }

    public class GetHelloWorldOutput
    {
        public string OutPutName { get; set; }
    }
}
