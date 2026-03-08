using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;

namespace GRC.SalesVisitManager
{
    public interface ISalesRemindersAppService : IApplicationService
    {
        Task<PagedResultDto<GetSalesReminderForViewDto>> GetAll(GetAllSalesRemindersInput input);

        Task<GetSalesReminderForEditOutput> GetSalesReminderForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditSalesReminderDto input);

        Task Delete(EntityDto input);

        Task<List<SalesReminderSalesVisitLookupTableDto>> GetAllSalesVisitForTableDropdown();

        Task<List<SalesReminderSalesCompanyLookupTableDto>> GetAllSalesCompanyForTableDropdown();

        Task<List<SalesReminderSalesWeeklyPlanLookupTableDto>> GetAllSalesWeeklyPlanForTableDropdown();

        Task<List<SalesReminderUserLookupTableDto>> GetAllUserForTableDropdown();

        Task<List<SalesReminderSalesTeamLookupTableDto>> GetAllSalesTeamForTableDropdown();

        Task<List<SalesReminderSummaryDto>> GetRemindersByVisitId(int salesVisitId);

    }
}