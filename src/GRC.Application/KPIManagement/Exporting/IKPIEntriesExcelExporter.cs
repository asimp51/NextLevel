using System.Collections.Generic;
using GRC.KPIManagement.Dtos;
using GRC.Dto;

namespace GRC.KPIManagement.Exporting
{
    public interface IKPIEntriesExcelExporter
    {
        FileDto ExportToFile(List<GetKPIEntryForViewDto> kpiEntries);
    }
}