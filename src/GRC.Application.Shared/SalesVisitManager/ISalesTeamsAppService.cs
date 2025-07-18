using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager.Dto;

namespace GRC.SalesVisitManager
{
    public interface ISalesTeamsAppService : IApplicationService
    {
        Task<PagedResultDto<SalesTeamDto>> GetSalesTeams(PagedAndSortedResultRequestDto input);
        Task<SalesTeamDto> GetSalesTeam(int id);
        Task<SalesTeamDto> CreateSalesTeam(SalesTeamDto input);
        Task<SalesTeamDto> UpdateSalesTeam(SalesTeamDto input);
        Task DeleteSalesTeam(int id);
        Task<ListResultDto<SalesTeamDto>> GetSalesTeamsLookup();
    }
}