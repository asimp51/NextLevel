using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.MRM.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.MRM.Exporting
{
    public class TodolistsExcelExporter : NpoiExcelExporterBase, ITodolistsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TodolistsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTodolistForViewDto> todolists)
        {
            return CreateExcelPackage(
                "Todolists.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("Todolists"));

                    AddHeader(
                        sheet,
                        L("Title"),
                        L("Description"),
                        L("DueDate"),
                        L("TaskId"),
                        L("Progress"),
                        L("IsCompleted"),
                        (L("User")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, todolists,
                        _ => _.Todolist.Title,
                        _ => _.Todolist.Description,
                        _ => _timeZoneConverter.Convert(_.Todolist.DueDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.Todolist.ModuleId,
                        _ => _.Todolist.Progress,
                        _ => _.Todolist.IsCompleted,
                        _ => _.UserName
                        );

					
					for (var i = 1; i <= todolists.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[3], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(3);
                });
        }
    }
}
