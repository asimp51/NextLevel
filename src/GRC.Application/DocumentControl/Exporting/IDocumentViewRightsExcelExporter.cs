using System.Collections.Generic;
using GRC.DocumentControl.Dtos;
using GRC.Dto;

namespace GRC.DocumentControl.Exporting
{
    public interface IDocumentViewRightsExcelExporter
    {
        FileDto ExportToFile(List<GetDocumentViewRightForViewDto> documentViewRights);
    }
}