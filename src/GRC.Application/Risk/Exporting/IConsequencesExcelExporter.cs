using System.Collections.Generic;
using GRC.Risk.Dtos;
using GRC.Dto;

namespace GRC.Risk.Exporting
{
    public interface IConsequencesExcelExporter
    {
        FileDto ExportToFile(List<GetConsequenceForViewDto> consequences);
    }
}