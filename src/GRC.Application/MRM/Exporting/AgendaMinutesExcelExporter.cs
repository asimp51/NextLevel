using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.MRM.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.MRM.Exporting
{
    public class AgendaMinutesExcelExporter : NpoiExcelExporterBase, IAgendaMinutesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public AgendaMinutesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetAgendaMinuteForViewDto> agendaMinutes)
        {
            return CreateExcelPackage(
                "AgendaMinutes.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("AgendaMinutes"));

                    AddHeader(
                        sheet,
                        L("Notes"),
                        L("AgendaId")
                        );

                    AddObjects(
                        sheet, 2, agendaMinutes,
                        _ => _.AgendaMinute.Notes,
                        _ => _.AgendaMinute.AgendaId
                        );

					
					
                });
        }
    }
}
