using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GRC.MultiTenancy.HostDashboard.Dto;

namespace GRC.MultiTenancy.HostDashboard
{
    public interface IIncomeStatisticsService
    {
        Task<List<IncomeStastistic>> GetIncomeStatisticsData(DateTime startDate, DateTime endDate,
            ChartDateInterval dateInterval);
    }
}