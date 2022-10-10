using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.MRM.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.MRM.Exporting
{
    public class TodoAssigneesExcelExporter : NpoiExcelExporterBase, ITodoAssigneesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TodoAssigneesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTodoAssigneeForViewDto> todoAssignees)
        {
            return CreateExcelPackage(
                "TodoAssignees.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TodoAssignees"));

                    AddHeader(
                        sheet,
                        (L("Todolist")) + L("Title"),
                        (L("User")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, todoAssignees,
                        _ => _.TodolistTitle,
                        _ => _.UserName
                        );

					
					
                });
        }
    }
}
