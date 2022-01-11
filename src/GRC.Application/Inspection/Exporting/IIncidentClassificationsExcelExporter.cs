using System.Collections.Generic;
using GRC.Inspection.Dtos;
using GRC.Dto;

namespace GRC.Inspection.Exporting
{
    public interface IIncidentClassificationsExcelExporter
    {
        FileDto ExportToFile(List<GetIncidentClassificationForViewDto> incidentClassifications);
    }
}