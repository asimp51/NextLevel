using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.MRM.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.MRM.Exporting
{
    public class AgendaTasksExcelExporter : NpoiExcelExporterBase, IAgendaTasksExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public AgendaTasksExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetAgendaTaskForViewDto> agendaTasks)
        {
            return CreateExcelPackage(
                "AgendaTasks.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("AgendaTasks"));

                    AddHeader(
                        sheet,
                        L("TaskStatus"),
                        L("TaskPriority"),
                        L("FilePath"),
                        L("TaskTitle"),
                        L("ModuleId"),
                        L("Progress"),
                        L("MasterRecordId"),
                        L("Score"),
                        L("ResultType"),
                        L("ResultTypeName"),
                        L("StartValue"),
                        L("TargetValue"),
                        (L("User")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, agendaTasks,
                        _ => _.AgendaTask.TaskStatus,
                        _ => _.AgendaTask.TaskPriority,
                        _ => _.AgendaTask.FilePath,
                        _ => _.AgendaTask.TaskTitle,
                        _ => _.AgendaTask.ModuleId,
                        _ => _.AgendaTask.Progress,
                        _ => _.AgendaTask.MasterRecordId,
                        _ => _.AgendaTask.Score,
                        _ => _.AgendaTask.ResultType,
                        _ => _.AgendaTask.ResultTypeName,
                        _ => _.AgendaTask.StartValue,
                        _ => _.AgendaTask.TargetValue,
                        _ => _.UserName
                        );

					
					
                });
        }
    }
}
