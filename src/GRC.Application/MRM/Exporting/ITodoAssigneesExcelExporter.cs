using System.Collections.Generic;
using GRC.MRM.Dtos;
using GRC.Dto;

namespace GRC.MRM.Exporting
{
    public interface ITodoAssigneesExcelExporter
    {
        FileDto ExportToFile(List<GetTodoAssigneeForViewDto> todoAssignees);
    }
}