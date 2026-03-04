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

        // Cascading filter methods
        Task<List<SalesTeamLookupDto>> GetSalesPersonsDropdown();
        Task<List<SalesTeamLookupDto>> GetSalesTeamsDropdown();
        Task<List<SalesTeamLookupDto>> GetAllSalesTeamsDropdown();
        Task<List<SalesWeeklyPlanUserLookupTableDto>> GetTeamMembers(int salesTeamId);
        Task<List<SalesAreaDto>> GetAreasBySalesTeam(int salesTeamId);
        Task<List<SalesTeamLookupDto>> GetSalesTeamsByAreas(List<int> areaIds);
        Task<List<SalesAreaDto>> GetAreasBySectors(List<int> sectorIds);
        Task<List<WeeklyPlanGridItemDto>> GetWeeklyPlanGrid(int planId);
        Task<List<CompanyCardDto>> GetCompaniesByFilter(GetCompaniesByFilterInput input);
        Task SaveWeeklyPlanItems(SaveWeeklyPlanItemsInput input);
        Task<List<SavedPlanLookupDto>> GetSavedPlans();
        Task<SavedPlanWithItemsDto> GetPlanByStartDate(DateTime startDate);
        Task<SavedPlanWithItemsDto> GetPlanById(int planId);
        Task MarkItemCompleted(MarkItemCompletedInput input);
        Task<List<WeeklyPlanGridItemDto>> AddUnplannedVisitToPlan(AddUnplannedVisitInput input);

        Task<List<FollowUpSuggestionDto>> GetFollowUpSuggestionsForWeek(DateTime weekStartDate);

        Task<List<CompanyCardDto>> GetCompaniesByIds(List<int> companyIds);

        Task NotifyManagerRouteOptimized(RouteOptimizedNotificationInput input);
    }
}
