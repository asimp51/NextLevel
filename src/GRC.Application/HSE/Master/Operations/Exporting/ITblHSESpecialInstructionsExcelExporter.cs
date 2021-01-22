using System.Collections.Generic;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;

namespace GRC.HSE.Master.Operations.Exporting
{
    public interface ITblHSESpecialInstructionsExcelExporter
    {
        FileDto ExportToFile(List<GetTblHSESpecialInstructionForViewDto> tblHSESpecialInstructions);
    }
}