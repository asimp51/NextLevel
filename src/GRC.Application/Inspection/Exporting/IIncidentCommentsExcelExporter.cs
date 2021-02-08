using System.Collections.Generic;
using GRC.Inspection.Dtos;
using GRC.Dto;

namespace GRC.Inspection.Exporting
{
    public interface IIncidentCommentsExcelExporter
    {
        FileDto ExportToFile(List<GetIncidentCommentForViewDto> incidentComments);
    }
}