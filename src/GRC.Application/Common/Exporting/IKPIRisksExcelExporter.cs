using System.Collections.Generic;
using GRC.Common.Dtos;
using GRC.Dto;

namespace GRC.Common.Exporting
{
    public interface IKPIRisksExcelExporter
    {
        FileDto ExportToFile(List<GetKPIRiskForViewDto> kpiRisks);
    }
}