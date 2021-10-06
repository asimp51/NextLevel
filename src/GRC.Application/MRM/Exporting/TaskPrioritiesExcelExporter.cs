using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.MRM.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.MRM.Exporting
{
    public class TaskPrioritiesExcelExporter : NpoiExcelExporterBase, ITaskPrioritiesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TaskPrioritiesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTaskPriorityForViewDto> taskPriorities)
        {
            return CreateExcelPackage(
                "TaskPriorities.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TaskPriorities"));

                    AddHeader(
                        sheet,
                        L("PriorityName"),
                        L("Color")
                        );

                    AddObjects(
                        sheet, 2, taskPriorities,
                        _ => _.TaskPriority.PriorityName,
                        _ => _.TaskPriority.Color
                        );

					
					
                });
        }
    }
}
