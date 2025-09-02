using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.SalesVisitManager
{
    public interface ISalesWeeklyPlansAppService : IApplicationService
    {
        Task<PagedResultDto<GetSalesWeeklyPlanForViewDto>> GetAll(GetAllSalesWeeklyPlansInput input);

        Task<GetSalesWeeklyPlanForEditOutput> GetSalesWeeklyPlanForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditSalesWeeklyPlanDto input);

        Task Delete(EntityDto input);

        Task<List<SalesWeeklyPlanUserLookupTableDto>> GetAllUserForTableDropdown();
        Task<List<SalesAreaDto>> GetAllSalesAreaForTableDropdown();
        Task<List<SalesCompanyTypeDto>> GetAllSalesCompanyTypeForTableDropdown();
    }
}