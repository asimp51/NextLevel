using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;

namespace GRC.SalesVisitManager
{
    public interface ISalesVisitServicesAppService : IApplicationService
    {
        Task<PagedResultDto<GetSalesVisitServiceForViewDto>> GetAll(GetAllSalesVisitServicesInput input);

        Task<GetSalesVisitServiceForEditOutput> GetSalesVisitServiceForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditSalesVisitServiceDto input);

        Task Delete(EntityDto input);

        Task<List<SalesVisitServiceSalesVisitLookupTableDto>> GetAllSalesVisitForTableDropdown();

        Task<List<SalesVisitServiceSalesServiceLookupTableDto>> GetAllSalesServiceForTableDropdown();

    }
}