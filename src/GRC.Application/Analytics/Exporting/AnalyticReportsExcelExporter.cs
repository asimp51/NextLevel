using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Analytics.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Analytics.Exporting
{
    public class AnalyticReportsExcelExporter : NpoiExcelExporterBase, IAnalyticReportsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public AnalyticReportsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetAnalyticReportForViewDto> analyticReports)
        {
            return CreateExcelPackage(
                "AnalyticReports.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("AnalyticReports"));

                    AddHeader(
                        sheet,
                        L("ReportName")
                        );

                    AddObjects(
                        sheet, 2, analyticReports,
                        _ => _.AnalyticReport.ReportName
                        );

					
					
                });
        }
    }
}
