using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.MRM.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.MRM.Exporting
{
    public class TodoStatusesExcelExporter : NpoiExcelExporterBase, ITodoStatusesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TodoStatusesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTodoStatusForViewDto> todoStatuses)
        {
            return CreateExcelPackage(
                "TodoStatuses.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TodoStatuses"));

                    AddHeader(
                        sheet,
                        L("Name"),
                        L("Color"),
                        L("Icon")
                        );

                    AddObjects(
                        sheet, 2, todoStatuses,
                        _ => _.TodoStatus.Name,
                        _ => _.TodoStatus.Color,
                        _ => _.TodoStatus.Icon
                        );

					
					
                });
        }
    }
}
