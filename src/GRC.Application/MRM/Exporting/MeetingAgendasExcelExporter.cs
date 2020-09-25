using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.MRM.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.MRM.Exporting
{
    public class MeetingAgendasExcelExporter : NpoiExcelExporterBase, IMeetingAgendasExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public MeetingAgendasExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetMeetingAgendaForViewDto> meetingAgendas)
        {
            return CreateExcelPackage(
                "MeetingAgendas.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("MeetingAgendas"));

                    AddHeader(
                        sheet,
                        L("MeetingAgenda"),
                        (L("LTMeetingType")) + L("MeetingTypeName")
                        );

                    AddObjects(
                        sheet, 2, meetingAgendas,
                        _ => _.MeetingAgenda.MeetingAgenda,
                        _ => _.LTMeetingTypeMeetingTypeName
                        );

					
					
                });
        }
    }
}
