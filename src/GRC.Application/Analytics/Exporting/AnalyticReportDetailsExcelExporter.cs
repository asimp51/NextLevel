using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Analytics.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Analytics.Exporting
{
    public class AnalyticReportDetailsExcelExporter : NpoiExcelExporterBase, IAnalyticReportDetailsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public AnalyticReportDetailsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetAnalyticReportDetailForViewDto> analyticReportDetails)
        {
            return CreateExcelPackage(
                "AnalyticReportDetails.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("AnalyticReportDetails"));

                    AddHeader(
                        sheet,
                        (L("AnalyticReport")) + L("ReportName"),
                        (L("AnayticsCategory")) + L("DisplayName")
                        );

                    AddObjects(
                        sheet, 2, analyticReportDetails,
                        _ => _.AnalyticReportReportName,
                        _ => _.AnayticsCategoryDisplayName
                        );

					
					
                });
        }
    }
}
