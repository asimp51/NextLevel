using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager.Dto;

namespace GRC.SalesVisitManager
{
    public interface ISalesAreasAppService : IApplicationService
    {
        Task<PagedResultDto<SalesAreaDto>> GetSalesAreas(PagedAndSortedResultRequestDto input);
        Task<SalesAreaDto> GetSalesArea(int id);
        Task<SalesAreaDto> CreateSalesArea(SalesAreaDto input);
        Task<SalesAreaDto> UpdateSalesArea(SalesAreaDto input);
        Task DeleteSalesArea(int id);
        Task<ListResultDto<SalesAreaDto>> GetSalesAreasLookup();
    }
}