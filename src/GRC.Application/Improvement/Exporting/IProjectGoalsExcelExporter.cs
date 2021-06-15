using System.Collections.Generic;
using GRC.Improvement.Dtos;
using GRC.Dto;

namespace GRC.Improvement.Exporting
{
    public interface IProjectGoalsExcelExporter
    {
        FileDto ExportToFile(List<GetProjectGoalForViewDto> projectGoals);
    }
}