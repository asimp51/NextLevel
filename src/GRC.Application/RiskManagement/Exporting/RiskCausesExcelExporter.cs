using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.RiskManagement.Exporting
{
    public class RiskCausesExcelExporter : NpoiExcelExporterBase, IRiskCausesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public RiskCausesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetRiskCauseForViewDto> riskCauses)
        {
            return CreateExcelPackage(
                "RiskCauses.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("RiskCauses"));

                    AddHeader(
                        sheet,
                        L("Cause"),
                        (L("RiskHazard")) + L("Description")
                        );

                    AddObjects(
                        sheet, 2, riskCauses,
                        _ => _.RiskCause.Cause,
                        _ => _.RiskHazardDescription
                        );

                });
        }
    }
}