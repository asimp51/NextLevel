using System.Collections.Generic;
using GRC.Inspection.Dtos;
using GRC.Dto;

namespace GRC.Inspection.Exporting
{
    public interface IIncidentinjuryNaturesExcelExporter
    {
        FileDto ExportToFile(List<GetIncidentinjuryNatureForViewDto> incidentinjuryNatures);
    }
}