using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager.Dto;
using GRC.Dto;

namespace GRC.SalesVisitManager
{
    public interface ISalesServicesAppService : IApplicationService
    {
        Task<PagedResultDto<SalesServiceDto>> GetAll(GetAllSalesServicesInput input);
        Task<SalesServiceDto> GetSalesServiceForView(int id);
        Task<SalesServiceDto> GetSalesServiceForEdit(EntityDto input);
        Task CreateOrEdit(CreateOrEditSalesServiceDto input);
        Task Delete(EntityDto input);
      //  Task<FileDto> GetSalesServicesToExcel(GetAllSalesServicesInput input);
        Task<ListResultDto<SalesServiceDto>> GetSalesServicesLookup();
    }
}