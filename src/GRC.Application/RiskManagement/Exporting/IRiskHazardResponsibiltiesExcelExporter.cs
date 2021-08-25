using System.Collections.Generic;
using GRC.RiskManagement.Dtos;
using GRC.Dto;

namespace GRC.RiskManagement.Exporting
{
    public interface IRiskHazardResponsibiltiesExcelExporter
    {
        FileDto ExportToFile(List<GetRiskHazardResponsibiltyForViewDto> riskHazardResponsibilties);
    }
}