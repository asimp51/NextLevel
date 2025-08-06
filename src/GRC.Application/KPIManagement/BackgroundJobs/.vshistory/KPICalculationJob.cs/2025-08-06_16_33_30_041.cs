using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Runtime.Session;
using Abp.Threading;
using GRC.MultiTenancy;
using System;
using System.Threading.Tasks;

namespace GRC.KPIManagement.BackgroundJobs
{
    /// <summary>
    /// Background job for calculating all KPIs automatically
    /// Runs periodically to update KPI values and trigger notifications
    /// </summary>
    public class KPICalculationJob : BackgroundJob<KPICalculationJobArgs>, ITransientDependency
    {
        private readonly KPIsAppService _kpiService;
        private readonly TenantManager _tenantManager;

        public KPICalculationJob(KPIsAppService kpiService, TenantManager tenantManager)
        {
            _kpiService = kpiService;
            _tenantManager = tenantManager;

        }

        [UnitOfWork]
        public override void Execute(KPICalculationJobArgs args)
        {

            AsyncHelper.RunSync(async () =>
            {
                var tenant = await _tenantManager.FindByIdAsync((int)args.TenantId);
                await _kpiService.RecalculateAllKPIs();
            });
        }
    }

    /// <summary>
    /// Arguments for KPI calculation background job
    /// </summary>
    public class KPICalculationJobArgs
    {
        public DateTime CalculationDate { get; set; } = DateTime.Now;
        public bool ForceRecalculation { get; set; } = false;
        public int? TenantId { get; set; }
        public int? SpecificKPIId { get; set; } // Optional: calculate only specific KPI
    }
}