using System.Collections.Generic;
using GRC.FSMS.Master.PRP.Monitoring.Cleaning.Dtos;
using GRC.Dto;

namespace GRC.FSMS.Master.PRP.Monitoring.Cleaning.Exporting
{
    public interface ITblFSConditionsExcelExporter
    {
        FileDto ExportToFile(List<GetTblFSConditionForViewDto> tblFSConditions);
    }
}