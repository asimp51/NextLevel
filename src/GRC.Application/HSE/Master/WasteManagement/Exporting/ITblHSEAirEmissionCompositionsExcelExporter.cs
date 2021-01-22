using System.Collections.Generic;
using GRC.HSE.Master.WasteManagement.Dtos;
using GRC.Dto;

namespace GRC.HSE.Master.WasteManagement.Exporting
{
    public interface ITblHSEAirEmissionCompositionsExcelExporter
    {
        FileDto ExportToFile(List<GetTblHSEAirEmissionCompositionForViewDto> tblHSEAirEmissionCompositions);
    }
}