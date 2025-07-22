using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager.Dto;

namespace GRC.SalesVisitManager
{
    public interface ISalesVisitsAppService : IApplicationService
    {
        Task<PagedResultDto<SalesVisitDto>> GetSalesVisits(PagedAndSortedResultRequestDto input);
        Task<SalesVisitDto> GetSalesVisit(int id);
        Task<SalesVisitDto> CreateSalesVisit(SalesVisitDto input);
        Task<SalesVisitDto> UpdateSalesVisit(SalesVisitDto input);
        Task DeleteSalesVisit(int id);
        Task<ListResultDto<SalesVisitDto>> GetRecentSalesVisits(int count = 10);
        Task<ListResultDto<NameValueDto<long>>> GetUsersLookup();
    }
}