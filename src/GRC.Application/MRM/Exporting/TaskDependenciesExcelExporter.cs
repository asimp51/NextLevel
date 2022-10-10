using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.MRM.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.MRM.Exporting
{
    public class TaskDependenciesExcelExporter : NpoiExcelExporterBase, ITaskDependenciesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TaskDependenciesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTaskDependencyForViewDto> taskDependencies)
        {
            return CreateExcelPackage(
                "TaskDependencies.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TaskDependencies"));

                    AddHeader(
                        sheet,
                        L("Type"),
                        L("Offset"),
                        (L("Todolist")) + L("Title")
                        );

                    AddObjects(
                        sheet, 2, taskDependencies,
                        _ => _.TaskDependency.Type,
                        _ => _.TaskDependency.Offset,
                        _ => _.TodolistTitle
                        );

					
					
                });
        }
    }
}
