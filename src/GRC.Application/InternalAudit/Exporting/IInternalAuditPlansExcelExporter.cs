using System.Collections.Generic;
using GRC.InternalAudit.Dtos;
using GRC.Dto;

namespace GRC.InternalAudit.Exporting
{
    public interface IInternalAuditPlansExcelExporter
    {
        FileDto ExportToFile(List<GetInternalAuditPlanForViewDto> internalAuditPlans);
    }
}