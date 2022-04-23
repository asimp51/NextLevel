using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.MRM.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.MRM.Exporting
{
    public class TodoPrioritiesExcelExporter : NpoiExcelExporterBase, ITodoPrioritiesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TodoPrioritiesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTodoPriorityForViewDto> todoPriorities)
        {
            return CreateExcelPackage(
                "TodoPriorities.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TodoPriorities"));

                    AddHeader(
                        sheet,
                        L("Name"),
                        L("Icon"),
                        L("Color")
                        );

                    AddObjects(
                        sheet, 2, todoPriorities,
                        _ => _.TodoPriority.Name,
                        _ => _.TodoPriority.Icon,
                        _ => _.TodoPriority.Color
                        );

					
					
                });
        }
    }
}
