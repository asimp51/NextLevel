using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Common.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Common.Exporting
{
    public class ReportsExcelExporter : NpoiExcelExporterBase, IReportsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ReportsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetReportForViewDto> reports)
        {
            return CreateExcelPackage(
                "Reports.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("Reports"));

                    AddHeader(
                        sheet,
                        L("ReportLayout"),
                        L("Title"),
                        (L("User")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, reports,
                        _ => _.Report.ReportLayout,
                        _ => _.Report.Title,
                        _ => _.UserName
                        );

                });
        }
    }
}