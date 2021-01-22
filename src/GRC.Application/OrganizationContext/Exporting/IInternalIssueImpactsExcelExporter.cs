using System.Collections.Generic;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;

namespace GRC.OrganizationContext.Exporting
{
    public interface IInternalIssueImpactsExcelExporter
    {
        FileDto ExportToFile(List<GetInternalIssueImpactForViewDto> internalIssueImpacts);
    }
}