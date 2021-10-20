using System.Collections.Generic;
using GRC.DocumentControl.Dtos;
using GRC.Dto;

namespace GRC.DocumentControl.Exporting
{
    public interface IDocumentActivitiesExcelExporter
    {
        FileDto ExportToFile(List<GetDocumentActivityForViewDto> documentActivities);
    }
}