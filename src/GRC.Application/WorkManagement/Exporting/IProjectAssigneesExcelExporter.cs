using System.Collections.Generic;
using GRC.WorkManagement.Dtos;
using GRC.Dto;

namespace GRC.WorkManagement.Exporting
{
    public interface IProjectAssigneesExcelExporter
    {
        FileDto ExportToFile(List<GetProjectAssigneeForViewDto> projectAssignees);
    }
}