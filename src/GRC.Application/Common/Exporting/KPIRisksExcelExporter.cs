using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Common.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Common.Exporting
{
    public class KPIRisksExcelExporter : NpoiExcelExporterBase, IKPIRisksExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public KPIRisksExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetKPIRiskForViewDto> kpiRisks)
        {
            return CreateExcelPackage(
                "KPIRisks.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("KPIRisks"));

                    AddHeader(
                        sheet,
                        (L("KPI")) + L("KPIName"),
                        (L("Risk")) + L("Title")
                        );

                    AddObjects(
                        sheet, 2, kpiRisks,
                        _ => _.KPIKPIName,
                        _ => _.RiskTitle
                        );

                });
        }
    }
}