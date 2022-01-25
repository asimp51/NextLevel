using System.Collections.Generic;
using GRC.Inspection.Dtos;
using GRC.Dto;

namespace GRC.Inspection.Exporting
{
    public interface IIncidentUnsafePracticesExcelExporter
    {
        FileDto ExportToFile(List<GetIncidentUnsafePracticeForViewDto> incidentUnsafePractices);
    }
}