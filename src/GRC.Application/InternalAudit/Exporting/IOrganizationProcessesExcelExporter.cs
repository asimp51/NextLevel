using System.Collections.Generic;
using GRC.InternalAudit.Dtos;
using GRC.Dto;

namespace GRC.InternalAudit.Exporting
{
    public interface IOrganizationProcessesExcelExporter
    {
        FileDto ExportToFile(List<GetOrganizationProcessForViewDto> organizationProcesses);
    }
}