using System.Collections.Generic;
using GRC.Lookups.Dtos;
using GRC.Dto;

namespace GRC.Lookups.Exporting
{
    public interface ITblTeamMembersExcelExporter
    {
        FileDto ExportToFile(List<GetTblTeamMemberForViewDto> tblTeamMembers);
    }
}