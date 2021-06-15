using System.Collections.Generic;
using GRC.Improvement.Dtos;
using GRC.Dto;

namespace GRC.Improvement.Exporting
{
    public interface IProjectTypesExcelExporter
    {
        FileDto ExportToFile(List<GetProjectTypeForViewDto> projectTypes);
    }
}