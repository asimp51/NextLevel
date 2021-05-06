using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.MRM.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.MRM.Exporting
{
    public class TaskAssigneesExcelExporter : NpoiExcelExporterBase, ITaskAssigneesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TaskAssigneesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTaskAssigneeForViewDto> taskAssignees)
        {
            return CreateExcelPackage(
                "TaskAssignees.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TaskAssignees"));

                    AddHeader(
                        sheet,
                        (L("User")) + L("Name"),
                        (L("AgendaTask")) + L("TaskTitle")
                        );

                    AddObjects(
                        sheet, 2, taskAssignees,
                        _ => _.UserName,
                        _ => _.AgendaTaskTaskTitle
                        );

					
					
                });
        }
    }
}
