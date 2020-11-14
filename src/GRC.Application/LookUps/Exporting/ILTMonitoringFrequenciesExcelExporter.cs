using System.Collections.Generic;
using GRC.LookUps.Dtos;
using GRC.Dto;

namespace GRC.LookUps.Exporting
{
    public interface ILTMonitoringFrequenciesExcelExporter
    {
        FileDto ExportToFile(List<GetLTMonitoringFrequencyForViewDto> ltMonitoringFrequencies);
    }
}