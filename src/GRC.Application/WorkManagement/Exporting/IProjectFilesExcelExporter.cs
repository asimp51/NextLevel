using System.Collections.Generic;
using GRC.WorkManagement.Dtos;
using GRC.Dto;

namespace GRC.WorkManagement.Exporting
{
    public interface IProjectFilesExcelExporter
    {
        FileDto ExportToFile(List<GetProjectFileForViewDto> projectFiles);
    }
}