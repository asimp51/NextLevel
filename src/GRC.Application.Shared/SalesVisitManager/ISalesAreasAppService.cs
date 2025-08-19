using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager.Dtos;
using GRC.Dto;

namespace GRC.SalesVisitManager
{
    public interface ISalesAreasAppService : IApplicationService
    {
        Task<PagedResultDto<GetSalesAreaForViewDto>> GetAll(GetAllSalesAreasInput input);

        Task<GetSalesAreaForEditOutput> GetSalesAreaForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditSalesAreaDto input);

        Task Delete(EntityDto input);

    }
}