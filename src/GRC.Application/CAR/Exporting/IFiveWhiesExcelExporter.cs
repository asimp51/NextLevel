using System.Collections.Generic;
using GRC.CAR.Dtos;
using GRC.Dto;

namespace GRC.CAR.Exporting
{
    public interface IFiveWhiesExcelExporter
    {
        FileDto ExportToFile(List<GetFiveWhyForViewDto> fiveWhies);
    }
}