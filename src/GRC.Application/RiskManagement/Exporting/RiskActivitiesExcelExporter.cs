using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.RiskManagement.Exporting
{
    public class RiskActivitiesExcelExporter : NpoiExcelExporterBase, IRiskActivitiesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public RiskActivitiesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetRiskActivityForViewDto> riskActivities)
        {
            return CreateExcelPackage(
                "RiskActivities.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("RiskActivities"));

                    AddHeader(
                        sheet,
                        L("Activity"),
                        L("ActiviyType"),
                        L("Impact"),
                        (L("Risk")) + L("Title")
                        );

                    AddObjects(
                        sheet, 2, riskActivities,
                        _ => _.RiskActivity.Activity,
                        _ => _.RiskActivity.ActiviyType,
                        _ => _.RiskActivity.Impact,
                        _ => _.RiskTitle
                        );

					
					
                });
        }
    }
}
