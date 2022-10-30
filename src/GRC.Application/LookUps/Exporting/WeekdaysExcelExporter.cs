using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.LookUps.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.LookUps.Exporting
{
    public class WeekdaysExcelExporter : NpoiExcelExporterBase, IWeekdaysExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public WeekdaysExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetWeekdayForViewDto> weekdays)
        {
            return CreateExcelPackage(
                "Weekdays.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("Weekdays"));

                    AddHeader(
                        sheet,
                        L("DayName"),
                        (L("Project")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, weekdays,
                        _ => _.Weekday.DayName,
                        _ => _.ProjectName
                        );

					
					
                });
        }
    }
}
