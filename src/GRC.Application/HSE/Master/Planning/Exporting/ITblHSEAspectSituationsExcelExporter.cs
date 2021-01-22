using System.Collections.Generic;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;

namespace GRC.HSE.Master.Planning.Exporting
{
    public interface ITblHSEAspectSituationsExcelExporter
    {
        FileDto ExportToFile(List<GetTblHSEAspectSituationForViewDto> tblHSEAspectSituations);
    }
}