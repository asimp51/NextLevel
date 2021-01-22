using System.Collections.Generic;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;

namespace GRC.HSE.Master.Planning.Exporting
{
    public interface ITblHSEHazardSourcesExcelExporter
    {
        FileDto ExportToFile(List<GetTblHSEHazardSourceForViewDto> tblHSEHazardSources);
    }
}