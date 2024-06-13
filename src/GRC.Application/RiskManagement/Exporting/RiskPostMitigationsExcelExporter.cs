using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.RiskManagement.Exporting
{
    public class RiskPostMitigationsExcelExporter : NpoiExcelExporterBase, IRiskPostMitigationsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public RiskPostMitigationsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetRiskPostMitigationForViewDto> riskPostMitigations)
        {
            return CreateExcelPackage(
                "RiskPostMitigations.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("RiskPostMitigations"));

                    AddHeader(
                        sheet,
                        L("Description"),
                        (L("RiskHazard")) + L("Description")
                        );

                    AddObjects(
                        sheet, 2, riskPostMitigations,
                        _ => _.RiskPostMitigation.Description,
                        _ => _.RiskHazardDescription
                        );

                });
        }
    }
}