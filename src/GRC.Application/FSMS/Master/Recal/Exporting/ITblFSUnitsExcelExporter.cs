using System.Collections.Generic;
using GRC.FSMS.Master.Recal.Dtos;
using GRC.Dto;

namespace GRC.FSMS.Master.Recal.Exporting
{
    public interface ITblFSUnitsExcelExporter
    {
        FileDto ExportToFile(List<GetTblFSUnitForViewDto> tblFSUnits);
    }
}