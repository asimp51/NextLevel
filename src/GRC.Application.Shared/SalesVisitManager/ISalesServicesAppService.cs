using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager.Dtos;
using GRC.Dto;

namespace GRC.SalesVisitManager
{
    public interface ISalesServicesAppService : IApplicationService
    {
        Task<PagedResultDto<GetSalesServiceForViewDto>> GetAll(GetAllSalesServicesInput input);

        Task<GetSalesServiceForEditOutput> GetSalesServiceForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditSalesServiceDto input);

        Task Delete(EntityDto input);

    }
}