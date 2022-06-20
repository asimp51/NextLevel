using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Analytics.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Analytics.Exporting
{
    public class AnalyticsTwelveDetailsExcelExporter : NpoiExcelExporterBase, IAnalyticsTwelveDetailsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public AnalyticsTwelveDetailsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetAnalyticsTwelveDetailForViewDto> analyticsTwelveDetails)
        {
            return CreateExcelPackage(
                "AnalyticsTwelveDetails.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("AnalyticsTwelveDetails"));

                    AddHeader(
                        sheet,
                        L("Count"),
                        L("Value"),
                        (L("AnalyticsTwelve")) + L("Title"),
                        (L("AnayticsCategory")) + L("DisplayName")
                        );

                    AddObjects(
                        sheet, 2, analyticsTwelveDetails,
                        _ => _.AnalyticsTwelveDetail.Count,
                        _ => _.AnalyticsTwelveDetail.Value,
                        _ => _.AnalyticsTwelveTitle,
                        _ => _.AnayticsCategoryDisplayName
                        );

					
					
                });
        }
    }
}
