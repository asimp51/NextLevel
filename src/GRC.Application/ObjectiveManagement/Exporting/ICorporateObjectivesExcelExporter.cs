using System.Collections.Generic;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;

namespace GRC.ObjectiveManagement.Exporting
{
    public interface ICorporateObjectivesExcelExporter
    {
        FileDto ExportToFile(List<GetCorporateObjectiveForViewDto> corporateObjectives);
    }
}