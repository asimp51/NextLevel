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
                        L("ReportName"),
                        L("StartPeriod"),
                        L("From"),
                        L("To"),
                        (L("User")) + L("Name"),
                        (L("OrganizationUnit")) + L("DisplayName")
                        );

                    AddObjects(
                        sheet, 2, analyticReports,
                        _ => _.AnalyticReport.ReportName,
                        _ => _.AnalyticReport.StartPeriod,
                        _ => _timeZoneConverter.Convert(_.AnalyticReport.From, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _timeZoneConverter.Convert(_.AnalyticReport.To, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.UserName,
                        _ => _.OrganizationUnitDisplayName
                        );

					
					for (var i = 1; i <= analyticReports.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[3], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(3);for (var i = 1; i <= analyticReports.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[4], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(4);
                });
        }
    }
}
