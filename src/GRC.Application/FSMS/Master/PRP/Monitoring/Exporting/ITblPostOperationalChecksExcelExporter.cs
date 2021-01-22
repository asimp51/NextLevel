using System.Collections.Generic;
using GRC.FSMS.Master.PRP.Monitoring.Dtos;
using GRC.Dto;

namespace GRC.FSMS.Master.PRP.Monitoring.Exporting
{
    public interface ITblPostOperationalChecksExcelExporter
    {
        FileDto ExportToFile(List<GetTblPostOperationalCheckForViewDto> tblPostOperationalChecks);
    }
}