using System.Collections.Generic;
using GRC.Inspection.Dtos;
using GRC.Dto;

namespace GRC.Inspection.Exporting
{
    public interface IIncidentInjuriesExcelExporter
    {
        FileDto ExportToFile(List<GetIncidentInjuryForViewDto> incidentInjuries);
    }
}