using System.Collections.Generic;
using GRC.InternalAudit.Dtos;
using GRC.Dto;

namespace GRC.InternalAudit.Exporting
{
    public interface IInternalAuditScheduleAuditCriteriasesExcelExporter
    {
        FileDto ExportToFile(List<GetInternalAuditScheduleAuditCriteriasForViewDto> internalAuditScheduleAuditCriteriases);
    }
}