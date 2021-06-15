using System.Collections.Generic;
using GRC.Improvement.Dtos;
using GRC.Dto;

namespace GRC.Improvement.Exporting
{
    public interface IProjectResourcesExcelExporter
    {
        FileDto ExportToFile(List<GetProjectResourceForViewDto> projectResources);
    }
}