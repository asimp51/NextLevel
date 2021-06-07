using System.Collections.Generic;
using GRC.LookUps.Dtos;
using GRC.Dto;

namespace GRC.LookUps.Exporting
{
    public interface ITblTeamsExcelExporter
    {
        FileDto ExportToFile(List<GetTblTeamForViewDto> tblTeams);
    }
}