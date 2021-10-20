using System.Collections.Generic;
using GRC.DocumentControl.Dtos;
using GRC.Dto;

namespace GRC.DocumentControl.Exporting
{
    public interface IDocumentProcessesExcelExporter
    {
        FileDto ExportToFile(List<GetDocumentProcessForViewDto> documentProcesses);
    }
}