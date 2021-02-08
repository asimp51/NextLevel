using System.Collections.Generic;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;

namespace GRC.OrganizationContext.Exporting
{
    public interface IInterestedPartiesExcelExporter
    {
        FileDto ExportToFile(List<GetInterestedPartyForViewDto> interestedParties);
    }
}