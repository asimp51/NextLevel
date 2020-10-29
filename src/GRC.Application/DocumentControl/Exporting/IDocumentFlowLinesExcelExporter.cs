using System.Collections.Generic;
using GRC.DocumentControl.Dtos;
using GRC.Dto;

namespace GRC.DocumentControl.Exporting
{
    public interface IDocumentFlowLinesExcelExporter
    {
        FileDto ExportToFile(List<GetDocumentFlowLineForViewDto> documentFlowLines);
    }
}