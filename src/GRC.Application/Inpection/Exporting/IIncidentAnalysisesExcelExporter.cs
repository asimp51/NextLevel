using System.Collections.Generic;
using GRC.Inpection.Dtos;
using GRC.Dto;

namespace GRC.Inpection.Exporting
{
    public interface IIncidentAnalysisesExcelExporter
    {
        FileDto ExportToFile(List<GetIncidentAnalysisForViewDto> incidentAnalysises);
    }
}