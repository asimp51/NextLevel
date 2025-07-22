using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager.Dto;
using GRC.Dto;

namespace GRC.SalesVisitManager
{
    public interface ISalesAreasAppService : IApplicationService
    {
        Task<PagedResultDto<SalesAreaDto>> GetAll(GetAllSalesAreasInput input);
        Task<SalesAreaDto> GetSalesAreaForView(int id);
        Task<SalesAreaDto> GetSalesAreaForEdit(EntityDto input);
        Task CreateOrEdit(CreateOrEditSalesAreaDto input);
        Task Delete(EntityDto input);
        Task<FileDto> GetSalesAreasToExcel(GetAllSalesAreasInput input);
        Task<ListResultDto<SalesAreaDto>> GetSalesAreasLookup();
    }
}