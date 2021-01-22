using System.Collections.Generic;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;

namespace GRC.HSE.Master.Operations.Exporting
{
    public interface ITblHSEWorkPermitStatusesExcelExporter
    {
        FileDto ExportToFile(List<GetTblHSEWorkPermitStatusForViewDto> tblHSEWorkPermitStatuses);
    }
}