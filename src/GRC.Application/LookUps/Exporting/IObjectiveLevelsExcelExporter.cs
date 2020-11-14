using System.Collections.Generic;
using GRC.LookUps.Dtos;
using GRC.Dto;

namespace GRC.LookUps.Exporting
{
    public interface IObjectiveLevelsExcelExporter
    {
        FileDto ExportToFile(List<GetObjectiveLevelForViewDto> objectiveLevels);
    }
}