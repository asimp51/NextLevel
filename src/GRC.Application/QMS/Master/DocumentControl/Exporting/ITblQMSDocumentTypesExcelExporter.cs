using System.Collections.Generic;
using GRC.QMS.Master.DocumentControl.Dtos;
using GRC.Dto;

namespace GRC.QMS.Master.DocumentControl.Exporting
{
    public interface ITblQMSDocumentTypesExcelExporter
    {
        FileDto ExportToFile(List<GetTblQMSDocumentTypeForViewDto> tblQMSDocumentTypes);
    }
}