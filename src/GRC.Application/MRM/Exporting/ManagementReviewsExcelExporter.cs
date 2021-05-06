using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.MRM.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.MRM.Exporting
{
    public class ManagementReviewsExcelExporter : NpoiExcelExporterBase, IManagementReviewsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ManagementReviewsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetManagementReviewForViewDto> managementReviews)
        {
            return CreateExcelPackage(
                "ManagementReviews.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ManagementReviews"));

                    AddHeader(
                        sheet,
                        L("StartTime"),
                        L("MeetingLocation"),
                        L("EndTime"),
                        L("IsNotify"),
                        L("IsCompleted"),
                        (L("LTMeetingType")) + L("MeetingTypeName"),
                        (L("OrganizationUnit")) + L("DisplayName"),
                        (L("LTMonitoringFrequency")) + L("FrequencyName")
                        );

                    AddObjects(
                        sheet, 2, managementReviews,
                        _ => _timeZoneConverter.Convert(_.ManagementReview.StartTime, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.ManagementReview.MeetingLocation,
                        _ => _timeZoneConverter.Convert(_.ManagementReview.EndTime, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.ManagementReview.IsNotify,
                        _ => _.ManagementReview.IsCompleted,
                        _ => _.LTMeetingTypeMeetingTypeName,
                        _ => _.OrganizationUnitDisplayName,
                        _ => _.LTMonitoringFrequencyFrequencyName
                        );

					
					for (var i = 1; i <= managementReviews.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[1], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(1);for (var i = 1; i <= managementReviews.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[3], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(3);
                });
        }
    }
}
