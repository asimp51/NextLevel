using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.RiskManagement.Exporting
{
    public class RiskConsequencesExcelExporter : NpoiExcelExporterBase, IRiskConsequencesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public RiskConsequencesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetRiskConsequenceForViewDto> riskConsequences)
        {
            return CreateExcelPackage(
                "RiskConsequences.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("RiskConsequences"));

                    AddHeader(
                        sheet,
                        L("Consequence"),
                        (L("RiskHazard")) + L("Description")
                        );

                    AddObjects(
                        sheet, 2, riskConsequences,
                        _ => _.RiskConsequence.Consequence,
                        _ => _.RiskHazardDescription
                        );

                });
        }
    }
}