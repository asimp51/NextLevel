using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.KPIManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;

namespace GRC.KPIManagement
{
    public interface IKPIsAppService : IApplicationService
    {
        Task<PagedResultDto<GetKPIForViewDto>> GetAll(GetAllKPIsInput input);
        Task<PagedResultDto<GetKPIForViewDto>> GetAllRisk(GetAllKPIsInput input);

        Task<List<KPIDto>> GetAllKPI(int? categoryid);
        Task<GetKPIForViewDto> GetKPIForView(int id);
        Task<GetKPIForViewDto> GetKPIForChart(int id);
        Task<GetKPIForEditOutput> GetKPIForEdit(EntityDto input);
        Task<GetKPIForViewDto> GetAllKPIData(int? Freq, string[] entryDates);

		Task CreateOrEdit(CreateOrEditKPIDto input);
        Task UpdateActual(ActualKPIEntryDto input);
        Task UpdateTarget(TargetKPIEntryDto input);
        Task AddKpis(List<CreateOrEditKPIDto> input);

        
        Task Delete(EntityDto input);

        Task<FileDto> GetKPIsToExcel(GetAllKPIsForExcelInput input);

        // Import methods
        Task<ImportKPIsFromExcelOutput> ImportKPIsFromExcel(ImportKPIsFromExcelInput input);
        Task<ImportKPIEntriesFromExcelOutput> ImportKPIEntriesFromExcel(ImportKPIEntriesFromExcelInput input);
        Task<FileDto> GetKPIImportTemplate();
        Task<FileDto> GetKPIEntriesImportTemplate();

		Task<IEnumerable<SelectListItem>> GetAllOrganizationUnitForTableDropdown();
        Task<List<KPIOrganizationUnitLookupTableDto>> GetAllKPICategoryForTableDropdown();
        Task<List<KPIOrganizationUnitLookupTableDto>> GetAllKPITableDropdown();

        Task<IEnumerable<Employee>> UserListWithDepartment();
        Task<IEnumerable<SelectListItem>> KPIWithCategory(string frequency);
        Task<string> ScheduleRecurringKPICalculation(TimeSpan interval);
        Task<string> TriggerKPIRecalculation(bool forceRecalculation = false, int? specificKPIId = null);
    //    Task<decimal> CalculateFormula(string formula, DateTime calculationDate);                                                                                                                                    │ │
    //Task<List<int>> ExtractKPIReferences(string formula);                                                                                                                                                        │ │
    // Task<bool> ValidateFormula(string formula);                                                                                                                                                                  │ │
    // Task<string> ParseFormulaForDisplay(string formula);

        /// <summary>
        /// Get KPI chart data in Highcharts format - V2 (SimpleKPI.com style)
        /// </summary>
        Task<KPIHighchartsDataDto> GetKPIChartDataV2(GetKPIChartDataV2Input input);
    }
}