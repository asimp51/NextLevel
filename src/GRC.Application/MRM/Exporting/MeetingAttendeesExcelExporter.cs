using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.MRM.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.MRM.Exporting
{
    public class MeetingAttendeesExcelExporter : NpoiExcelExporterBase, IMeetingAttendeesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public MeetingAttendeesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetMeetingAttendeeForViewDto> meetingAttendees)
        {
            return CreateExcelPackage(
                "MeetingAttendees.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("MeetingAttendees"));

                    AddHeader(
                        sheet,
                        (L("ManagementReview")) + L("MeetingLocation"),
                        (L("User")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, meetingAttendees,
                        _ => _.ManagementReviewMeetingLocation,
                        _ => _.UserName
                        );

					
					
                });
        }
    }
}
