using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Analytics.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Analytics.Exporting
{
    public class AnalyticsTwelvesExcelExporter : NpoiExcelExporterBase, IAnalyticsTwelvesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public AnalyticsTwelvesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetAnalyticsTwelveForViewDto> analyticsTwelves)
        {
            return CreateExcelPackage(
                "AnalyticsTwelves.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("AnalyticsTwelves"));

                    AddHeader(
                        sheet,
                        L("Title"),
                        L("Description"),
                        L("StartDate"),
                        L("EndDate"),
                        L("Period"),
                        (L("User")) + L("Name"),
                        (L("OrganizationUnit")) + L("DisplayName"),
                        (L("HSESite")) + L("SiteName"),
                        (L("AnalyticReport")) + L("ReportName")
                        );

                    AddObjects(
                        sheet, 2, analyticsTwelves,
                        _ => _.AnalyticsTwelve.Title,
                        _ => _.AnalyticsTwelve.Description,
                        _ => _timeZoneConverter.Convert(_.AnalyticsTwelve.StartDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _timeZoneConverter.Convert(_.AnalyticsTwelve.EndDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.AnalyticsTwelve.Period,
                        _ => _.UserName,
                        _ => _.OrganizationUnitDisplayName,
                        _ => _.HSESiteSiteName,
                        _ => _.AnalyticReportReportName
                        );

					
					for (var i = 1; i <= analyticsTwelves.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[3], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(3);for (var i = 1; i <= analyticsTwelves.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[4], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(4);
                });
        }
    }
}
