using System.Collections.Generic;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;

namespace GRC.HSE.Master.Planning.Exporting
{
    public interface ITblHSEAspectSourcesExcelExporter
    {
        FileDto ExportToFile(List<GetTblHSEAspectSourceForViewDto> tblHSEAspectSources);
    }
}