using System.Collections.Generic;
using GRC.MRM.Dtos;
using GRC.Dto;

namespace GRC.MRM.Exporting
{
    public interface ITodoPrioritiesExcelExporter
    {
        FileDto ExportToFile(List<GetTodoPriorityForViewDto> todoPriorities);
    }
}