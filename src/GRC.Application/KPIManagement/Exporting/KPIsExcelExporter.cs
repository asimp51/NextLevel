using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.KPIManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.KPIManagement.Exporting
{
    public class KPIsExcelExporter : NpoiExcelExporterBase, IKPIsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public KPIsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetKPIForViewDto> kpIs)
        {
            return CreateExcelPackage(
                "KPIs.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("KPIs"));

                    AddHeader(
                        sheet,
                        L("KPIName"),
                        L("Description"),
                        L("Frequency"),
                        L("Metric"),
                        L("Visualization"),
                        L("StartValue"),
                        L("TargetValue"),
                        L("ThresholdsStart"),
                        L("ThresholdsEnd"),
                        (L("OrganizationUnit")) + L("DisplayName")
                        );

                    AddObjects(
                        sheet, 2, kpIs,
                        _ => _.KPI.KPIName,
                        _ => _.KPI.Description,
                        _ => _.KPI.Frequency,
                        _ => _.KPI.Metric,
                        _ => _.KPI.Visualization,
                        _ => _.KPI.StartValue,
                        _ => _.KPI.TargetValue,
                        _ => _.KPI.ThresholdsStart,
                        _ => _.KPI.ThresholdsEnd,
                        _ => _.OrganizationUnitDisplayName
                        );

                });
        }
    }
}