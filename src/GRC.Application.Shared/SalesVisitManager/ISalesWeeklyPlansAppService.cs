using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager.Dto;

namespace GRC.SalesVisitManager
{
    public interface ISalesWeeklyPlansAppService : IApplicationService
    {
        Task<PagedResultDto<SalesWeeklyPlanDto>> GetSalesWeeklyPlans(PagedAndSortedResultRequestDto input);
        Task<SalesWeeklyPlanDto> GetSalesWeeklyPlan(int id);
        Task<SalesWeeklyPlanDto> CreateSalesWeeklyPlan(SalesWeeklyPlanDto input);
        Task<SalesWeeklyPlanDto> UpdateSalesWeeklyPlan(SalesWeeklyPlanDto input);
        Task DeleteSalesWeeklyPlan(int id);
        Task<SalesWeeklyPlanDto> GenerateWeeklyPlan(GenerateWeeklyPlanInput input);
        Task<SalesWeeklyPlanDto> GetCurrentWeekPlan();
    }

    public class GenerateWeeklyPlanInput
    {
        public DateTime WeekStartDate { get; set; }
        public int DailyVisitTarget { get; set; }
        public int NewVisitRatio { get; set; }
        public bool OptimizeRoute { get; set; }
        public List<int> AreaIds { get; set; }
        public List<int> CompanyTypeIds { get; set; }

        public GenerateWeeklyPlanInput()
        {
            AreaIds = new List<int>();
            CompanyTypeIds = new List<int>();
        }
    }
}