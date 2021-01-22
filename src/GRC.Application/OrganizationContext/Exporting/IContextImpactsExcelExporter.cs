using System.Collections.Generic;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;

namespace GRC.OrganizationContext.Exporting
{
    public interface IContextImpactsExcelExporter
    {
        FileDto ExportToFile(List<GetContextImpactForViewDto> contextImpacts);
    }
}