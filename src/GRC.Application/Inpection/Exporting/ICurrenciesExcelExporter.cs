using System.Collections.Generic;
using GRC.Inpection.Dtos;
using GRC.Dto;

namespace GRC.Inpection.Exporting
{
    public interface ICurrenciesExcelExporter
    {
        FileDto ExportToFile(List<GetCurrencyForViewDto> currencies);
    }
}