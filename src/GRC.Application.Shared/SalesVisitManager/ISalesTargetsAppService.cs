using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager.Dto;

namespace GRC.SalesVisitManager
{
    public interface ISalesTargetsAppService : IApplicationService
    {
        Task<PagedResultDto<SalesTargetDto>> GetSalesTargets(PagedAndSortedResultRequestDto input);
        Task<SalesTargetDto> GetSalesTarget(int id);
        Task<SalesTargetDto> CreateSalesTarget(SalesTargetDto input);
        Task<SalesTargetDto> UpdateSalesTarget(SalesTargetDto input);
        Task DeleteSalesTarget(int id);
        Task<SalesTargetDto> GetCurrentUserTarget();
        Task<SalesTargetDto> GetTeamTarget(int teamId);
    }
}