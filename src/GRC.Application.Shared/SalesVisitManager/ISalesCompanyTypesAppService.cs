using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager.Dto;

namespace GRC.SalesVisitManager
{
    public interface ISalesCompanyTypesAppService : IApplicationService
    {
        Task<PagedResultDto<SalesCompanyTypeDto>> GetSalesCompanyTypes(PagedAndSortedResultRequestDto input);
        Task<SalesCompanyTypeDto> GetSalesCompanyType(int id);
        Task<SalesCompanyTypeDto> CreateSalesCompanyType(SalesCompanyTypeDto input);
        Task<SalesCompanyTypeDto> UpdateSalesCompanyType(SalesCompanyTypeDto input);
        Task DeleteSalesCompanyType(int id);
        Task<ListResultDto<SalesCompanyTypeDto>> GetSalesCompanyTypesLookup();
    }
}