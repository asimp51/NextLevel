using System.Collections.Generic;
using GRC.FSMS.Master.Planning.Dtos;
using GRC.Dto;

namespace GRC.FSMS.Master.Planning.Exporting
{
    public interface ITblFSCompositionUnitsExcelExporter
    {
        FileDto ExportToFile(List<GetTblFSCompositionUnitForViewDto> tblFSCompositionUnits);
    }
}