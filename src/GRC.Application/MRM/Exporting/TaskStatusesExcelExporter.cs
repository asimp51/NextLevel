using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.MRM.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.MRM.Exporting
{
    public class TaskStatusesExcelExporter : NpoiExcelExporterBase, ITaskStatusesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TaskStatusesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTaskStatusForViewDto> taskStatuses)
        {
            return CreateExcelPackage(
                "TaskStatuses.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TaskStatuses"));

                    AddHeader(
                        sheet,
                        L("TaskName"),
                        L("Color")
                        );

                    AddObjects(
                        sheet, 2, taskStatuses,
                        _ => _.TaskStatus.TaskName,
                        _ => _.TaskStatus.Color
                        );

					
					
                });
        }
    }
}
