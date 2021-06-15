using System.Collections.Generic;
using GRC.Improvement.Dtos;
using GRC.Dto;

namespace GRC.Improvement.Exporting
{
    public interface IImprovementProjectsExcelExporter
    {
        FileDto ExportToFile(List<GetImprovementProjectForViewDto> improvementProjects);
    }
}