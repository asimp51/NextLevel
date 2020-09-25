using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using GRC.EntityFrameworkCore;

namespace GRC.HealthChecks
{
    public class GRCDbContextHealthCheck : IHealthCheck
    {
        private readonly DatabaseCheckHelper _checkHelper;

        public GRCDbContextHealthCheck(DatabaseCheckHelper checkHelper)
        {
            _checkHelper = checkHelper;
        }

        public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = new CancellationToken())
        {
            if (_checkHelper.Exist("db"))
            {
                return Task.FromResult(HealthCheckResult.Healthy("GRCDbContext connected to database."));
            }

            return Task.FromResult(HealthCheckResult.Unhealthy("GRCDbContext could not connect to database"));
        }
    }
}
