using System.Collections.Generic;
using GRC.Inspection.Dtos;
using GRC.Dto;

namespace GRC.Inspection.Exporting
{
    public interface IInjuryClassificationsExcelExporter
    {
        FileDto ExportToFile(List<GetInjuryClassificationForViewDto> injuryClassifications);
    }
}