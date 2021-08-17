using System.Collections.Generic;
using GRC.RiskManagement.Dtos;
using GRC.Dto;

namespace GRC.RiskManagement.Exporting
{
    public interface IRiskHazardsExcelExporter
    {
        FileDto ExportToFile(List<GetRiskHazardForViewDto> riskHazards);
    }
}