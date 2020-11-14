using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.ObjectiveManagement.Exporting
{
    public class ActionPlanResposibilitiesExcelExporter : NpoiExcelExporterBase, IActionPlanResposibilitiesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ActionPlanResposibilitiesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetActionPlanResposibilityForViewDto> actionPlanResposibilities)
        {
            return CreateExcelPackage(
                "ActionPlanResposibilities.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ActionPlanResposibilities"));

                    AddHeader(
                        sheet,
                        L("ActionPlanId"),
                        L("UserId")
                        );

                    AddObjects(
                        sheet, 2, actionPlanResposibilities,
                        _ => _.ActionPlanResposibility.ActionPlanId,
                        _ => _.ActionPlanResposibility.UserId
                        );

					
					
                });
        }
    }
}
