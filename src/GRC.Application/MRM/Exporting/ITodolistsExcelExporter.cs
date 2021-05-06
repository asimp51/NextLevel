using System.Collections.Generic;
using GRC.MRM.Dtos;
using GRC.Dto;

namespace GRC.MRM.Exporting
{
    public interface ITodolistsExcelExporter
    {
        FileDto ExportToFile(List<GetTodolistForViewDto> todolists);
    }
}