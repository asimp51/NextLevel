using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Common.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Common.Exporting
{
    public class DashboardsExcelExporter : NpoiExcelExporterBase, IDashboardsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public DashboardsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetDashboardForViewDto> dashboards)
        {
            return CreateExcelPackage(
                "Dashboards.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("Dashboards"));

                    AddHeader(
                        sheet,
                        L("Name")
                        );

                    AddObjects(
                        sheet, 2, dashboards,
                        _ => _.Dashboard.Name
                        );

                });
        }
    }
}