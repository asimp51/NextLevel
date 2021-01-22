using System.Collections.Generic;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;

namespace GRC.HSE.Master.Planning.Exporting
{
    public interface ITblHSEEnvironmentalImpactsExcelExporter
    {
        FileDto ExportToFile(List<GetTblHSEEnvironmentalImpactForViewDto> tblHSEEnvironmentalImpacts);
    }
}