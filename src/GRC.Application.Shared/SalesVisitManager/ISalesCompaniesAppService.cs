using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager.Dto;

namespace GRC.SalesVisitManager
{
    public interface ISalesCompaniesAppService : IApplicationService
    {
        Task<PagedResultDto<SalesCompanyDto>> GetSalesCompanies(PagedAndSortedResultRequestDto input);
        Task<SalesCompanyDto> GetSalesCompany(int id);
        Task<SalesCompanyDto> CreateSalesCompany(SalesCompanyDto input);
        Task<SalesCompanyDto> UpdateSalesCompany(SalesCompanyDto input);
        Task DeleteSalesCompany(int id);
        Task<ListResultDto<SalesCompanyDto>> GetSalesCompaniesLookup();
        Task<ListResultDto<SalesCompanyDto>> GetSalesCompaniesLookup1();
    }
}