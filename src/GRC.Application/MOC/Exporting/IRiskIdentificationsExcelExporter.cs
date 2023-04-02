using System.Collections.Generic;
using GRC.MOC.Dtos;
using GRC.Dto;

namespace GRC.MOC.Exporting
{
    public interface IRiskIdentificationsExcelExporter
    {
        FileDto ExportToFile(List<GetRiskIdentificationForViewDto> riskIdentifications);
    }
}