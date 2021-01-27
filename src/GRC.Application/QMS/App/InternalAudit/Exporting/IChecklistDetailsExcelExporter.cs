using System.Collections.Generic;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.Dto;

namespace GRC.QMS.App.InternalAudit.Exporting
{
    public interface IChecklistDetailsExcelExporter
    {
        FileDto ExportToFile(List<GetChecklistDetailForViewDto> checklistDetails);
    }
}