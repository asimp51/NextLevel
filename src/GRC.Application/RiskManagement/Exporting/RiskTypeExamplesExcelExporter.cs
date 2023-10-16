using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.RiskManagement.Exporting
{
    public class RiskTypeExamplesExcelExporter : NpoiExcelExporterBase, IRiskTypeExamplesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public RiskTypeExamplesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetRiskTypeExampleForViewDto> riskTypeExamples)
        {
            return CreateExcelPackage(
                "RiskTypeExamples.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("RiskTypeExamples"));

                    AddHeader(
                        sheet,
                        L("Example"),
                        (L("RiskType")) + L("Title")
                        );

                    AddObjects(
                        sheet, 2, riskTypeExamples,
                        _ => _.RiskTypeExample.Example,
                        _ => _.RiskTypeTitle
                        );

                });
        }
    }
}