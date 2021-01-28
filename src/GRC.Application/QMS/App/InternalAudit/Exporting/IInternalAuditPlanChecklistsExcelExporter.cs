using System.Collections.Generic;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.Dto;

namespace GRC.QMS.App.InternalAudit.Exporting
{
    public interface IInternalAuditPlanChecklistsExcelExporter
    {
        FileDto ExportToFile(List<GetInternalAuditPlanChecklistForViewDto> internalAuditPlanChecklists);
    }
}