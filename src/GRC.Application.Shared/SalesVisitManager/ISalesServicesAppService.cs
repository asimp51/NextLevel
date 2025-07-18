using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager.Dto;

namespace GRC.SalesVisitManager
{
    public interface ISalesServicesAppService : IApplicationService
    {
        Task<PagedResultDto<SalesServiceDto>> GetSalesServices(PagedAndSortedResultRequestDto input);
        Task<SalesServiceDto> GetSalesService(int id);
        Task<SalesServiceDto> CreateSalesService(SalesServiceDto input);
        Task<SalesServiceDto> UpdateSalesService(SalesServiceDto input);
        Task DeleteSalesService(int id);
        Task<ListResultDto<SalesServiceDto>> GetSalesServicesLookup();
    }
}