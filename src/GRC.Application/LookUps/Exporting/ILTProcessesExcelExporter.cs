using System.Collections.Generic;
using GRC.LookUps.Dtos;
using GRC.Dto;

namespace GRC.LookUps.Exporting
{
    public interface ILTProcessesExcelExporter
    {
        FileDto ExportToFile(List<GetLTProcessForViewDto> ltProcesses);
    }
}