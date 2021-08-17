using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.RiskManagement.Exporting
{
    public class RiskMitigationsExcelExporter : NpoiExcelExporterBase, IRiskMitigationsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public RiskMitigationsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetRiskMitigationForViewDto> riskMitigations)
        {
            return CreateExcelPackage(
                "RiskMitigations.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("RiskMitigations"));

                    AddHeader(
                        sheet,
                        L("ControlId"),
                        L("Description"),
                        (L("RiskHazard")) + L("Description")
                        );

                    AddObjects(
                        sheet, 2, riskMitigations,
                        _ => _.RiskMitigation.ControlId,
                        _ => _.RiskMitigation.Description,
                        _ => _.RiskHazardDescription
                        );

					
					
                });
        }
    }
}
