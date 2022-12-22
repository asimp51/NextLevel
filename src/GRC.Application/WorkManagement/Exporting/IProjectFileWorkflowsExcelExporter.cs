using System.Collections.Generic;
using GRC.WorkManagement.Dtos;
using GRC.Dto;

namespace GRC.WorkManagement.Exporting
{
    public interface IProjectFileWorkflowsExcelExporter
    {
        FileDto ExportToFile(List<GetProjectFileWorkflowForViewDto> projectFileWorkflows);
    }
}