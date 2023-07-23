using System.Collections.Generic;
using GRC.KPIManagement.Dtos;
using GRC.Dto;

namespace GRC.KPIManagement.Exporting
{
    public interface IKPICategoriesExcelExporter
    {
        FileDto ExportToFile(List<GetKPICategoryForViewDto> kpiCategories);
    }
}