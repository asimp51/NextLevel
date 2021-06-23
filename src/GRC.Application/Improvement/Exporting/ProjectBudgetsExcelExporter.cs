using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Improvement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Improvement.Exporting
{
    public class ProjectBudgetsExcelExporter : NpoiExcelExporterBase, IProjectBudgetsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ProjectBudgetsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetProjectBudgetForViewDto> projectBudgets)
        {
            return CreateExcelPackage(
                "ProjectBudgets.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ProjectBudgets"));

                    AddHeader(
                        sheet,
                        L("Description"),
                        L("BudgetedAmount"),
                        L("ActualAmount"),
                        L("BalancedAmount"),
                        L("Currency"),
                        L("CurrencyName"),
                        L("FilePath"),
                        L("Comments"),
                        (L("ImprovementProject")) + L("Title")
                        );

                    AddObjects(
                        sheet, 2, projectBudgets,
                        _ => _.ProjectBudget.Description,
                        _ => _.ProjectBudget.BudgetedAmount,
                        _ => _.ProjectBudget.ActualAmount,
                        _ => _.ProjectBudget.BalancedAmount,
                        _ => _.ProjectBudget.Currency,
                        _ => _.ProjectBudget.CurrencyName,
                        _ => _.ProjectBudget.FilePath,
                        _ => _.ProjectBudget.Comments,
                        _ => _.ImprovementProjectTitle
                        );

					
					
                });
        }
    }
}
