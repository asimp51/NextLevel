using System.Collections.Generic;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;

namespace GRC.OrganizationContext.Exporting
{
    public interface IInternalIssueNegativeImpactsExcelExporter
    {
        FileDto ExportToFile(List<GetInternalIssueNegativeImpactForViewDto> internalIssueNegativeImpacts);
    }
}