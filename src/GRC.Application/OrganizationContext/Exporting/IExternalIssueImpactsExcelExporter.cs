using System.Collections.Generic;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;

namespace GRC.OrganizationContext.Exporting
{
    public interface IExternalIssueImpactsExcelExporter
    {
        FileDto ExportToFile(List<GetExternalIssueImpactForViewDto> externalIssueImpacts);
    }
}