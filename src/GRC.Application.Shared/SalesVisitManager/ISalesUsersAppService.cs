using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager.Dto;

namespace GRC.SalesVisitManager
{
    public interface ISalesUsersAppService : IApplicationService
    {
        Task<PagedResultDto<SalesUserDto>> GetSalesUsers(PagedAndSortedResultRequestDto input);
        Task<SalesUserDto> GetSalesUser(int id);
        Task<SalesUserDto> CreateSalesUser(SalesUserDto input);
        Task<SalesUserDto> UpdateSalesUser(SalesUserDto input);
        Task DeleteSalesUser(int id);
        Task<ListResultDto<SalesUserDto>> GetSalesUsersLookup();
    }
}