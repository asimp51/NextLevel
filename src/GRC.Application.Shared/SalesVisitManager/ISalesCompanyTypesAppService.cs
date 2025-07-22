using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager.Dto;
using GRC.Dto;

namespace GRC.SalesVisitManager
{
    public interface ISalesCompanyTypesAppService : IApplicationService
    {
        Task<PagedResultDto<SalesCompanyTypeDto>> GetAll(GetAllSalesCompanyTypesInput input);
        Task<SalesCompanyTypeDto> GetSalesCompanyTypeForView(int id);
        Task<SalesCompanyTypeDto> GetSalesCompanyTypeForEdit(EntityDto input);
        Task CreateOrEdit(CreateOrEditSalesCompanyTypeDto input);
        Task Delete(EntityDto input);
        Task<FileDto> GetSalesCompanyTypesToExcel(GetAllSalesCompanyTypesInput input);
        Task<ListResultDto<SalesCompanyTypeDto>> GetSalesCompanyTypesLookup();
    }
}