using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;

namespace GRC.SalesVisitManager
{
    public interface ISalesWeeklyPlanItemsAppService : IApplicationService
    {
        Task<PagedResultDto<GetSalesWeeklyPlanItemForViewDto>> GetAll(GetAllSalesWeeklyPlanItemsInput input);

        Task<GetSalesWeeklyPlanItemForEditOutput> GetSalesWeeklyPlanItemForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditSalesWeeklyPlanItemDto input);

        Task Delete(EntityDto input);

        Task<List<SalesWeeklyPlanItemSalesVisitLookupTableDto>> GetAllSalesVisitForTableDropdown();

        Task<List<SalesWeeklyPlanItemSalesWeeklyPlanLookupTableDto>> GetAllSalesWeeklyPlanForTableDropdown();

        Task<List<SalesWeeklyPlanItemSalesCompanyLookupTableDto>> GetAllSalesCompanyForTableDropdown();

    }
}