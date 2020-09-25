using System.Collections.Generic;
using GRC.InternalAudit.Dtos;
using GRC.Dto;

namespace GRC.InternalAudit.Exporting
{
    public interface IInternalAuditActivitiesExcelExporter
    {
        FileDto ExportToFile(List<GetInternalAuditActivityForViewDto> internalAuditActivities);
    }
}