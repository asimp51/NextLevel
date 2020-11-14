using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.ObjectiveManagement.Exporting
{
    public class ActionPlansExcelExporter : NpoiExcelExporterBase, IActionPlansExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ActionPlansExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetActionPlanForViewDto> actionPlans)
        {
            return CreateExcelPackage(
                "ActionPlans.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ActionPlans"));

                    AddHeader(
                        sheet,
                        L("ObjectiveId"),
                        L("PlanDescription"),
                        L("TargetDate"),
                        L("RequiredResource"),
                        L("EvaluationMethod")
                        );

                    AddObjects(
                        sheet, 2, actionPlans,
                        _ => _.ActionPlan.ObjectiveId,
                        _ => _.ActionPlan.PlanDescription,
                        _ => _timeZoneConverter.Convert(_.ActionPlan.TargetDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.ActionPlan.RequiredResource,
                        _ => _.ActionPlan.EvaluationMethod
                        );

					
					for (var i = 1; i <= actionPlans.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[3], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(3);
                });
        }
    }
}
