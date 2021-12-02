using System.Collections.Generic;
using GRC.HSE.Dtos;
using GRC.Dto;

namespace GRC.HSE.Exporting
{
    public interface IHSESitesExcelExporter
    {
        FileDto ExportToFile(List<GetHSESiteForViewDto> hseSites);
    }
}