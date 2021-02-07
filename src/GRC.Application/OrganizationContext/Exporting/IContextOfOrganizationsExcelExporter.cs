using System.Collections.Generic;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;

namespace GRC.OrganizationContext.Exporting
{
    public interface IContextOfOrganizationsExcelExporter
    {
        FileDto ExportToFile(List<GetContextOfOrganizationForViewDto> contextOfOrganizations);
    }
}