using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.WorkManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.WorkManagement.Exporting
{
    public class CalenderEventsExcelExporter : NpoiExcelExporterBase, ICalenderEventsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public CalenderEventsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetCalenderEventForViewDto> calenderEvents)
        {
            return CreateExcelPackage(
                "CalenderEvents.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("CalenderEvents"));

                    AddHeader(
                        sheet,
                        L("title"),
                        L("description"),
                        L("event_start"),
                        L("event_end"),
                        L("all_day"),
                        (L("Project")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, calenderEvents,
                        _ => _.CalenderEvent.title,
                        _ => _.CalenderEvent.description,
                        _ => _timeZoneConverter.Convert(_.CalenderEvent.event_start, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _timeZoneConverter.Convert(_.CalenderEvent.event_end, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.CalenderEvent.all_day,
                        _ => _.ProjectName
                        );

					
					for (var i = 1; i <= calenderEvents.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[3], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(3);for (var i = 1; i <= calenderEvents.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[4], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(4);
                });
        }
    }
}
