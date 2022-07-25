using System.Collections.Generic;
using GRC.RiskManagement.Dtos;
using GRC.Dto;

namespace GRC.RiskManagement.Exporting
{
    public interface IRiskMatrixesExcelExporter
    {
        FileDto ExportToFile(List<GetRiskMatrixForViewDto> riskMatrixes);
    }
}